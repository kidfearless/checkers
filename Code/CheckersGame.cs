using Sandbox.Network;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace Checkers;

public class CheckersGame : Component, Component.INetworkListener
{
	public Gridify Grid { get; set; }
	[Property] public GameObject PlayerPrefab { get; set; }

	[Property, Sync] public Guid CurrentPlayersTurn { get; set; }
	[Property, Sync] public GamePiece SelectedPiece { get; set; }
	public int Turn { get; set; } = 0;
	public List<Guid> Connections { get; set; } = [];
	[Property] public List<GameObject> SpawnPoints { get; set; } = [];
	[Property] public List<GameObject> PieceSets { get; set; } = [];


	int PlayerIndex => Connections.IndexOf(Rpc.CallerId);


	protected override void OnStart()
	{
		if (!Networking.IsActive)
		{
			Networking.CreateLobby(new()
			{
				MaxPlayers = 2,
				Privacy = LobbyPrivacy.Public,
				Name = "Checkers"
			});
		}

		Grid = Scene.GetComponentInChildren<Gridify>();
	}

	void INetworkListener.OnActive(Connection channel)
	{
		Connections.Add(channel.Id);
		if (CurrentPlayersTurn == default)
		{
			CurrentPlayersTurn = channel.Id;
		}

		Log.Info($"activaing {channel.Id} - {channel.Name} - {channel.SteamId}");
		var cloned = PlayerPrefab.Clone();
		var index = Connections.IndexOf(channel.Id);
		var spawn = SpawnPoints[index];
		cloned.WorldPosition = spawn.WorldPosition;
		cloned.WorldRotation = spawn.WorldRotation;
		cloned.GetComponentInChildren<SpacePlayer>().EyeAngles = spawn.WorldRotation;
		cloned.NetworkSpawn(channel);

		//var tags = Scene.FindAllWithTag("player2");
		//foreach (var tagged in tags)
		//{
		//	tagged.Network.AssignOwnership(channel);
		//}
	}

	void INetworkListener.OnDisconnected(Connection channel)
	{
		Connections.Remove(channel.Id);
		if (CurrentPlayersTurn == channel.Id)
		{
			CurrentPlayersTurn = Connections.FirstOrDefault();
		}
	}

	[Rpc.Host]
	public void SelectPiece(GamePiece clickedPiece)
	{
		if (Rpc.CallerId != CurrentPlayersTurn || !OwnsEntity(clickedPiece.GameObject))
		{
			Log.Info($"Early Return: Select Piece: not current players turn: {Rpc.CallerId}");
			return;
		}
		bool newSelectionState = !clickedPiece.IsSelected;

		foreach (var piece in Scene.GetAllComponents<GamePiece>())
		{
			piece.IsSelected = false;
		}

		clickedPiece.IsSelected = newSelectionState;

		if (clickedPiece.IsSelected)
		{
			this.SelectedPiece = clickedPiece;
		}
	}

	[Rpc.Host]
	public void HandleClick(Vector3 targetLocation)
	{
		if (Rpc.CallerId != CurrentPlayersTurn )
		{
			Log.Info($"Early Return: Select Piece: not current players turn: {Rpc.CallerId}");

			return;
		}
		var tempCell = Grid.TryGetCellFromWorldPosition(targetLocation);
		if (!tempCell.HasValue)
		{
			Log.Info("Early return: No valid grid cell at trace position");
			return;
		}


		var targetCell = tempCell.Value;
		var currentCell = Grid.TryGetCellFromWorldPosition(SelectedPiece.WorldPosition).Value;

		var distance = currentCell.DistanceTo(targetCell);
		var angle = currentCell.AngleTo(targetCell);

		Log.Info($"distance {distance} angle {angle}");

		if (angle % 45 != 0 || distance > 8)
		{
			Log.Info("Early return: Invalid move angle or distance");
			return;
		}

		// valid distances 2 = 1 space, 8 = 2 spaces
		const int OneSpace = 2;
		const int TwoSpaces = 8;
		if (distance == TwoSpaces)
		{
			HandleTakeOver(targetCell, currentCell);
			EndTurn();
		}
		if (distance == OneSpace)
		{
			HandleSingleSpace(targetCell);
			EndTurn();
		}

		foreach (var piece in Scene.GetAllComponents<GamePiece>())
		{
			piece.IsSelected = false;
		}
	}
	private void HandleSingleSpace(Cell targetCell)
	{
		var newPos = Grid.GetCellCenterGlobal(targetCell);


		var gamePiece = Scene.GetComponentsInChildren<GamePiece>()
			.Where(t => !t.Tags.Has("blocked"))
			.OrderBy(t => t.WorldPosition.DistanceSquared(newPos))
			.FirstOrDefault();

		if (gamePiece is null || Grid.TryGetCellFromWorldPosition(gamePiece.WorldPosition) != targetCell)
		{
			_ = SelectedPiece.LerpTo(newPos);
		}
	}
	private void HandleTakeOver(Cell targetCell, Cell currentCell)
	{
		var addCell = (targetCell - currentCell) / 2;
		var midCell = currentCell + addCell;
		var midCellCenter = Grid.GetCellCenterGlobal(midCell);

		var gamePiece = Scene.GetComponentsInChildren<GamePiece>()
			.Where(t => !t.Tags.Has("blocked"))
			.OrderBy(t => t.WorldPosition.DistanceSquared(midCellCenter))
			.FirstOrDefault();

		if (gamePiece is null)
		{
			Log.Info("Early return: No jumpable piece found in mid-cell");
			return;
		}

		var matchingCell = Grid.TryGetCellFromWorldPosition(gamePiece.WorldPosition)!.Value;

		if (matchingCell == midCell)
		{
			_ = gamePiece.Die();
			var newPos = Grid.GetCellCenterGlobal(targetCell);
			_ = SelectedPiece.LerpTo(newPos);
		}
	}

	private void EndTurn()
	{
		var index = ++Turn % Connections.Count;
		Log.Info($"End Turn: index {index} playerId {Connections[index]}");
		CurrentPlayersTurn = Connections[index];
	}

	[Rpc.Host]
	public void SetHovered(GamePiece currentPiece, bool hovered = true)
	{
		if(!OwnsEntity(currentPiece.GameObject))
		{
			return;
		}
		var pieces = Scene.GetComponentsInChildren<GamePiece>().ToList();

		pieces.ForEach(t => t.IsHovered = false);

		currentPiece.IsHovered = hovered;
	}

	private bool OwnsEntity(GameObject targetObject)
	{
		return this.PieceSets[PlayerIndex].Children.Any(t => t.Id == targetObject.Id);

	}
}

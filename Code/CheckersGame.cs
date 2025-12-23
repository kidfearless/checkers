using Sandbox.Network;
using System;
using System.Collections.Generic;
using System.Text;

namespace Checkers;

public class CheckersGame : Component, Component.INetworkListener
{
	public List<GamePiece> GamePieces { get; set; } = [];
	public Gridify Gridify { get; set; }
	public GamePiece[,] BoardPieces { get; set; }
	[Property] GameObject PlayerPrefab { get; set; }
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

		//base.OnStart();
		//GamePieces = GameObject.GetComponentsInChildren<GamePiece>().ToList();
		//Gridify = GetComponent<Gridify>();
		//BoardPieces = new GamePiece[Gridify.CellCount.x, Gridify.CellCount.y];
		//foreach(var piece in GamePieces)
		//{
		//	var cell = Gridify.TryGetCellFromWorldPosition(piece.WorldPosition).Value;

		//	BoardPieces[cell.X, cell.Y] = piece;
		//}
	}

	void INetworkListener.OnActive(Connection channel)
	{
		Log.Info($"activaing {channel.Id} - {channel.Name} - {channel.SteamId}");
		var cloned = PlayerPrefab.Clone();
		cloned.NetworkSpawn(channel);

	}
}

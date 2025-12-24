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
	[Property] public GameObject PlayerPrefab { get; set; }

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

		GamePieces = GameObject.GetComponentsInChildren<GamePiece>().ToList();
		Gridify = Scene.GetComponentInChildren<Gridify>();
	}

	void INetworkListener.OnActive(Connection channel)
	{
		Log.Info($"activaing {channel.Id} - {channel.Name} - {channel.SteamId}");
		var cloned = PlayerPrefab.Clone();
		cloned.NetworkSpawn(channel);

		var tags = Scene.FindAllWithTag("player2");
		foreach (var tagged in tags)
		{
			tagged.Network.AssignOwnership(channel);
		}
	}
}

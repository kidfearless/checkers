using System;
using System.Collections.Generic;
using System.Text;

namespace Checkers;

public class CheckersGame : Component
{
	public List<GamePiece> GamePieces { get; set; } = [];
	protected override void OnStart()
	{
		base.OnStart();
		GamePieces = Scene.GetComponentsInChildren<GamePiece>().ToList();
	}

	protected override void OnFixedUpdate()
	{
		Log.Info((Mouse.Position.x, Mouse.Position.y));
		var hit = Scene.Camera.ScreenToWorld(Mouse.Position);
		//Gizmo.Draw.SolidSphere(hit, 2);
	}
}

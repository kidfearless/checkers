using System;
namespace Checkers;

public class ClickComponent : Component
{
	public CheckersGame Game { get; private set; }

	protected override void OnStart()
	{
		this.Game = Scene.GetComponentInChildren<CheckersGame>();

	}
	protected override void OnUpdate()
	{
		if (IsProxy)
		{
			return;
		}
		if (Mouse.Visibility == MouseVisibility.Hidden)
		{
			Log.Info("Early return: Mouse is hidden");
			return;
		}

		HandleCoinSelect();
	}

	private void HandleCoinSelect()
	{
		var camera = GetComponentInChildren<CameraComponent>();
		var pieces = Scene.GetComponentsInChildren<GamePiece>().ToList();

		var ray = camera.ScreenPixelToRay(Mouse.Position);
		var tr = Scene.Trace.Ray(ray, 5000).WithAnyTags("gamepiece", "board").Run();

		if (tr.Hit && tr.GameObject.Components.TryGet<GamePiece>(out var currentPiece))
		{
			Game.SetHovered(currentPiece);
		}

		HandleSelect(tr);
	}

	private void HandleSelect(in SceneTraceResult tr)
	{
		if (!Input.Pressed("attack1"))
		{
			return;
		}

		if (tr.Hit && tr.GameObject.Components.TryGet<GamePiece>(out var clickedPiece))
		{
			Log.Info("Early return: Clicked a game piece");
			Game.SelectPiece(clickedPiece);
			return;
		}

		var currentPiece = Scene.GetComponentsInChildren<GamePiece>().FirstOrDefault(t => t.IsSelected);

		if (currentPiece is null)
		{
			Log.Info("Early return: No piece currently selected");
			return;
		}

		if (!tr.Hit || !tr.GameObject.Components.TryGet(out Gridify grid))
		{
			Log.Info("Early return: Trace did not hit or no Gridify component found");
			return;
		}

		var tempCell = grid.TryGetCellFromWorldPosition(tr.EndPosition);
		if (!tempCell.HasValue)
		{
			Log.Info("Early return: No valid grid cell at trace position");
			return;
		}

		Game.HandleClick(tr.EndPosition);

	}

}

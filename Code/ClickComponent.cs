using System;
namespace Checkers;

public class ClickComponent : Component
{
	private GamePiece _lastHoveredPiece;

	protected override void OnUpdate()
	{
		if (IsProxy)
		{
			return;
		}

		HandleCoinSelect();
	}
	private void HandleCoinSelect()
	{
		if (Mouse.Visibility == MouseVisibility.Hidden)
		{
			return;
		}

		var camera = GetComponentInChildren<CameraComponent>();
		var game = Scene.GetComponentsInChildren<GamePiece>().ToList();


		var ray = camera.ScreenPixelToRay(Mouse.Position);
		var tr = Scene.Trace.Ray(ray, 5000).WithAnyTags("gamepiece", "board").Run();

		if (tr.Hit && tr.GameObject.Components.TryGet<GamePiece>(out var currentPiece))
		{
			game.ForEach(t => t.IsHovered = false);
			currentPiece.IsHovered = true;
		}
		else
		{
			game.ForEach(t => t.IsHovered = false);
		}

		HandleSelect(tr);
	}
	private void HandleSelect(SceneTraceResult tr)
	{
		if (!Input.Pressed("attack1"))
		{
			return;
		}

		if (tr.Hit && tr.GameObject.Components.TryGet<GamePiece>(out var clickedPiece))
		{
			bool newSelectionState = !clickedPiece.IsSelected;

			foreach (var piece in Scene.GetAllComponents<GamePiece>())
			{
				piece.IsSelected = false;
			}

			clickedPiece.IsSelected = newSelectionState;
		}
		else
		{
			if (tr.Hit && tr.GameObject.Components.TryGet(out Gridify grid))
			{
				var cell = grid.TryGetCellFromWorldPosition(tr.EndPosition);
				var currentPiece = Scene.GetComponentsInChildren<GamePiece>().FirstOrDefault(t => t.IsSelected);
				if (cell.HasValue && currentPiece != null)
				{
					var newPos = grid.GetCellCenterGlobal(cell.Value);

					var dir = newPos - currentPiece.WorldPosition;
					var ang = MathF.Atan2(dir.y, dir.x) * (180f / MathF.PI);
					Log.Info(ang);
					_ = currentPiece.LerpTo(newPos);
				}

			}

			foreach (var piece in Scene.GetAllComponents<GamePiece>())
			{
				piece.IsSelected = false;
			}

		}
	}

}

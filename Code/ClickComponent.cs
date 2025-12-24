using System;
namespace Checkers;

public class ClickComponent : Component
{
	private GamePiece _lastHoveredPiece;

	protected override void OnUpdate()
	{
		if (IsProxy)
		{
			Log.Info("Early return: Component is a proxy");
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

		pieces.ForEach(t => t.IsHovered = false);
		if (tr.Hit && tr.GameObject.Components.TryGet<GamePiece>(out var currentPiece))
		{
			currentPiece.IsHovered = true;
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
			SelectPiece(clickedPiece);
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

		var targetCell = tempCell.Value;
		var currentCell = grid.TryGetCellFromWorldPosition(currentPiece.WorldPosition).Value;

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
		HandleTakeOver(currentPiece, grid, targetCell, currentCell, distance, TwoSpaces);
		if(distance == OneSpace)
		{
			var newPos = grid.GetCellCenterGlobal(targetCell);


			var gamePiece = Scene.GetComponentsInChildren<GamePiece>()
				.Where(t => !t.Tags.Has("blocked"))
				.OrderBy(t => t.WorldPosition.DistanceSquared(newPos))
				.FirstOrDefault();
			if(gamePiece is null || grid.TryGetCellFromWorldPosition(gamePiece.WorldPosition) != targetCell)
			{
				_ = currentPiece.LerpTo(newPos);
			}
		}

		foreach (var piece in Scene.GetAllComponents<GamePiece>())
		{
			piece.IsSelected = false;
		}
	}

	private void HandleTakeOver(GamePiece currentPiece, Gridify grid, Cell targetCell, Cell currentCell, int distance, int TwoSpaces)
	{
		if (distance != TwoSpaces)
		{
			return;
		}
		var addCell = (targetCell - currentCell) / 2;
		var midCell = currentCell + addCell;
		var midCellCenter = grid.GetCellCenterGlobal(midCell);

		var gamePiece = Scene.GetComponentsInChildren<GamePiece>()
			.Where(t => !t.Tags.Has("blocked"))
			.OrderBy(t => t.WorldPosition.DistanceSquared(midCellCenter))
			.FirstOrDefault();

		if (gamePiece is null)
		{
			Log.Info("Early return: No jumpable piece found in mid-cell");
			return;
		}

		var matchingCell = grid.TryGetCellFromWorldPosition(gamePiece.WorldPosition).Value;

		if (matchingCell == midCell)
		{
			var newPos = grid.GetCellCenterGlobal(targetCell);
			_ = currentPiece.LerpTo(newPos);
		}
	}

	private void SelectPiece(GamePiece clickedPiece)
	{
		bool newSelectionState = !clickedPiece.IsSelected;

		foreach (var piece in Scene.GetAllComponents<GamePiece>())
		{
			piece.IsSelected = false;
		}

		clickedPiece.IsSelected = newSelectionState;
	}
}

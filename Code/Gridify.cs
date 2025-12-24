using Sandbox;
using System;

namespace Checkers;

public partial class Gridify : Component
{
	[Property] public Vector2Int CellCount { get; set; } = new(8, 8);
	[Property] public float HeightOffset { get; set; } = 0;
	[Property] public float LerpSpeed { get; set; } = 5f;

	[Property] public MeshComponent Mesh { get; set; }
	public float CellWidth => (Mesh.LocalBounds.Maxs.x - Mesh.LocalBounds.Mins.x) / CellCount.x;
	public float CellHeight => (Mesh.LocalBounds.Maxs.y - Mesh.LocalBounds.Mins.y) / CellCount.y;
	protected override void DrawGizmos()
	{
		DrawGrid();
		//SnapPieces();

	}

	protected override void OnFixedUpdate()
	{
		if (!Scene.IsEditor)
		{
			return;
		}
		SnapPieces();
	}

	private void DrawGrid()
	{
		Gizmo.Draw.Color = Color.Orange;
		Gizmo.Draw.LineThickness = 2f;

		for (int i = 0; i <= CellCount.x; i++)
		{
			float x = Mesh.LocalBounds.Mins.x + i * CellWidth;
			var start = new Vector3(x, Mesh.LocalBounds.Mins.y, Mesh.LocalBounds.Maxs.z + HeightOffset);
			var end = new Vector3(x, Mesh.LocalBounds.Maxs.y, Mesh.LocalBounds.Maxs.z + HeightOffset);
			Gizmo.Draw.Line(start, end);
		}

		for (int i = 0; i <= CellCount.y; i++)
		{
			float y = Mesh.LocalBounds.Mins.y + i * CellHeight;
			var start = new Vector3(Mesh.LocalBounds.Mins.x, y, Mesh.LocalBounds.Maxs.z + HeightOffset);
			var end = new Vector3(Mesh.LocalBounds.Maxs.x, y, Mesh.LocalBounds.Maxs.z + HeightOffset);
			Gizmo.Draw.Line(start, end);
		}
	}

	private void SnapPieces()
	{
		foreach (var piece in Scene.GetAllComponents<GamePiece>())
		{
			if (Scene.Editor.SelectedGameObject == piece.GameObject || piece.IsSelected || piece.IsHovered)
			{
				continue;
			}

			SnapPiece(piece);
		}
	}

	public void SnapPiece(GamePiece piece)
	{
		Vector3 gridLocalPos = GameObject.Transform.World.PointToLocal(piece.WorldPosition);
		var cell = LocalToCell(gridLocalPos);
		var targetGridLocal = GetCellCenter(cell);
		var targetWorld = GameObject.Transform.Local.PointToWorld(targetGridLocal);

		if (piece.WorldPosition.Distance(targetWorld) < 0.1f)
		{
			return;
		}

		float t = Math.Min(Time.Delta * LerpSpeed, 1f);
		Vector3 newWorld = Vector3.Lerp(piece.WorldPosition, targetWorld, t);
		piece.WorldPosition = newWorld;
	}

	public Cell? TryGetCellFromWorldPosition(Vector3 worldPosition)
	{
		Vector3 gridLocalPos = GameObject.Transform.World.PointToLocal(worldPosition);
		float cellX = (gridLocalPos.x - Mesh.LocalBounds.Mins.x) / CellWidth;
		float cellY = (gridLocalPos.y - Mesh.LocalBounds.Mins.y) / CellHeight;

		if (cellX < 0 || cellY < 0)
		{
			return null;
		}
		if (cellX > CellCount.x || cellY > CellCount.y)
		{
			return null;
		}

		return ((int)cellX, (int)cellY);
	}

	public Cell LocalToCell(Vector3 gridLocalPos)
	{
		float cellX = (gridLocalPos.x - Mesh.LocalBounds.Mins.x) / CellWidth;
		float cellY = (gridLocalPos.y - Mesh.LocalBounds.Mins.y) / CellHeight;

		cellX = cellX.Clamp(0, CellCount.x - 1);
		cellY = cellY.Clamp(0, CellCount.y - 1);

		return ((int)cellX, (int)cellY);
	}

	public Vector3 GetCellCenter(Cell cell)
	{
		float centerX = Mesh.LocalBounds.Mins.x + (cell.X + 0.5f) * CellWidth;
		float centerY = Mesh.LocalBounds.Mins.y + (cell.Y + 0.5f) * CellHeight;
		float centerZ = Mesh.LocalBounds.Maxs.z + HeightOffset;

		return new Vector3(centerX, centerY, centerZ);
	}

	public Vector3 GetCellCenterGlobal(Cell cell)
	{
		float centerX = Mesh.LocalBounds.Mins.x + (cell.X + 0.5f) * CellWidth;
		float centerY = Mesh.LocalBounds.Mins.y + (cell.Y + 0.5f) * CellHeight;
		float centerZ = Mesh.LocalBounds.Maxs.z + HeightOffset;
		var local = new Vector3(centerX, centerY, centerZ);
		Vector3 worldPos = GameObject.Transform.World.PointToWorld(local);
		return worldPos;
	}
}

public record struct Cell(int X, int Y)
{
	public static implicit operator (int, int)(Cell value)
	{
		return (value.X, value.Y);
	}

	public static implicit operator Cell((int, int) value)
	{
		return new Cell(value.Item1, value.Item2);
	}

	public static implicit operator Vector2Int(Cell cell)
	{
		return new Vector2Int(cell.X, cell.Y);
	}

	public static Cell operator-(Cell left, Cell right)
	{
		return (left.X - right.X, left.Y - right.Y);
	}

	public static Cell operator+(Cell left, Cell right)
	{
		return (left.X + right.X, left.Y + right.Y);
	}

	public static Cell operator/(Cell left, int right)
	{
		return (left.X / right, left.Y / right);
	}

	public readonly int DistanceTo(in Cell other)
	{
		var x = this.X - other.X;
		var y = this.Y - other.Y;
		var distance = x * x + y * y;
		return distance;
	}

	public readonly int AngleTo(in Cell other)
	{
		Cell normalized = (other.X - this.X, other.Y - this.Y);
		return (int)Math.Round(Math.Atan2(normalized.Y, normalized.X) * (180 / Math.PI));
	}


}

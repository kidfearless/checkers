using Sandbox;
using Sandbox.Movement;
using Sandbox.Physics;

namespace Checkers;
public partial class Gridify : Component
{
	[Property] public Vector2 CellCount { get; set; } = new(8, 8);
	[Property] public float HeightOffset { get; set; } = 0;

	protected override void OnStart()
	{
	}

	protected override void DrawGizmos()
	{

		var mesh = GameObject.Components.Get<MeshComponent>();

		BBox bounds = mesh.LocalBounds;
		Vector3 center = bounds.Center;

		float width = bounds.Maxs.x - bounds.Mins.x;
		float height = bounds.Maxs.y - bounds.Mins.y;

		float cellWidth = width / CellCount.x;
		float cellHeight = height / CellCount.y;

		Gizmo.Draw.Color = Color.Orange;
		Gizmo.Draw.LineThickness = 2f;

		// Draw vertical lines
		for (int i = 0; i <= CellCount.x; i++)
		{
			float x = bounds.Mins.x + (i * cellWidth);
			Vector3 start = new Vector3(x, bounds.Mins.y, bounds.Maxs.z + HeightOffset);
			Vector3 end = new Vector3(x, bounds.Maxs.y, bounds.Maxs.z + HeightOffset);
			Gizmo.Draw.Line(start, end);
		}


		// Draw horizontal lines
		for (int i = 0; i <= CellCount.y; i++)
		{
			float y = bounds.Mins.y + (i * cellHeight);
			Vector3 start = new Vector3(bounds.Mins.x, y, bounds.Maxs.z + HeightOffset);
			Vector3 end = new Vector3(bounds.Maxs.x, y, bounds.Maxs.z + HeightOffset);
			Log.Info((start, end));

			Gizmo.Draw.Line(start, end);
		}

	}
}

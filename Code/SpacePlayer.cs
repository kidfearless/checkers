using Sandbox;
using Sandbox.UI;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace Checkers;

public sealed class SpacePlayer : Component
{
	[Property] public float MoveSpeed { get; set; } = 200f;
	[Property, Sync] public Angles EyeAngles { get; set; }
	[Property, RequireComponent] public Rigidbody Body { get; set; }
	[Property, RequireComponent] public SphereCollider Collider { get; set; }
	[Property] public CameraComponent Camera { get; set; }

	[Property] public float LinearDamping { get; set; } = 5f;
	[Property] public float AngularDamping { get; set; } = 1f;
	[Property] public float Radius { get; set; } = 4f;

	private GamePiece _lastHoveredPiece;

	protected override void OnAwake()
	{
		Body.Gravity = false;
		Body.LinearDamping = LinearDamping;
		Body.AngularDamping = AngularDamping;
		Collider.Radius = Radius;
	}

	protected override void OnStart()
	{
		if (IsProxy)
		{
			return;
		}

		Camera.Enabled = true;
		Mouse.Visibility = MouseVisibility.Visible;
	}

	protected override void OnUpdate()
	{
		if (IsProxy)
		{
			Camera.WorldRotation = EyeAngles.ToRotation();

			return;
		}


		UpdateEyeAngles();
		HandleCoinSelect();
	}


	private void UpdateEyeAngles()
	{
		if (Input.Down("attack2"))
		{
			Mouse.Visibility = MouseVisibility.Hidden;
			var lookInput = Input.AnalogLook;
			var angles = EyeAngles;
			angles += lookInput;
			angles.pitch = angles.pitch.Clamp(-89f, 89f);
			angles.roll = 0f;
			EyeAngles = angles;
		}
		else
		{
			Mouse.Visibility = MouseVisibility.Visible;
		}

		Camera.WorldRotation = EyeAngles.ToRotation();
	}

	protected override void OnFixedUpdate()
	{
		if (IsProxy)// needed?
		{
			return;
		}

		var input = Input.AnalogMove;
		if (input.Length == 0)
		{
			return;
		}

		var rotation = EyeAngles.ToRotation();
		var wishDirection = rotation.Forward * input.x + rotation.Left * input.y;

		if (wishDirection.Length > 0)
		{
			wishDirection = wishDirection.Normal;
		}

		Body.ApplyForce(wishDirection * MoveSpeed * Body.Mass);
	}

	private void HandleCoinSelect()
	{
		if (Mouse.Visibility == MouseVisibility.Hidden)
		{
			return;
		}


		var ray = Camera.ScreenPixelToRay(Mouse.Position);
		var tr = Scene.Trace.Ray(ray, 5000).WithAnyTags("gamepiece", "board").Run();

		if (tr.Hit && tr.GameObject.Components.TryGet<GamePiece>(out var currentPiece))
		{
			if (_lastHoveredPiece != null && _lastHoveredPiece != currentPiece)
			{
				_lastHoveredPiece.IsHovered = false;
			}

			currentPiece.IsHovered = true;
			_lastHoveredPiece = currentPiece;
		}
		else
		{
			_lastHoveredPiece?.IsHovered = false;
			_lastHoveredPiece = null;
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

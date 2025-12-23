using Sandbox;
using Sandbox.UI;
using static Sandbox.VertexLayout;

namespace Checkers;

public sealed class SpacePlayer : Component
{
	[Property] public float MoveSpeed { get; set; } = 200f;

	[Property] public Angles EyeAngles { get; set; }
	[Property, RequireComponent] public Rigidbody Body { get; set; }
	[Property, RequireComponent] public SphereCollider Collider { get; set; }

	[Property] public float LinearDamping { get; set; } = 5f;
	[Property] public float AngularDamping { get; set; } = 1f;
	[Property] public float Radius { get; set; } = 4f;

	protected override void OnAwake()
	{
		Body.Gravity = false;
		Body.LinearDamping = LinearDamping;
		Body.AngularDamping = AngularDamping;
		Collider.Radius = Radius;
	}

	protected override void OnStart()
	{
		Mouse.Visibility = MouseVisibility.Visible;
	}

	protected override void DrawGizmos()
	{
	}

	protected override void OnUpdate()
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

		if (Input.Pressed("attack1"))
		{
			var camera = GetComponentInChildren<CameraComponent>();
			var ray = camera.ScreenPixelToRay(Mouse.Position);

			var tr = Scene.Trace.Ray(ray, 5000).WithTag("gamepiece").Run();

			if(tr.Hit)
			{
				var gamePiece = tr.GameObject.GetComponent<GamePiece>();
				gamePiece.SetSelected(true);
			}

			//Gizmo.Draw.Color = Color.Red;
			//Gizmo.Draw.LineThickness = 8;
			//Gizmo.Draw.SolidSphere(tr.EndPosition, 8);
		}


		GetComponentInChildren<CameraComponent>().WorldRotation = EyeAngles.ToRotation();
	}

	protected override void OnFixedUpdate()
	{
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
}



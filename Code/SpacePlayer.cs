using Sandbox;
using Sandbox.UI;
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

}

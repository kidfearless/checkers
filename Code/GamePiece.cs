using Sandbox;
using System;
using System.Threading.Tasks;

namespace Checkers
{
	public class GamePiece : Component
	{
		private bool _isSelected;
		[Property, Sync] public bool IsSelected { get => _isSelected; set => _isSelected = value && IsSelectable; }
		[Property, Sync] public bool IsHovered { get; set; }
		[Property] public float LerpSpeed { get; set; } = 10f;
		[Property] public float LiftHeight { get; set; } = 2f;
		[Property] public float HoverHeight { get; set; } = 1f;
		[Property] public bool IsSelectable { get; set; } = true;

		[Property, Sync] public bool IsMoving { get; set; }
		[Property] public float JumpHeight { get; set; } = 40;
		[Property] public float TargetDepth { get; set; } = 20;
		[Property] public float KillTime { get; set; } = 1;
		[Property] public float RotationScale { get; set; } = 1;

		private float _heightOffset;

		protected override void OnStart()
		{
			Tags.Add("gamepiece");
			base.OnStart();
		}

		protected override void OnUpdate()
		{
			if (IsMoving)
			{
				return;
			}

			HandleHover();
		}

		private void HandleHover()
		{
			float targetOffset = 0f;

			if (IsSelected)
			{
				targetOffset = LiftHeight;
			}
			else if (IsHovered)
			{
				targetOffset = HoverHeight;
			}

			var newOffset = MathX.Lerp(_heightOffset, targetOffset, Time.Delta * LerpSpeed);
			var addOffset = newOffset - _heightOffset;
			_heightOffset = newOffset;

			var currentPos = LocalPosition;
			LocalPosition = currentPos + Vector3.Up * addOffset;
		}

		public async Task LerpTo(Vector3 globalEndPosition, float duration = 0.5f)
		{
			if (IsMoving)
			{
				return;
			}

			IsMoving = true;

			_heightOffset = 0;

			Vector3 startPos = WorldPosition;
			float arcPeak = LiftHeight * 1.5f;
			float startTime = Time.Now;

			while (Time.Now - startTime < duration)
			{
				float timePassed = Time.Now - startTime;

				float t = timePassed / duration;
				t = Math.Clamp(t, 0f, 1f);

				float movementT = t * t * (3f - 2f * t);

				Vector3 currentPos = Vector3.Lerp(startPos, globalEndPosition, movementT);

				float heightAdjustment = MathF.Sin(t * MathF.PI) * arcPeak;

				currentPos.z += heightAdjustment;

				WorldPosition = currentPos;

				await Task.Frame();
			}

			WorldPosition = globalEndPosition;
			IsMoving = false;
		}

		[Button]
		protected async Task TestDie()
		{
			Vector3 startPos = WorldPosition;
			Rotation startRot = WorldRotation;
			await Die();
			WorldPosition = startPos;
			WorldRotation = startRot;
		}

		/// <summary>
		/// Animates the piece flipping into the air and falling through the board.
		/// </summary>
		public async Task Die()
		{
			if (IsMoving)
			{
				return;
			}

			IsMoving = true;
			IsSelectable = false;

			Vector3 startPos = WorldPosition;
			Rotation startRot = WorldRotation;
			float startTime = Time.Now;

			while (Time.Now - startTime < KillTime)
			{
				float t = (Time.Now - startTime) / KillTime;
				t = Math.Clamp(t, 0f, 1f);

				// Vertical movement: Quadratic jump + linear fall
				// Resulting in Z starting at 0 and ending at -20
				float verticalOffset = (MathF.Sin(t * MathF.PI) * JumpHeight) - (t * TargetDepth);
				WorldPosition = startPos + Vector3.Up * verticalOffset;

				// Flip rotation: Rotate 360 degrees on the Pitch axis
				WorldRotation = startRot * Rotation.FromPitch(t * RotationScale * 360f);

				await Task.Frame();
			}
			IsMoving = false;
			//GameObject.Destroy();
		}
	}
}

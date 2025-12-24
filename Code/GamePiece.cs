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
			float arcPeak = LiftHeight * 1.5f; float startTime = Time.Now;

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
	}
}

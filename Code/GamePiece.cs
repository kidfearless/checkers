using System;

namespace Checkers;

public class GamePiece : Component
{
	[Property] public bool IsSelected { get; set; }
	[Property] public float LerpSpeed { get; set; } = 5;
	[Property] public float LiftHeight { get; set; } = 3;

	protected Vector3? _targetDestination;
	protected override void OnStart()
	{
		this.Tags.Add("gamepiece");
		base.OnStart();
	}

	public void SetSelected(bool value)
	{
		if (value)
		{
			_targetDestination = LocalPosition + (Vector3.Up * LiftHeight);
		}
		else
		{
			_targetDestination = LocalPosition - (Vector3.Up * LiftHeight);

		}
		IsSelected = value;
	}

	protected override void OnFixedUpdate()
	{
		if (_targetDestination.HasValue)
		{

			float dtime = Math.Min(Time.Delta * LerpSpeed, 1);
			Vector3 newPos = Vector3.Lerp(this.LocalPosition, _targetDestination.Value, dtime);

			this.LocalPosition = newPos;
		}

	}
}

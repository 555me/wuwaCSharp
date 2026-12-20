using System;
using System.Runtime.CompilerServices;
using Aki.Config;
using UnrealEngine;

public class AiAlertTypeContext : IAiAlertTypeContext
{
	public required Entity Entity { get; init; }

	public required int EntityId { get; init; }

	public required AActor TrackActor { get; init; }

	public required AiAlert Config
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		init
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public required Func<float> AlertValueGetter { get; init; }

	public required Action ResetAlertValueAction { get; init; }

	public float GetAlertValue()
	{
		return AlertValueGetter();
	}

	public void ResetAlertValue()
	{
		ResetAlertValueAction();
	}
}

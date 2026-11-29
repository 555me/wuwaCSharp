using Aki.Config;
using UnrealEngine;

public interface IAiAlertTypeContext
{
	Entity Entity { get; }

	int EntityId { get; }

	AActor TrackActor { get; }

	AiAlert Config { get; }

	float GetAlertValue();

	void ResetAlertValue();
}

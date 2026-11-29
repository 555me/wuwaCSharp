using UnrealEngine;

namespace CSharpScript.Game.Module.Interaction;

public class InteractionDefine
{
	public const int LERP_TIME = 500;

	public const int AUTO_PICKUP_TIME_INTERVAL = 300;

	public static readonly FName autoPickUpTag = new FName("AutoPickUp");

	public const string BASE_QUALITY_COLOR = "c7c7c7";

	public const int INTERACT_GUIDE_MAX_TEXT_WIDTH = 760;

	static InteractionDefine()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}

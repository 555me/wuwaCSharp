using Aki.Config;
using UnrealEngine;

public class GameplayCueHookUp : GameplayCueBase
{
	private GameplayCueHookCommonItem? HookItem;

	protected override void OnInit()
	{
	}

	protected override void OnTick(float delta)
	{
	}

	protected override void OnCreate()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		HookItem = GameplayCueHookCommonItem.Spawn(ActorInternal, FNameUtil.GetDynamicFName(CueConfig.Socket).Value, GetTargetPosition(), CueConfig.Resources());
	}

	protected override void OnDestroy()
	{
		HookItem.Destroy();
	}

	private FVectorDouble GetTargetPosition()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Vector value = CueConfig.Location.Value;
		FTransformDouble val = ((AActor)ActorInternal).D_GetTransform();
		FVectorDouble val2 = new FVectorDouble((double)value.X, (double)value.Y, (double)value.Z);
		return val.TransformPositionNoScale(ref val2);
	}
}

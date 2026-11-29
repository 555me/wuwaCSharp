using System;
using CSharpScript.Game.Effect;
using UnrealEngine;

internal class RangeFailedEffectFixedPointHandler : RangeFailedEffectHandler
{
	private static bool FixedPointValid(RangeFailedParameterContext context)
	{
		if (context.IsValid() && context.RangeFailedEffectCenterPos != null)
		{
			return context.RangeFailedEffectRadius > 0f;
		}
		return false;
	}

	protected override bool CanHandle(RangeFailedParameterContext context)
	{
		return FixedPointValid(context);
	}

	protected override bool ShouldStop(RangeFailedParameterContext context)
	{
		return FixedPointValid(context);
	}

	protected override void ExecuteProcessing(RangeFailedParameterContext context)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		EffectSystem instance = EffectSystem.Instance;
		UWorld? world = GlobalData.World;
		FVectorDouble val = context.RangeFailedEffectCenterPos.ToUeVector(false);
		instance.SpawnEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref Rotator.ZeroRotator, ref val, ref Vector.OneVector)), context.RangeFailedEffectPath, "[QuestFailedBehaviorNode.RangeFailedEffectFixedPointHandler]", null, EEffectType.Scene, null, (ELoadEffectResult result, int handle) =>
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			if (result != ELoadEffectResult.Success)
			{
				Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "GeneralLogicTree:CheckPointEffectController.SpawnEffect 错误", new ReadOnlySpan<(string, object)>(("result", (object)result)));
			}
			else if (handle != 0)
			{
				context.RangeEffectHandleId = handle;
				EffectSystem.Instance.SetEffectDataFloatConstParam(handle, FNameUtil.GetDynamicFName("CircleRadius").Value, context.RangeFailedEffectRadius);
				EffectSystem.Instance.RegisterCustomCheckOwnerFunc(handle, (int _) => context.RangeEffectHandleId != 0);
			}
		});
	}
}

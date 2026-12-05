using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowEnableSplineMoveModel : LevelFlowActionBase
{
	private EnableSplineMoveModel? InParams;

	private GeneralContext? Context;

	private TimerHandle? DelayExecuteHandle;

	private const int CHECK_BASE_CHARACTER_INTERVAL = 500;

	public LevelFlowEnableSplineMoveModel Init(EnableSplineMoveModel inParams, GeneralContext? context)
	{
		InParams = inParams;
		Context = context;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected Obj, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		ISplineMoveConfig config = InParams.Config;
		GeneralContext context = Context;
		if (context is TriggerContext triggerContext)
		{
			if (triggerContext.TriggerEntityId.HasValue)
			{
				EntitySystem.Instance.Get(triggerContext.TriggerEntityId.Value);
			}
			if (triggerContext.OtherEntityId.HasValue)
			{
				EntitySystem.Instance.Get(triggerContext.OtherEntityId.Value);
			}
		}
		ETargetEntityType type = config.Target.Type;
		Entity val;
		if ((int)type != 2)
		{
			if ((int)type != 3)
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)6, "EnableSplineMoveModel不接受此对象类型", new ReadOnlySpan<(string, object)>(("Type", (object)config.Target.Type)));
				FinishExecute(isSuccess: false);
				return;
			}
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
			{
				if (DelayExecuteHandle == null)
				{
					DelayExecuteHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnRefreshBaseCharacter, 500f, 1f, (Stat)null, (string)null, true);
				}
				return;
			}
			val = Global.BaseCharacter.GetEntityNoBlueprint();
		}
		else
		{
			if (!(context is TriggerContext triggerContext2))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Type", config.Target.Type);
				buffer[1] = ("ContextType", context.Type);
				instance.Error((ELogModule)119, (ELogAuthor)6, "EnableSplineMoveModel: Triggered类型必须对应TriggerContext", (ReadOnlySpan<(string, object)>)buffer);
				FinishExecute(isSuccess: false);
				return;
			}
			val = EntitySystem.Instance.Get(triggerContext2.OtherEntityId.Value);
			if (val == null || !((ObjectBase)val).Valid)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Type", config.Target.Type);
				buffer2[1] = ("ContextType", context.Type);
				instance2.Error((ELogModule)119, (ELogAuthor)6, "EnableSplineMoveModel: 未找到合法的触发者实体", (ReadOnlySpan<(string, object)>)buffer2);
				FinishExecute(isSuccess: false);
				return;
			}
		}
		BaseSplineMoveComponent baseSplineMoveComponent = ((val != null) ? val.GetComponent<BaseSplineMoveComponent>() : null);
		if (baseSplineMoveComponent == null || !((EntityComponent)baseSplineMoveComponent).Valid)
		{
			FinishExecute(isSuccess: false);
			return;
		}
		if ((int)config.Type == 0)
		{
			IOpenSplineMove val2 = (IOpenSplineMove)(object)((config is IOpenSplineMove) ? config : null);
			if (val2 != null)
			{
				baseSplineMoveComponent.StartSplineMove(config.SplineEntityId, val2.Pattern);
				goto IL_0292;
			}
		}
		baseSplineMoveComponent.EndSplineMove(config.SplineEntityId);
		goto IL_0292;
		IL_0292:
		FinishExecute(isSuccess: true);
	}

	private void OnRefreshBaseCharacter(float _)
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null && ((UnrealObject)baseCharacter).IsValid())
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayExecuteHandle);
			Execute();
		}
	}
}

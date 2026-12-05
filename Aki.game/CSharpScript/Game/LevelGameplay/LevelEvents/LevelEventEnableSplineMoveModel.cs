using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEnableSplineMoveModel(int Id) : LevelEventBase(Id)
{
	private const int CHECK_BASE_CHARACTER_INTERVAL = 500;

	private EnableSplineMoveModel? InParams;

	private TimerHandle? DelayExecuteHandle;

	private readonly List<(ActionParams, GeneralContext)> DelayExecuteList = new List<(ActionParams, GeneralContext)>();

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Invalid comparison between Unknown and I4
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected Obj, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			FinishExecute(value: false);
			return;
		}
		InParams = (EnableSplineMoveModel?)(object)((inParams is EnableSplineMoveModel) ? inParams : null);
		ISplineMoveConfig config = InParams.Config;
		TriggerContext triggerContext = context as TriggerContext;
		if (triggerContext != null)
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
		Entity val = null;
		bool allowInherit = false;
		ETargetEntityType type = config.Target.Type;
		if ((int)type != 2)
		{
			if ((int)type != 3)
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)6, "EnableSplineMoveModel不接受此对象类型", new ReadOnlySpan<(string, object)>(("Type", (object)config.Target.Type)));
				FinishExecute(value: false);
				return;
			}
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
			{
				DelayExecuteList.Add((inParams, context));
				if (DelayExecuteHandle == null)
				{
					DelayExecuteHandle = TimerSystem.Instance.Forever((TTimerAction)OnRefreshBaseCharacter, 500f, 1f, (Stat)null, (string)null, true);
				}
				return;
			}
			val = Global.BaseCharacter.GetEntityNoBlueprint();
			allowInherit = (int)((IPlayerEntity)config.Target).PlayerTargetType.GetValueOrDefault() == 1;
		}
		else
		{
			if (triggerContext == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Type", config.Target.Type);
				buffer[1] = ("ContextType", context.Type);
				instance.Error((ELogModule)119, (ELogAuthor)6, "EnableSplineMoveModel: Triggered类型必须对应TriggerContext", (ReadOnlySpan<(string, object)>)buffer);
				FinishExecute(value: false);
				return;
			}
			val = EntitySystem.Instance.Get(triggerContext.OtherEntityId.Value);
			if (val == null || !((ObjectBase)val).Valid)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Type", config.Target.Type);
				buffer2[1] = ("ContextType", context.Type);
				instance2.Error((ELogModule)119, (ELogAuthor)6, "EnableSplineMoveModel: 未找到合法的触发者实体", (ReadOnlySpan<(string, object)>)buffer2);
				FinishExecute(value: false);
				return;
			}
		}
		BaseSplineMoveComponent baseSplineMoveComponent = ((val != null) ? val.GetComponent<BaseSplineMoveComponent>() : null);
		if (baseSplineMoveComponent == null || !((EntityComponent)baseSplineMoveComponent).Valid)
		{
			FinishExecute(value: false);
			return;
		}
		if ((int)config.Type == 0)
		{
			baseSplineMoveComponent.StartSplineMove(config.SplineEntityId, ((IOpenSplineMove)config).Pattern, allowInherit);
		}
		else
		{
			baseSplineMoveComponent.EndSplineMove(config.SplineEntityId);
		}
		FinishExecute(value: true);
	}

	private void OnRefreshBaseCharacter(float _)
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			return;
		}
		TimerSystem.Instance.Remove(DelayExecuteHandle);
		DelayExecuteHandle = null;
		foreach (var (inParams, context) in DelayExecuteList)
		{
			ExecuteNew(inParams, context);
		}
		DelayExecuteList.Clear();
	}

	protected override void OnReset()
	{
		InParams = null;
	}

	protected override void OnUpdateGuarantee()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_004d: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		if (InParams == null)
		{
			return;
		}
		EnableSplineMoveModel val = new EnableSplineMoveModel
		{
			Config = (ISplineMoveConfig)new ICloseSplineMove
			{
				Type = (ESplineMoveConfigType)1,
				Target = InParams.Config.Target,
				SplineEntityId = InParams.Config.SplineEntityId
			}
		};
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.DisableSplineMoveModel,
			Params = (ActionParams?)(object)val
		};
		ESplineMoveConfigType type = InParams.Config.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				EventSystem.Instance.Emit(EEventName.RemGuaranteeAction, Type, BaseContext, p, (bool?)true);
			}
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.AddGuaranteeAction, Type, BaseContext, p, (bool?)true);
		}
	}
}

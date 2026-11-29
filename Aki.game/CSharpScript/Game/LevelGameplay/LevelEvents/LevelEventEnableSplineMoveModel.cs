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

	private int? TriggeredEntityId;

	private readonly List<(ActionParams, GeneralContext)> DelayExecuteList = new List<(ActionParams, GeneralContext)>();

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Invalid comparison between Unknown and I4
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected Obj, but got Unknown
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			FinishExecute(value: false);
			return;
		}
		InParams = (EnableSplineMoveModel?)(object)((inParams is EnableSplineMoveModel) ? inParams : null);
		ISplineMoveConfig config = InParams.Config;
		TriggeredEntityId = null;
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
				Log.Instance.Error((ELogModule)122, (ELogAuthor)6, "EnableSplineMoveModel不接受此对象类型", new ReadOnlySpan<(string, object)>(("Type", (object)config.Target.Type)));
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
				instance.Error((ELogModule)122, (ELogAuthor)6, "EnableSplineMoveModel: Triggered类型必须对应TriggerContext", (ReadOnlySpan<(string, object)>)buffer);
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
				instance2.Error((ELogModule)122, (ELogAuthor)6, "EnableSplineMoveModel: 未找到合法的触发者实体", (ReadOnlySpan<(string, object)>)buffer2);
				FinishExecute(value: false);
				return;
			}
			TriggeredEntityId = triggerContext.OtherEntityId;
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
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		if (InParams == null)
		{
			return;
		}
		GuaranteeDisableSplineMoveParams guaranteeDisableSplineMoveParams = new GuaranteeDisableSplineMoveParams
		{
			TargetType = InParams.Config.Target.Type,
			SplineEntityId = InParams.Config.SplineEntityId,
			TriggeredEntityId = TriggeredEntityId
		};
		GuaranteeActionInfo p = new GuaranteeActionInfo
		{
			Name = EGuaranteeAction.DisableSplineMoveModel,
			Params = (ActionParams?)(object)guaranteeDisableSplineMoveParams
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

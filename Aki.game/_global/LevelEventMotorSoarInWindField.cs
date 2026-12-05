using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Vehicle.Motorcycle;
using UnrealEngine;

public class LevelEventMotorSoarInWindField : LevelEventBase
{
	public LevelEventMotorSoarInWindField(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected Obj, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Invalid comparison between Unknown and I4
		Log.Instance.Info((ELogModule)243, (ELogAuthor)6, "[MotorSoarInWindField]触发", default(ReadOnlySpan<(string, object)>));
		if (context.Type != EGeneralContextType.Trigger)
		{
			Log.Instance.Warn((ELogModule)243, (ELogAuthor)6, "[MotorSoarInWindField]必须使用Trigger触发", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!(context is TriggerContext triggerContext) || !triggerContext.OtherEntityId.HasValue)
		{
			Log.Instance.Warn((ELogModule)243, (ELogAuthor)6, "[MotorSoarInWindField]缺失OtherEntityId", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int value = triggerContext.OtherEntityId.Value;
		MotorcycleWindFieldComponent component = EntitySystem.Instance.GetComponent<MotorcycleWindFieldComponent>(value);
		if (component == null)
		{
			Log.Instance.Warn((ELogModule)243, (ELogAuthor)6, "[MotorSoarInWindField]的触发者必须带有WindFieldComp", new ReadOnlySpan<(string, object)>(("EntityId", (object)value)));
			return;
		}
		int value2 = triggerContext.TriggerEntityId.Value;
		BaseActorComponent component2 = EntitySystem.Instance.GetComponent<BaseActorComponent>(value2);
		Nullable val = null;
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			AActor? owner = component2.Owner;
			val = ((owner != null) ? new Nullable(owner.D_GetTransform()) : ((Nullable)null));
		}
		else
		{
			val = EntitySystem.Instance.GetComponent<CreatureDataComponent>(value2)?.D_GetTransform();
		}
		IMotorSoarInWindFieldControlType controlType = ((MotorSoarInWindField)((inParams is MotorSoarInWindField) ? inParams : null)).ControlType;
		EMotorSoarInWindFieldControlType type = controlType.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				Log.Instance.Info((ELogModule)243, (ELogAuthor)6, "[MotorSoarInWindField]触发 退出", default(ReadOnlySpan<(string, object)>));
				component.EndWindField(value2);
			}
		}
		else
		{
			Log.Instance.Info((ELogModule)243, (ELogAuthor)6, "[MotorSoarInWindField]触发 进入", default(ReadOnlySpan<(string, object)>));
			component.StartWindField(value2, val.Value, (IMotorSoarInWindFieldEnterWindField)controlType);
		}
	}
}

using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay;

public class GeneralContext : IStaticVariableResetter
{
	private static Dictionary<int, List<GeneralContext>> Pool;

	public EGeneralContextType? Type;

	public Nullable SubType;

	private bool InPool;

	static GeneralContext()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public virtual void Reset()
	{
		SubType = null;
	}

	protected static GeneralContext GetObj(EGeneralContextType type, Nullable subType, Func<GeneralContext> ctor)
	{
		GeneralContext generalContext = null;
		if (!Pool.TryGetValue((int)type, out List<GeneralContext> value))
		{
			value = new List<GeneralContext>();
			Pool[(int)type] = value;
		}
		if (value.Count > 0)
		{
			generalContext = value[value.Count - 1];
			value.RemoveAt(value.Count - 1);
			generalContext.InPool = false;
		}
		else
		{
			generalContext = ctor();
		}
		generalContext.SubType = subType;
		return generalContext;
	}

	public void Release()
	{
		Reset();
		if (!InPool)
		{
			if (!Pool.TryGetValue((int)Type.Value, out List<GeneralContext> value))
			{
				value = new List<GeneralContext>();
				Pool[(int)Type.Value] = value;
			}
			value.Add(this);
			InPool = true;
		}
	}

	public static GeneralContext? Copy(GeneralContext obj)
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		if (obj == null)
		{
			return null;
		}
		GeneralContext result = null;
		switch (obj.Type)
		{
		case EGeneralContextType.Quest:
			result = QuestContext.Create((obj as QuestContext).QuestId, obj.SubType);
			break;
		case EGeneralContextType.LevelPlay:
			result = LevelPlayContext.Create((obj as LevelPlayContext).LevelPlayId, obj.SubType);
			break;
		case EGeneralContextType.Entity:
			result = EntityContext.Create((obj as EntityContext).EntityId.GetValueOrDefault(), obj.SubType);
			break;
		case EGeneralContextType.InstanceDungeon:
			result = InstanceDungeonContext.Create((obj as InstanceDungeonContext).InstanceDungeonId.GetValueOrDefault(), 0, obj.SubType);
			break;
		case EGeneralContextType.Trigger:
		{
			TriggerContext triggerContext = obj as TriggerContext;
			result = TriggerContext.Create(triggerContext.TriggerEntityId.GetValueOrDefault(), triggerContext.OtherEntityId.GetValueOrDefault(), obj.SubType, triggerContext.TriggerType);
			break;
		}
		case EGeneralContextType.GeneralLogicTree:
		{
			GeneralLogicTreeContext generalLogicTreeContext = obj as GeneralLogicTreeContext;
			result = GeneralLogicTreeContext.Create(generalLogicTreeContext.BtType, generalLogicTreeContext.TreeIncId, generalLogicTreeContext.TreeConfigId, generalLogicTreeContext.NodeId, obj.SubType);
			break;
		}
		case EGeneralContextType.Guarantee:
		{
			GuaranteeContext guaranteeContext = obj as GuaranteeContext;
			result = GuaranteeContext.Create(obj.SubType, guaranteeContext.GuaranteeReason);
			break;
		}
		case EGeneralContextType.ClientEvent:
		{
			ClientEventContext clientEventContext = obj as ClientEventContext;
			result = ClientEventContext.Create(clientEventContext.EventName.Value, clientEventContext.Params);
			break;
		}
		case EGeneralContextType.Combination:
			result = CombinationContext.Create((obj as CombinationContext).Contexts.ToArray());
			break;
		case EGeneralContextType.DynamicInteract:
		{
			DynamicInteractContext dynamicInteractContext = obj as DynamicInteractContext;
			result = DynamicInteractContext.Create(dynamicInteractContext.EntityId.GetValueOrDefault(), dynamicInteractContext.FinalContext, obj.SubType);
			break;
		}
		case EGeneralContextType.Plot:
			result = PlotContext.Create((obj as PlotContext).FlowIncId, obj.SubType);
			break;
		case EGeneralContextType.SplinePointArrival:
		{
			SplinePointArrivalContext splinePointArrivalContext = obj as SplinePointArrivalContext;
			result = SplinePointArrivalContext.Create(splinePointArrivalContext.EntityId, splinePointArrivalContext.SplineId, splinePointArrivalContext.PointIndex);
			break;
		}
		case EGeneralContextType.CollectiblesDetection:
			result = CollectiblesDetectionContext.Create(obj.SubType);
			break;
		}
		return result;
	}

	public static T? ExtractContext<T>(GeneralContext context, EGeneralContextType targetType) where T : GeneralContext
	{
		if (context.Type == targetType)
		{
			return context as T;
		}
		EGeneralContextType? type = context.Type;
		if (type.HasValue && type == EGeneralContextType.Combination)
		{
			GeneralContext contextByType = (context as CombinationContext).GetContextByType<GeneralContext>(targetType);
			if (contextByType == null)
			{
				return null;
			}
			return contextByType as T;
		}
		return null;
	}

	public static void CreateStaticDefaultValue()
	{
		Pool = new Dictionary<int, List<GeneralContext>>();
	}

	public static void ResetStaticDefaultValue()
	{
		Pool = null;
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TTrapDefenseConditionStepUnion
{
	public TTrapDefenseConditionStep Type { get; set; }

	public object Value { get; set; }

	public TTrapDefenseConditionStepUnion()
	{
		Type = TTrapDefenseConditionStep.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrapDefenseConditionStepLoadAndRestoreMapT AsITrapDefenseConditionStepLoadAndRestoreMap()
	{
		return As<ITrapDefenseConditionStepLoadAndRestoreMapT>();
	}

	public static TTrapDefenseConditionStepUnion FromITrapDefenseConditionStepLoadAndRestoreMap(ITrapDefenseConditionStepLoadAndRestoreMapT _itrapdefenseconditionsteploadandrestoremap)
	{
		return new TTrapDefenseConditionStepUnion
		{
			Type = TTrapDefenseConditionStep.ITrapDefenseConditionStepLoadAndRestoreMap,
			Value = _itrapdefenseconditionsteploadandrestoremap
		};
	}

	public ITrapDefenseConditionStepMapChangeT AsITrapDefenseConditionStepMapChange()
	{
		return As<ITrapDefenseConditionStepMapChangeT>();
	}

	public static TTrapDefenseConditionStepUnion FromITrapDefenseConditionStepMapChange(ITrapDefenseConditionStepMapChangeT _itrapdefenseconditionstepmapchange)
	{
		return new TTrapDefenseConditionStepUnion
		{
			Type = TTrapDefenseConditionStep.ITrapDefenseConditionStepMapChange,
			Value = _itrapdefenseconditionstepmapchange
		};
	}

	public ITrapDefenseConditionStepPreviewT AsITrapDefenseConditionStepPreview()
	{
		return As<ITrapDefenseConditionStepPreviewT>();
	}

	public static TTrapDefenseConditionStepUnion FromITrapDefenseConditionStepPreview(ITrapDefenseConditionStepPreviewT _itrapdefenseconditionsteppreview)
	{
		return new TTrapDefenseConditionStepUnion
		{
			Type = TTrapDefenseConditionStep.ITrapDefenseConditionStepPreview,
			Value = _itrapdefenseconditionsteppreview
		};
	}

	public ITrapDefenseConditionStepRewardT AsITrapDefenseConditionStepReward()
	{
		return As<ITrapDefenseConditionStepRewardT>();
	}

	public static TTrapDefenseConditionStepUnion FromITrapDefenseConditionStepReward(ITrapDefenseConditionStepRewardT _itrapdefenseconditionstepreward)
	{
		return new TTrapDefenseConditionStepUnion
		{
			Type = TTrapDefenseConditionStep.ITrapDefenseConditionStepReward,
			Value = _itrapdefenseconditionstepreward
		};
	}

	public ITrapDefenseConditionStepSpawnMonsterT AsITrapDefenseConditionStepSpawnMonster()
	{
		return As<ITrapDefenseConditionStepSpawnMonsterT>();
	}

	public static TTrapDefenseConditionStepUnion FromITrapDefenseConditionStepSpawnMonster(ITrapDefenseConditionStepSpawnMonsterT _itrapdefenseconditionstepspawnmonster)
	{
		return new TTrapDefenseConditionStepUnion
		{
			Type = TTrapDefenseConditionStep.ITrapDefenseConditionStepSpawnMonster,
			Value = _itrapdefenseconditionstepspawnmonster
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTrapDefenseConditionStepUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTrapDefenseConditionStep.ITrapDefenseConditionStepLoadAndRestoreMap => ITrapDefenseConditionStepLoadAndRestoreMap.Pack(builder, _o.AsITrapDefenseConditionStepLoadAndRestoreMap()).Value, 
			TTrapDefenseConditionStep.ITrapDefenseConditionStepMapChange => ITrapDefenseConditionStepMapChange.Pack(builder, _o.AsITrapDefenseConditionStepMapChange()).Value, 
			TTrapDefenseConditionStep.ITrapDefenseConditionStepPreview => ITrapDefenseConditionStepPreview.Pack(builder, _o.AsITrapDefenseConditionStepPreview()).Value, 
			TTrapDefenseConditionStep.ITrapDefenseConditionStepReward => ITrapDefenseConditionStepReward.Pack(builder, _o.AsITrapDefenseConditionStepReward()).Value, 
			TTrapDefenseConditionStep.ITrapDefenseConditionStepSpawnMonster => ITrapDefenseConditionStepSpawnMonster.Pack(builder, _o.AsITrapDefenseConditionStepSpawnMonster()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrapDefenseConditionStepBase_UnionUnion
{
	public ITrapDefenseConditionStepBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITrapDefenseConditionStepBase_UnionUnion()
	{
		Type = ITrapDefenseConditionStepBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrapDefenseConditionStepBaseT AsITrapDefenseConditionStepBase()
	{
		return As<ITrapDefenseConditionStepBaseT>();
	}

	public static ITrapDefenseConditionStepBase_UnionUnion FromITrapDefenseConditionStepBase(ITrapDefenseConditionStepBaseT _itrapdefenseconditionstepbase)
	{
		return new ITrapDefenseConditionStepBase_UnionUnion
		{
			Type = ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepBase,
			Value = _itrapdefenseconditionstepbase
		};
	}

	public ITrapDefenseConditionStepRewardT AsITrapDefenseConditionStepReward()
	{
		return As<ITrapDefenseConditionStepRewardT>();
	}

	public static ITrapDefenseConditionStepBase_UnionUnion FromITrapDefenseConditionStepReward(ITrapDefenseConditionStepRewardT _itrapdefenseconditionstepreward)
	{
		return new ITrapDefenseConditionStepBase_UnionUnion
		{
			Type = ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepReward,
			Value = _itrapdefenseconditionstepreward
		};
	}

	public ITrapDefenseConditionStepMapChangeT AsITrapDefenseConditionStepMapChange()
	{
		return As<ITrapDefenseConditionStepMapChangeT>();
	}

	public static ITrapDefenseConditionStepBase_UnionUnion FromITrapDefenseConditionStepMapChange(ITrapDefenseConditionStepMapChangeT _itrapdefenseconditionstepmapchange)
	{
		return new ITrapDefenseConditionStepBase_UnionUnion
		{
			Type = ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepMapChange,
			Value = _itrapdefenseconditionstepmapchange
		};
	}

	public ITrapDefenseConditionStepPreviewT AsITrapDefenseConditionStepPreview()
	{
		return As<ITrapDefenseConditionStepPreviewT>();
	}

	public static ITrapDefenseConditionStepBase_UnionUnion FromITrapDefenseConditionStepPreview(ITrapDefenseConditionStepPreviewT _itrapdefenseconditionsteppreview)
	{
		return new ITrapDefenseConditionStepBase_UnionUnion
		{
			Type = ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepPreview,
			Value = _itrapdefenseconditionsteppreview
		};
	}

	public ITrapDefenseConditionStepSpawnMonsterT AsITrapDefenseConditionStepSpawnMonster()
	{
		return As<ITrapDefenseConditionStepSpawnMonsterT>();
	}

	public static ITrapDefenseConditionStepBase_UnionUnion FromITrapDefenseConditionStepSpawnMonster(ITrapDefenseConditionStepSpawnMonsterT _itrapdefenseconditionstepspawnmonster)
	{
		return new ITrapDefenseConditionStepBase_UnionUnion
		{
			Type = ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepSpawnMonster,
			Value = _itrapdefenseconditionstepspawnmonster
		};
	}

	public ITrapDefenseConditionStepLoadAndRestoreMapT AsITrapDefenseConditionStepLoadAndRestoreMap()
	{
		return As<ITrapDefenseConditionStepLoadAndRestoreMapT>();
	}

	public static ITrapDefenseConditionStepBase_UnionUnion FromITrapDefenseConditionStepLoadAndRestoreMap(ITrapDefenseConditionStepLoadAndRestoreMapT _itrapdefenseconditionsteploadandrestoremap)
	{
		return new ITrapDefenseConditionStepBase_UnionUnion
		{
			Type = ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepLoadAndRestoreMap,
			Value = _itrapdefenseconditionsteploadandrestoremap
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITrapDefenseConditionStepBase_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepBase => ITrapDefenseConditionStepBase.Pack(builder, _o.AsITrapDefenseConditionStepBase()).Value, 
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepReward => ITrapDefenseConditionStepReward.Pack(builder, _o.AsITrapDefenseConditionStepReward()).Value, 
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepMapChange => ITrapDefenseConditionStepMapChange.Pack(builder, _o.AsITrapDefenseConditionStepMapChange()).Value, 
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepPreview => ITrapDefenseConditionStepPreview.Pack(builder, _o.AsITrapDefenseConditionStepPreview()).Value, 
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepSpawnMonster => ITrapDefenseConditionStepSpawnMonster.Pack(builder, _o.AsITrapDefenseConditionStepSpawnMonster()).Value, 
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepLoadAndRestoreMap => ITrapDefenseConditionStepLoadAndRestoreMap.Pack(builder, _o.AsITrapDefenseConditionStepLoadAndRestoreMap()).Value, 
			_ => 0, 
		};
	}
}

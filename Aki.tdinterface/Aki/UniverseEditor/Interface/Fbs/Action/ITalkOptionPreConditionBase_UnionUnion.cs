using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionPreConditionBase_UnionUnion
{
	public ITalkOptionPreConditionBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITalkOptionPreConditionBase_UnionUnion()
	{
		Type = ITalkOptionPreConditionBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkOptionPreConditionBaseT AsITalkOptionPreConditionBase()
	{
		return As<ITalkOptionPreConditionBaseT>();
	}

	public static ITalkOptionPreConditionBase_UnionUnion FromITalkOptionPreConditionBase(ITalkOptionPreConditionBaseT _italkoptionpreconditionbase)
	{
		return new ITalkOptionPreConditionBase_UnionUnion
		{
			Type = ITalkOptionPreConditionBase_Union.ITalkOptionPreConditionBase,
			Value = _italkoptionpreconditionbase
		};
	}

	public ITalkOptionPreOptionT AsITalkOptionPreOption()
	{
		return As<ITalkOptionPreOptionT>();
	}

	public static ITalkOptionPreConditionBase_UnionUnion FromITalkOptionPreOption(ITalkOptionPreOptionT _italkoptionpreoption)
	{
		return new ITalkOptionPreConditionBase_UnionUnion
		{
			Type = ITalkOptionPreConditionBase_Union.ITalkOptionPreOption,
			Value = _italkoptionpreoption
		};
	}

	public ITalkOptionConditionT AsITalkOptionCondition()
	{
		return As<ITalkOptionConditionT>();
	}

	public static ITalkOptionPreConditionBase_UnionUnion FromITalkOptionCondition(ITalkOptionConditionT _italkoptioncondition)
	{
		return new ITalkOptionPreConditionBase_UnionUnion
		{
			Type = ITalkOptionPreConditionBase_Union.ITalkOptionCondition,
			Value = _italkoptioncondition
		};
	}

	public ITalkOptionFirstSelectT AsITalkOptionFirstSelect()
	{
		return As<ITalkOptionFirstSelectT>();
	}

	public static ITalkOptionPreConditionBase_UnionUnion FromITalkOptionFirstSelect(ITalkOptionFirstSelectT _italkoptionfirstselect)
	{
		return new ITalkOptionPreConditionBase_UnionUnion
		{
			Type = ITalkOptionPreConditionBase_Union.ITalkOptionFirstSelect,
			Value = _italkoptionfirstselect
		};
	}

	public ITalkOptionSystemConditionT AsITalkOptionSystemCondition()
	{
		return As<ITalkOptionSystemConditionT>();
	}

	public static ITalkOptionPreConditionBase_UnionUnion FromITalkOptionSystemCondition(ITalkOptionSystemConditionT _italkoptionsystemcondition)
	{
		return new ITalkOptionPreConditionBase_UnionUnion
		{
			Type = ITalkOptionPreConditionBase_Union.ITalkOptionSystemCondition,
			Value = _italkoptionsystemcondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITalkOptionPreConditionBase_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITalkOptionPreConditionBase_Union.ITalkOptionPreConditionBase => ITalkOptionPreConditionBase.Pack(builder, _o.AsITalkOptionPreConditionBase()).Value, 
			ITalkOptionPreConditionBase_Union.ITalkOptionPreOption => ITalkOptionPreOption.Pack(builder, _o.AsITalkOptionPreOption()).Value, 
			ITalkOptionPreConditionBase_Union.ITalkOptionCondition => ITalkOptionCondition.Pack(builder, _o.AsITalkOptionCondition()).Value, 
			ITalkOptionPreConditionBase_Union.ITalkOptionFirstSelect => ITalkOptionFirstSelect.Pack(builder, _o.AsITalkOptionFirstSelect()).Value, 
			ITalkOptionPreConditionBase_Union.ITalkOptionSystemCondition => ITalkOptionSystemCondition.Pack(builder, _o.AsITalkOptionSystemCondition()).Value, 
			_ => 0, 
		};
	}
}

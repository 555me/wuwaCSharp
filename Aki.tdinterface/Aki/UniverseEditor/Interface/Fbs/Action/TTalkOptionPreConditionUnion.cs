using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTalkOptionPreConditionUnion
{
	public TTalkOptionPreCondition Type { get; set; }

	public object Value { get; set; }

	public TTalkOptionPreConditionUnion()
	{
		Type = TTalkOptionPreCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkOptionConditionT AsITalkOptionCondition()
	{
		return As<ITalkOptionConditionT>();
	}

	public static TTalkOptionPreConditionUnion FromITalkOptionCondition(ITalkOptionConditionT _italkoptioncondition)
	{
		return new TTalkOptionPreConditionUnion
		{
			Type = TTalkOptionPreCondition.ITalkOptionCondition,
			Value = _italkoptioncondition
		};
	}

	public ITalkOptionFirstSelectT AsITalkOptionFirstSelect()
	{
		return As<ITalkOptionFirstSelectT>();
	}

	public static TTalkOptionPreConditionUnion FromITalkOptionFirstSelect(ITalkOptionFirstSelectT _italkoptionfirstselect)
	{
		return new TTalkOptionPreConditionUnion
		{
			Type = TTalkOptionPreCondition.ITalkOptionFirstSelect,
			Value = _italkoptionfirstselect
		};
	}

	public ITalkOptionPreOptionT AsITalkOptionPreOption()
	{
		return As<ITalkOptionPreOptionT>();
	}

	public static TTalkOptionPreConditionUnion FromITalkOptionPreOption(ITalkOptionPreOptionT _italkoptionpreoption)
	{
		return new TTalkOptionPreConditionUnion
		{
			Type = TTalkOptionPreCondition.ITalkOptionPreOption,
			Value = _italkoptionpreoption
		};
	}

	public ITalkOptionSystemConditionT AsITalkOptionSystemCondition()
	{
		return As<ITalkOptionSystemConditionT>();
	}

	public static TTalkOptionPreConditionUnion FromITalkOptionSystemCondition(ITalkOptionSystemConditionT _italkoptionsystemcondition)
	{
		return new TTalkOptionPreConditionUnion
		{
			Type = TTalkOptionPreCondition.ITalkOptionSystemCondition,
			Value = _italkoptionsystemcondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTalkOptionPreConditionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTalkOptionPreCondition.ITalkOptionCondition => ITalkOptionCondition.Pack(builder, _o.AsITalkOptionCondition()).Value, 
			TTalkOptionPreCondition.ITalkOptionFirstSelect => ITalkOptionFirstSelect.Pack(builder, _o.AsITalkOptionFirstSelect()).Value, 
			TTalkOptionPreCondition.ITalkOptionPreOption => ITalkOptionPreOption.Pack(builder, _o.AsITalkOptionPreOption()).Value, 
			TTalkOptionPreCondition.ITalkOptionSystemCondition => ITalkOptionSystemCondition.Pack(builder, _o.AsITalkOptionSystemCondition()).Value, 
			_ => 0, 
		};
	}
}

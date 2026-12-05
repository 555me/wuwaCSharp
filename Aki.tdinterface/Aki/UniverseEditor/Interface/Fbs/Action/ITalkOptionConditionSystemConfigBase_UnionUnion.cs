using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionConditionSystemConfigBase_UnionUnion
{
	public ITalkOptionConditionSystemConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITalkOptionConditionSystemConfigBase_UnionUnion()
	{
		Type = ITalkOptionConditionSystemConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkOptionConditionSystemConfigBaseT AsITalkOptionConditionSystemConfigBase()
	{
		return As<ITalkOptionConditionSystemConfigBaseT>();
	}

	public static ITalkOptionConditionSystemConfigBase_UnionUnion FromITalkOptionConditionSystemConfigBase(ITalkOptionConditionSystemConfigBaseT _italkoptionconditionsystemconfigbase)
	{
		return new ITalkOptionConditionSystemConfigBase_UnionUnion
		{
			Type = ITalkOptionConditionSystemConfigBase_Union.ITalkOptionConditionSystemConfigBase,
			Value = _italkoptionconditionsystemconfigbase
		};
	}

	public ITalkOptionConditionSolarSchoolT AsITalkOptionConditionSolarSchool()
	{
		return As<ITalkOptionConditionSolarSchoolT>();
	}

	public static ITalkOptionConditionSystemConfigBase_UnionUnion FromITalkOptionConditionSolarSchool(ITalkOptionConditionSolarSchoolT _italkoptionconditionsolarschool)
	{
		return new ITalkOptionConditionSystemConfigBase_UnionUnion
		{
			Type = ITalkOptionConditionSystemConfigBase_Union.ITalkOptionConditionSolarSchool,
			Value = _italkoptionconditionsolarschool
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITalkOptionConditionSystemConfigBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITalkOptionConditionSystemConfigBase_Union.ITalkOptionConditionSystemConfigBase => ITalkOptionConditionSystemConfigBase.Pack(builder, _o.AsITalkOptionConditionSystemConfigBase()).Value, 
			ITalkOptionConditionSystemConfigBase_Union.ITalkOptionConditionSolarSchool => ITalkOptionConditionSolarSchool.Pack(builder, _o.AsITalkOptionConditionSolarSchool()).Value, 
			_ => 0, 
		};
	}
}

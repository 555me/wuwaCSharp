using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcGroupSequenceBlendAnimTypeBase_UnionUnion
{
	public INpcGroupSequenceBlendAnimTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public INpcGroupSequenceBlendAnimTypeBase_UnionUnion()
	{
		Type = INpcGroupSequenceBlendAnimTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcGroupSequenceBlendAnimTypeBaseT AsINpcGroupSequenceBlendAnimTypeBase()
	{
		return As<INpcGroupSequenceBlendAnimTypeBaseT>();
	}

	public static INpcGroupSequenceBlendAnimTypeBase_UnionUnion FromINpcGroupSequenceBlendAnimTypeBase(INpcGroupSequenceBlendAnimTypeBaseT _inpcgroupsequenceblendanimtypebase)
	{
		return new INpcGroupSequenceBlendAnimTypeBase_UnionUnion
		{
			Type = INpcGroupSequenceBlendAnimTypeBase_Union.INpcGroupSequenceBlendAnimTypeBase,
			Value = _inpcgroupsequenceblendanimtypebase
		};
	}

	public INpcGroupSequenceMontageBlendAnimTypeT AsINpcGroupSequenceMontageBlendAnimType()
	{
		return As<INpcGroupSequenceMontageBlendAnimTypeT>();
	}

	public static INpcGroupSequenceBlendAnimTypeBase_UnionUnion FromINpcGroupSequenceMontageBlendAnimType(INpcGroupSequenceMontageBlendAnimTypeT _inpcgroupsequencemontageblendanimtype)
	{
		return new INpcGroupSequenceBlendAnimTypeBase_UnionUnion
		{
			Type = INpcGroupSequenceBlendAnimTypeBase_Union.INpcGroupSequenceMontageBlendAnimType,
			Value = _inpcgroupsequencemontageblendanimtype
		};
	}

	public static int Pack(FlatBufferBuilder builder, INpcGroupSequenceBlendAnimTypeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INpcGroupSequenceBlendAnimTypeBase_Union.INpcGroupSequenceBlendAnimTypeBase => INpcGroupSequenceBlendAnimTypeBase.Pack(builder, _o.AsINpcGroupSequenceBlendAnimTypeBase()).Value, 
			INpcGroupSequenceBlendAnimTypeBase_Union.INpcGroupSequenceMontageBlendAnimType => INpcGroupSequenceMontageBlendAnimType.Pack(builder, _o.AsINpcGroupSequenceMontageBlendAnimType()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchDataLayersTransitionType_UnionUnion
{
	public ISwitchDataLayersTransitionType_Union Type { get; set; }

	public object Value { get; set; }

	public ISwitchDataLayersTransitionType_UnionUnion()
	{
		Type = ISwitchDataLayersTransitionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISwitchDataLayersTransitionTypeT AsISwitchDataLayersTransitionType()
	{
		return As<ISwitchDataLayersTransitionTypeT>();
	}

	public static ISwitchDataLayersTransitionType_UnionUnion FromISwitchDataLayersTransitionType(ISwitchDataLayersTransitionTypeT _iswitchdatalayerstransitiontype)
	{
		return new ISwitchDataLayersTransitionType_UnionUnion
		{
			Type = ISwitchDataLayersTransitionType_Union.ISwitchDataLayersTransitionType,
			Value = _iswitchdatalayerstransitiontype
		};
	}

	public ISwitchDataLayersTransitionWithSequenceT AsISwitchDataLayersTransitionWithSequence()
	{
		return As<ISwitchDataLayersTransitionWithSequenceT>();
	}

	public static ISwitchDataLayersTransitionType_UnionUnion FromISwitchDataLayersTransitionWithSequence(ISwitchDataLayersTransitionWithSequenceT _iswitchdatalayerstransitionwithsequence)
	{
		return new ISwitchDataLayersTransitionType_UnionUnion
		{
			Type = ISwitchDataLayersTransitionType_Union.ISwitchDataLayersTransitionWithSequence,
			Value = _iswitchdatalayerstransitionwithsequence
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISwitchDataLayersTransitionType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISwitchDataLayersTransitionType_Union.ISwitchDataLayersTransitionType => ISwitchDataLayersTransitionType.Pack(builder, _o.AsISwitchDataLayersTransitionType()).Value, 
			ISwitchDataLayersTransitionType_Union.ISwitchDataLayersTransitionWithSequence => ISwitchDataLayersTransitionWithSequence.Pack(builder, _o.AsISwitchDataLayersTransitionWithSequence()).Value, 
			_ => 0, 
		};
	}
}

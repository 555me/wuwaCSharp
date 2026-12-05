using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TBlendAnimTypeUnion
{
	public TBlendAnimType Type { get; set; }

	public object Value { get; set; }

	public TBlendAnimTypeUnion()
	{
		Type = TBlendAnimType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetAnimSequenceBlendAnimTypeT AsISetAnimSequenceBlendAnimType()
	{
		return As<ISetAnimSequenceBlendAnimTypeT>();
	}

	public static TBlendAnimTypeUnion FromISetAnimSequenceBlendAnimType(ISetAnimSequenceBlendAnimTypeT _isetanimsequenceblendanimtype)
	{
		return new TBlendAnimTypeUnion
		{
			Type = TBlendAnimType.ISetAnimSequenceBlendAnimType,
			Value = _isetanimsequenceblendanimtype
		};
	}

	public ISetStateMachineBlendAnimTypeT AsISetStateMachineBlendAnimType()
	{
		return As<ISetStateMachineBlendAnimTypeT>();
	}

	public static TBlendAnimTypeUnion FromISetStateMachineBlendAnimType(ISetStateMachineBlendAnimTypeT _isetstatemachineblendanimtype)
	{
		return new TBlendAnimTypeUnion
		{
			Type = TBlendAnimType.ISetStateMachineBlendAnimType,
			Value = _isetstatemachineblendanimtype
		};
	}

	public static int Pack(FlatBufferBuilder builder, TBlendAnimTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TBlendAnimType.ISetAnimSequenceBlendAnimType => ISetAnimSequenceBlendAnimType.Pack(builder, _o.AsISetAnimSequenceBlendAnimType()).Value, 
			TBlendAnimType.ISetStateMachineBlendAnimType => ISetStateMachineBlendAnimType.Pack(builder, _o.AsISetStateMachineBlendAnimType()).Value, 
			_ => 0, 
		};
	}
}

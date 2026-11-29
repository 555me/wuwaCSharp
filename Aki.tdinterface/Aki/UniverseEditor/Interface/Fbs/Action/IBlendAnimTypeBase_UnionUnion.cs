using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBlendAnimTypeBase_UnionUnion
{
	public IBlendAnimTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IBlendAnimTypeBase_UnionUnion()
	{
		Type = IBlendAnimTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBlendAnimTypeBaseT AsIBlendAnimTypeBase()
	{
		return As<IBlendAnimTypeBaseT>();
	}

	public static IBlendAnimTypeBase_UnionUnion FromIBlendAnimTypeBase(IBlendAnimTypeBaseT _iblendanimtypebase)
	{
		return new IBlendAnimTypeBase_UnionUnion
		{
			Type = IBlendAnimTypeBase_Union.IBlendAnimTypeBase,
			Value = _iblendanimtypebase
		};
	}

	public ISetStateMachineBlendAnimTypeT AsISetStateMachineBlendAnimType()
	{
		return As<ISetStateMachineBlendAnimTypeT>();
	}

	public static IBlendAnimTypeBase_UnionUnion FromISetStateMachineBlendAnimType(ISetStateMachineBlendAnimTypeT _isetstatemachineblendanimtype)
	{
		return new IBlendAnimTypeBase_UnionUnion
		{
			Type = IBlendAnimTypeBase_Union.ISetStateMachineBlendAnimType,
			Value = _isetstatemachineblendanimtype
		};
	}

	public ISetAnimSequenceBlendAnimTypeT AsISetAnimSequenceBlendAnimType()
	{
		return As<ISetAnimSequenceBlendAnimTypeT>();
	}

	public static IBlendAnimTypeBase_UnionUnion FromISetAnimSequenceBlendAnimType(ISetAnimSequenceBlendAnimTypeT _isetanimsequenceblendanimtype)
	{
		return new IBlendAnimTypeBase_UnionUnion
		{
			Type = IBlendAnimTypeBase_Union.ISetAnimSequenceBlendAnimType,
			Value = _isetanimsequenceblendanimtype
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBlendAnimTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBlendAnimTypeBase_Union.IBlendAnimTypeBase => IBlendAnimTypeBase.Pack(builder, _o.AsIBlendAnimTypeBase()).Value, 
			IBlendAnimTypeBase_Union.ISetStateMachineBlendAnimType => ISetStateMachineBlendAnimType.Pack(builder, _o.AsISetStateMachineBlendAnimType()).Value, 
			IBlendAnimTypeBase_Union.ISetAnimSequenceBlendAnimType => ISetAnimSequenceBlendAnimType.Pack(builder, _o.AsISetAnimSequenceBlendAnimType()).Value, 
			_ => 0, 
		};
	}
}

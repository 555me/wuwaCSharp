using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IReboundType_UnionUnion
{
	public IReboundType_Union Type { get; set; }

	public object Value { get; set; }

	public IReboundType_UnionUnion()
	{
		Type = IReboundType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IReboundTypeT AsIReboundType()
	{
		return As<IReboundTypeT>();
	}

	public static IReboundType_UnionUnion FromIReboundType(IReboundTypeT _ireboundtype)
	{
		return new IReboundType_UnionUnion
		{
			Type = IReboundType_Union.IReboundType,
			Value = _ireboundtype
		};
	}

	public IForwardFrontReboundT AsIForwardFrontRebound()
	{
		return As<IForwardFrontReboundT>();
	}

	public static IReboundType_UnionUnion FromIForwardFrontRebound(IForwardFrontReboundT _iforwardfrontrebound)
	{
		return new IReboundType_UnionUnion
		{
			Type = IReboundType_Union.IForwardFrontRebound,
			Value = _iforwardfrontrebound
		};
	}

	public static int Pack(FlatBufferBuilder builder, IReboundType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IReboundType_Union.IReboundType => IReboundType.Pack(builder, _o.AsIReboundType()).Value, 
			IReboundType_Union.IForwardFrontRebound => IForwardFrontRebound.Pack(builder, _o.AsIForwardFrontRebound()).Value, 
			_ => 0, 
		};
	}
}

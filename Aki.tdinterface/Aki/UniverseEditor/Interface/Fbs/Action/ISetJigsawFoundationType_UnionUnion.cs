using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetJigsawFoundationType_UnionUnion
{
	public ISetJigsawFoundationType_Union Type { get; set; }

	public object Value { get; set; }

	public ISetJigsawFoundationType_UnionUnion()
	{
		Type = ISetJigsawFoundationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetJigsawFoundationTypeT AsISetJigsawFoundationType()
	{
		return As<ISetJigsawFoundationTypeT>();
	}

	public static ISetJigsawFoundationType_UnionUnion FromISetJigsawFoundationType(ISetJigsawFoundationTypeT _isetjigsawfoundationtype)
	{
		return new ISetJigsawFoundationType_UnionUnion
		{
			Type = ISetJigsawFoundationType_Union.ISetJigsawFoundationType,
			Value = _isetjigsawfoundationtype
		};
	}

	public ISetPieceStateT AsISetPieceState()
	{
		return As<ISetPieceStateT>();
	}

	public static ISetJigsawFoundationType_UnionUnion FromISetPieceState(ISetPieceStateT _isetpiecestate)
	{
		return new ISetJigsawFoundationType_UnionUnion
		{
			Type = ISetJigsawFoundationType_Union.ISetPieceState,
			Value = _isetpiecestate
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetJigsawFoundationType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetJigsawFoundationType_Union.ISetJigsawFoundationType => ISetJigsawFoundationType.Pack(builder, _o.AsISetJigsawFoundationType()).Value, 
			ISetJigsawFoundationType_Union.ISetPieceState => ISetPieceState.Pack(builder, _o.AsISetPieceState()).Value, 
			_ => 0, 
		};
	}
}

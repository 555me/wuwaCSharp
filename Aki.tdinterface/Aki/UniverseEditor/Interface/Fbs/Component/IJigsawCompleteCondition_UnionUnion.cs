using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IJigsawCompleteCondition_UnionUnion
{
	public IJigsawCompleteCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IJigsawCompleteCondition_UnionUnion()
	{
		Type = IJigsawCompleteCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IJigsawCompleteConditionT AsIJigsawCompleteCondition()
	{
		return As<IJigsawCompleteConditionT>();
	}

	public static IJigsawCompleteCondition_UnionUnion FromIJigsawCompleteCondition(IJigsawCompleteConditionT _ijigsawcompletecondition)
	{
		return new IJigsawCompleteCondition_UnionUnion
		{
			Type = IJigsawCompleteCondition_Union.IJigsawCompleteCondition,
			Value = _ijigsawcompletecondition
		};
	}

	public IActivateAllCorrectPieceT AsIActivateAllCorrectPiece()
	{
		return As<IActivateAllCorrectPieceT>();
	}

	public static IJigsawCompleteCondition_UnionUnion FromIActivateAllCorrectPiece(IActivateAllCorrectPieceT _iactivateallcorrectpiece)
	{
		return new IJigsawCompleteCondition_UnionUnion
		{
			Type = IJigsawCompleteCondition_Union.IActivateAllCorrectPiece,
			Value = _iactivateallcorrectpiece
		};
	}

	public IPutInTheSpecifiedPieceT AsIPutInTheSpecifiedPiece()
	{
		return As<IPutInTheSpecifiedPieceT>();
	}

	public static IJigsawCompleteCondition_UnionUnion FromIPutInTheSpecifiedPiece(IPutInTheSpecifiedPieceT _iputinthespecifiedpiece)
	{
		return new IJigsawCompleteCondition_UnionUnion
		{
			Type = IJigsawCompleteCondition_Union.IPutInTheSpecifiedPiece,
			Value = _iputinthespecifiedpiece
		};
	}

	public IActiveRenjuPieceT AsIActiveRenjuPiece()
	{
		return As<IActiveRenjuPieceT>();
	}

	public static IJigsawCompleteCondition_UnionUnion FromIActiveRenjuPiece(IActiveRenjuPieceT _iactiverenjupiece)
	{
		return new IJigsawCompleteCondition_UnionUnion
		{
			Type = IJigsawCompleteCondition_Union.IActiveRenjuPiece,
			Value = _iactiverenjupiece
		};
	}

	public IActivateSpecifiedPieceT AsIActivateSpecifiedPiece()
	{
		return As<IActivateSpecifiedPieceT>();
	}

	public static IJigsawCompleteCondition_UnionUnion FromIActivateSpecifiedPiece(IActivateSpecifiedPieceT _iactivatespecifiedpiece)
	{
		return new IJigsawCompleteCondition_UnionUnion
		{
			Type = IJigsawCompleteCondition_Union.IActivateSpecifiedPiece,
			Value = _iactivatespecifiedpiece
		};
	}

	public static int Pack(FlatBufferBuilder builder, IJigsawCompleteCondition_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IJigsawCompleteCondition_Union.IJigsawCompleteCondition => IJigsawCompleteCondition.Pack(builder, _o.AsIJigsawCompleteCondition()).Value, 
			IJigsawCompleteCondition_Union.IActivateAllCorrectPiece => IActivateAllCorrectPiece.Pack(builder, _o.AsIActivateAllCorrectPiece()).Value, 
			IJigsawCompleteCondition_Union.IPutInTheSpecifiedPiece => IPutInTheSpecifiedPiece.Pack(builder, _o.AsIPutInTheSpecifiedPiece()).Value, 
			IJigsawCompleteCondition_Union.IActiveRenjuPiece => IActiveRenjuPiece.Pack(builder, _o.AsIActiveRenjuPiece()).Value, 
			IJigsawCompleteCondition_Union.IActivateSpecifiedPiece => IActivateSpecifiedPiece.Pack(builder, _o.AsIActivateSpecifiedPiece()).Value, 
			_ => 0, 
		};
	}
}

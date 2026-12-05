using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TJigsawCompleteConditionUnion
{
	public TJigsawCompleteCondition Type { get; set; }

	public object Value { get; set; }

	public TJigsawCompleteConditionUnion()
	{
		Type = TJigsawCompleteCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActivateAllCorrectPieceT AsIActivateAllCorrectPiece()
	{
		return As<IActivateAllCorrectPieceT>();
	}

	public static TJigsawCompleteConditionUnion FromIActivateAllCorrectPiece(IActivateAllCorrectPieceT _iactivateallcorrectpiece)
	{
		return new TJigsawCompleteConditionUnion
		{
			Type = TJigsawCompleteCondition.IActivateAllCorrectPiece,
			Value = _iactivateallcorrectpiece
		};
	}

	public IActivateSpecifiedPieceT AsIActivateSpecifiedPiece()
	{
		return As<IActivateSpecifiedPieceT>();
	}

	public static TJigsawCompleteConditionUnion FromIActivateSpecifiedPiece(IActivateSpecifiedPieceT _iactivatespecifiedpiece)
	{
		return new TJigsawCompleteConditionUnion
		{
			Type = TJigsawCompleteCondition.IActivateSpecifiedPiece,
			Value = _iactivatespecifiedpiece
		};
	}

	public IActiveRenjuPieceT AsIActiveRenjuPiece()
	{
		return As<IActiveRenjuPieceT>();
	}

	public static TJigsawCompleteConditionUnion FromIActiveRenjuPiece(IActiveRenjuPieceT _iactiverenjupiece)
	{
		return new TJigsawCompleteConditionUnion
		{
			Type = TJigsawCompleteCondition.IActiveRenjuPiece,
			Value = _iactiverenjupiece
		};
	}

	public IPutInTheSpecifiedPieceT AsIPutInTheSpecifiedPiece()
	{
		return As<IPutInTheSpecifiedPieceT>();
	}

	public static TJigsawCompleteConditionUnion FromIPutInTheSpecifiedPiece(IPutInTheSpecifiedPieceT _iputinthespecifiedpiece)
	{
		return new TJigsawCompleteConditionUnion
		{
			Type = TJigsawCompleteCondition.IPutInTheSpecifiedPiece,
			Value = _iputinthespecifiedpiece
		};
	}

	public static int Pack(FlatBufferBuilder builder, TJigsawCompleteConditionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TJigsawCompleteCondition.IActivateAllCorrectPiece => IActivateAllCorrectPiece.Pack(builder, _o.AsIActivateAllCorrectPiece()).Value, 
			TJigsawCompleteCondition.IActivateSpecifiedPiece => IActivateSpecifiedPiece.Pack(builder, _o.AsIActivateSpecifiedPiece()).Value, 
			TJigsawCompleteCondition.IActiveRenjuPiece => IActiveRenjuPiece.Pack(builder, _o.AsIActiveRenjuPiece()).Value, 
			TJigsawCompleteCondition.IPutInTheSpecifiedPiece => IPutInTheSpecifiedPiece.Pack(builder, _o.AsIPutInTheSpecifiedPiece()).Value, 
			_ => 0, 
		};
	}
}

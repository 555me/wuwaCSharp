using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TCloseSplineMovePatternUnion
{
	public TCloseSplineMovePattern Type { get; set; }

	public object Value { get; set; }

	public TCloseSplineMovePatternUnion()
	{
		Type = TCloseSplineMovePattern.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICloseAirPassageMoveT AsICloseAirPassageMove()
	{
		return As<ICloseAirPassageMoveT>();
	}

	public static TCloseSplineMovePatternUnion FromICloseAirPassageMove(ICloseAirPassageMoveT _icloseairpassagemove)
	{
		return new TCloseSplineMovePatternUnion
		{
			Type = TCloseSplineMovePattern.ICloseAirPassageMove,
			Value = _icloseairpassagemove
		};
	}

	public ICloseMotorcycleTrackMoveT AsICloseMotorcycleTrackMove()
	{
		return As<ICloseMotorcycleTrackMoveT>();
	}

	public static TCloseSplineMovePatternUnion FromICloseMotorcycleTrackMove(ICloseMotorcycleTrackMoveT _iclosemotorcycletrackmove)
	{
		return new TCloseSplineMovePatternUnion
		{
			Type = TCloseSplineMovePattern.ICloseMotorcycleTrackMove,
			Value = _iclosemotorcycletrackmove
		};
	}

	public IClosePathLineMoveT AsIClosePathLineMove()
	{
		return As<IClosePathLineMoveT>();
	}

	public static TCloseSplineMovePatternUnion FromIClosePathLineMove(IClosePathLineMoveT _iclosepathlinemove)
	{
		return new TCloseSplineMovePatternUnion
		{
			Type = TCloseSplineMovePattern.IClosePathLineMove,
			Value = _iclosepathlinemove
		};
	}

	public ICloseRacingTrackMoveT AsICloseRacingTrackMove()
	{
		return As<ICloseRacingTrackMoveT>();
	}

	public static TCloseSplineMovePatternUnion FromICloseRacingTrackMove(ICloseRacingTrackMoveT _icloseracingtrackmove)
	{
		return new TCloseSplineMovePatternUnion
		{
			Type = TCloseSplineMovePattern.ICloseRacingTrackMove,
			Value = _icloseracingtrackmove
		};
	}

	public ICloseSlideTrackMoveT AsICloseSlideTrackMove()
	{
		return As<ICloseSlideTrackMoveT>();
	}

	public static TCloseSplineMovePatternUnion FromICloseSlideTrackMove(ICloseSlideTrackMoveT _icloseslidetrackmove)
	{
		return new TCloseSplineMovePatternUnion
		{
			Type = TCloseSplineMovePattern.ICloseSlideTrackMove,
			Value = _icloseslidetrackmove
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCloseSplineMovePatternUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCloseSplineMovePattern.ICloseAirPassageMove => ICloseAirPassageMove.Pack(builder, _o.AsICloseAirPassageMove()).Value, 
			TCloseSplineMovePattern.ICloseMotorcycleTrackMove => ICloseMotorcycleTrackMove.Pack(builder, _o.AsICloseMotorcycleTrackMove()).Value, 
			TCloseSplineMovePattern.IClosePathLineMove => IClosePathLineMove.Pack(builder, _o.AsIClosePathLineMove()).Value, 
			TCloseSplineMovePattern.ICloseRacingTrackMove => ICloseRacingTrackMove.Pack(builder, _o.AsICloseRacingTrackMove()).Value, 
			TCloseSplineMovePattern.ICloseSlideTrackMove => ICloseSlideTrackMove.Pack(builder, _o.AsICloseSlideTrackMove()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICloseSplineMovePattern_UnionUnion
{
	public ICloseSplineMovePattern_Union Type { get; set; }

	public object Value { get; set; }

	public ICloseSplineMovePattern_UnionUnion()
	{
		Type = ICloseSplineMovePattern_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICloseSplineMovePatternT AsICloseSplineMovePattern()
	{
		return As<ICloseSplineMovePatternT>();
	}

	public static ICloseSplineMovePattern_UnionUnion FromICloseSplineMovePattern(ICloseSplineMovePatternT _iclosesplinemovepattern)
	{
		return new ICloseSplineMovePattern_UnionUnion
		{
			Type = ICloseSplineMovePattern_Union.ICloseSplineMovePattern,
			Value = _iclosesplinemovepattern
		};
	}

	public ICloseAirPassageMoveT AsICloseAirPassageMove()
	{
		return As<ICloseAirPassageMoveT>();
	}

	public static ICloseSplineMovePattern_UnionUnion FromICloseAirPassageMove(ICloseAirPassageMoveT _icloseairpassagemove)
	{
		return new ICloseSplineMovePattern_UnionUnion
		{
			Type = ICloseSplineMovePattern_Union.ICloseAirPassageMove,
			Value = _icloseairpassagemove
		};
	}

	public ICloseMotorcycleTrackMoveT AsICloseMotorcycleTrackMove()
	{
		return As<ICloseMotorcycleTrackMoveT>();
	}

	public static ICloseSplineMovePattern_UnionUnion FromICloseMotorcycleTrackMove(ICloseMotorcycleTrackMoveT _iclosemotorcycletrackmove)
	{
		return new ICloseSplineMovePattern_UnionUnion
		{
			Type = ICloseSplineMovePattern_Union.ICloseMotorcycleTrackMove,
			Value = _iclosemotorcycletrackmove
		};
	}

	public IClosePathLineMoveT AsIClosePathLineMove()
	{
		return As<IClosePathLineMoveT>();
	}

	public static ICloseSplineMovePattern_UnionUnion FromIClosePathLineMove(IClosePathLineMoveT _iclosepathlinemove)
	{
		return new ICloseSplineMovePattern_UnionUnion
		{
			Type = ICloseSplineMovePattern_Union.IClosePathLineMove,
			Value = _iclosepathlinemove
		};
	}

	public ICloseRacingTrackMoveT AsICloseRacingTrackMove()
	{
		return As<ICloseRacingTrackMoveT>();
	}

	public static ICloseSplineMovePattern_UnionUnion FromICloseRacingTrackMove(ICloseRacingTrackMoveT _icloseracingtrackmove)
	{
		return new ICloseSplineMovePattern_UnionUnion
		{
			Type = ICloseSplineMovePattern_Union.ICloseRacingTrackMove,
			Value = _icloseracingtrackmove
		};
	}

	public ICloseSlideTrackMoveT AsICloseSlideTrackMove()
	{
		return As<ICloseSlideTrackMoveT>();
	}

	public static ICloseSplineMovePattern_UnionUnion FromICloseSlideTrackMove(ICloseSlideTrackMoveT _icloseslidetrackmove)
	{
		return new ICloseSplineMovePattern_UnionUnion
		{
			Type = ICloseSplineMovePattern_Union.ICloseSlideTrackMove,
			Value = _icloseslidetrackmove
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICloseSplineMovePattern_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICloseSplineMovePattern_Union.ICloseSplineMovePattern => ICloseSplineMovePattern.Pack(builder, _o.AsICloseSplineMovePattern()).Value, 
			ICloseSplineMovePattern_Union.ICloseAirPassageMove => ICloseAirPassageMove.Pack(builder, _o.AsICloseAirPassageMove()).Value, 
			ICloseSplineMovePattern_Union.ICloseMotorcycleTrackMove => ICloseMotorcycleTrackMove.Pack(builder, _o.AsICloseMotorcycleTrackMove()).Value, 
			ICloseSplineMovePattern_Union.IClosePathLineMove => IClosePathLineMove.Pack(builder, _o.AsIClosePathLineMove()).Value, 
			ICloseSplineMovePattern_Union.ICloseRacingTrackMove => ICloseRacingTrackMove.Pack(builder, _o.AsICloseRacingTrackMove()).Value, 
			ICloseSplineMovePattern_Union.ICloseSlideTrackMove => ICloseSlideTrackMove.Pack(builder, _o.AsICloseSlideTrackMove()).Value, 
			_ => 0, 
		};
	}
}

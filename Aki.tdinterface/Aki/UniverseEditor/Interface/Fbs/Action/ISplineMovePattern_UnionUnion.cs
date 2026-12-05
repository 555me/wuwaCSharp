using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISplineMovePattern_UnionUnion
{
	public ISplineMovePattern_Union Type { get; set; }

	public object Value { get; set; }

	public ISplineMovePattern_UnionUnion()
	{
		Type = ISplineMovePattern_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISplineMovePatternT AsISplineMovePattern()
	{
		return As<ISplineMovePatternT>();
	}

	public static ISplineMovePattern_UnionUnion FromISplineMovePattern(ISplineMovePatternT _isplinemovepattern)
	{
		return new ISplineMovePattern_UnionUnion
		{
			Type = ISplineMovePattern_Union.ISplineMovePattern,
			Value = _isplinemovepattern
		};
	}

	public IPathLineMoveT AsIPathLineMove()
	{
		return As<IPathLineMoveT>();
	}

	public static ISplineMovePattern_UnionUnion FromIPathLineMove(IPathLineMoveT _ipathlinemove)
	{
		return new ISplineMovePattern_UnionUnion
		{
			Type = ISplineMovePattern_Union.IPathLineMove,
			Value = _ipathlinemove
		};
	}

	public IRacingTrackMoveT AsIRacingTrackMove()
	{
		return As<IRacingTrackMoveT>();
	}

	public static ISplineMovePattern_UnionUnion FromIRacingTrackMove(IRacingTrackMoveT _iracingtrackmove)
	{
		return new ISplineMovePattern_UnionUnion
		{
			Type = ISplineMovePattern_Union.IRacingTrackMove,
			Value = _iracingtrackmove
		};
	}

	public ISlideTrackMoveT AsISlideTrackMove()
	{
		return As<ISlideTrackMoveT>();
	}

	public static ISplineMovePattern_UnionUnion FromISlideTrackMove(ISlideTrackMoveT _islidetrackmove)
	{
		return new ISplineMovePattern_UnionUnion
		{
			Type = ISplineMovePattern_Union.ISlideTrackMove,
			Value = _islidetrackmove
		};
	}

	public IAirPassageMoveT AsIAirPassageMove()
	{
		return As<IAirPassageMoveT>();
	}

	public static ISplineMovePattern_UnionUnion FromIAirPassageMove(IAirPassageMoveT _iairpassagemove)
	{
		return new ISplineMovePattern_UnionUnion
		{
			Type = ISplineMovePattern_Union.IAirPassageMove,
			Value = _iairpassagemove
		};
	}

	public IMechaAirPassageMoveT AsIMechaAirPassageMove()
	{
		return As<IMechaAirPassageMoveT>();
	}

	public static ISplineMovePattern_UnionUnion FromIMechaAirPassageMove(IMechaAirPassageMoveT _imechaairpassagemove)
	{
		return new ISplineMovePattern_UnionUnion
		{
			Type = ISplineMovePattern_Union.IMechaAirPassageMove,
			Value = _imechaairpassagemove
		};
	}

	public IPetalGrabMoveT AsIPetalGrabMove()
	{
		return As<IPetalGrabMoveT>();
	}

	public static ISplineMovePattern_UnionUnion FromIPetalGrabMove(IPetalGrabMoveT _ipetalgrabmove)
	{
		return new ISplineMovePattern_UnionUnion
		{
			Type = ISplineMovePattern_Union.IPetalGrabMove,
			Value = _ipetalgrabmove
		};
	}

	public IMotorcycleTrackT AsIMotorcycleTrack()
	{
		return As<IMotorcycleTrackT>();
	}

	public static ISplineMovePattern_UnionUnion FromIMotorcycleTrack(IMotorcycleTrackT _imotorcycletrack)
	{
		return new ISplineMovePattern_UnionUnion
		{
			Type = ISplineMovePattern_Union.IMotorcycleTrack,
			Value = _imotorcycletrack
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISplineMovePattern_UnionUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISplineMovePattern_Union.ISplineMovePattern => ISplineMovePattern.Pack(builder, _o.AsISplineMovePattern()).Value, 
			ISplineMovePattern_Union.IPathLineMove => IPathLineMove.Pack(builder, _o.AsIPathLineMove()).Value, 
			ISplineMovePattern_Union.IRacingTrackMove => IRacingTrackMove.Pack(builder, _o.AsIRacingTrackMove()).Value, 
			ISplineMovePattern_Union.ISlideTrackMove => ISlideTrackMove.Pack(builder, _o.AsISlideTrackMove()).Value, 
			ISplineMovePattern_Union.IAirPassageMove => IAirPassageMove.Pack(builder, _o.AsIAirPassageMove()).Value, 
			ISplineMovePattern_Union.IMechaAirPassageMove => IMechaAirPassageMove.Pack(builder, _o.AsIMechaAirPassageMove()).Value, 
			ISplineMovePattern_Union.IPetalGrabMove => IPetalGrabMove.Pack(builder, _o.AsIPetalGrabMove()).Value, 
			ISplineMovePattern_Union.IMotorcycleTrack => IMotorcycleTrack.Pack(builder, _o.AsIMotorcycleTrack()).Value, 
			_ => 0, 
		};
	}
}

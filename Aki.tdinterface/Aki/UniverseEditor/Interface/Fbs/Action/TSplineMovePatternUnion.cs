using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSplineMovePatternUnion
{
	public TSplineMovePattern Type { get; set; }

	public object Value { get; set; }

	public TSplineMovePatternUnion()
	{
		Type = TSplineMovePattern.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAirPassageMoveT AsIAirPassageMove()
	{
		return As<IAirPassageMoveT>();
	}

	public static TSplineMovePatternUnion FromIAirPassageMove(IAirPassageMoveT _iairpassagemove)
	{
		return new TSplineMovePatternUnion
		{
			Type = TSplineMovePattern.IAirPassageMove,
			Value = _iairpassagemove
		};
	}

	public IMechaAirPassageMoveT AsIMechaAirPassageMove()
	{
		return As<IMechaAirPassageMoveT>();
	}

	public static TSplineMovePatternUnion FromIMechaAirPassageMove(IMechaAirPassageMoveT _imechaairpassagemove)
	{
		return new TSplineMovePatternUnion
		{
			Type = TSplineMovePattern.IMechaAirPassageMove,
			Value = _imechaairpassagemove
		};
	}

	public IMotorcycleTrackT AsIMotorcycleTrack()
	{
		return As<IMotorcycleTrackT>();
	}

	public static TSplineMovePatternUnion FromIMotorcycleTrack(IMotorcycleTrackT _imotorcycletrack)
	{
		return new TSplineMovePatternUnion
		{
			Type = TSplineMovePattern.IMotorcycleTrack,
			Value = _imotorcycletrack
		};
	}

	public IPathLineMoveT AsIPathLineMove()
	{
		return As<IPathLineMoveT>();
	}

	public static TSplineMovePatternUnion FromIPathLineMove(IPathLineMoveT _ipathlinemove)
	{
		return new TSplineMovePatternUnion
		{
			Type = TSplineMovePattern.IPathLineMove,
			Value = _ipathlinemove
		};
	}

	public IPetalGrabMoveT AsIPetalGrabMove()
	{
		return As<IPetalGrabMoveT>();
	}

	public static TSplineMovePatternUnion FromIPetalGrabMove(IPetalGrabMoveT _ipetalgrabmove)
	{
		return new TSplineMovePatternUnion
		{
			Type = TSplineMovePattern.IPetalGrabMove,
			Value = _ipetalgrabmove
		};
	}

	public IRacingTrackMoveT AsIRacingTrackMove()
	{
		return As<IRacingTrackMoveT>();
	}

	public static TSplineMovePatternUnion FromIRacingTrackMove(IRacingTrackMoveT _iracingtrackmove)
	{
		return new TSplineMovePatternUnion
		{
			Type = TSplineMovePattern.IRacingTrackMove,
			Value = _iracingtrackmove
		};
	}

	public ISlideTrackMoveT AsISlideTrackMove()
	{
		return As<ISlideTrackMoveT>();
	}

	public static TSplineMovePatternUnion FromISlideTrackMove(ISlideTrackMoveT _islidetrackmove)
	{
		return new TSplineMovePatternUnion
		{
			Type = TSplineMovePattern.ISlideTrackMove,
			Value = _islidetrackmove
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSplineMovePatternUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSplineMovePattern.IAirPassageMove => IAirPassageMove.Pack(builder, _o.AsIAirPassageMove()).Value, 
			TSplineMovePattern.IMechaAirPassageMove => IMechaAirPassageMove.Pack(builder, _o.AsIMechaAirPassageMove()).Value, 
			TSplineMovePattern.IMotorcycleTrack => IMotorcycleTrack.Pack(builder, _o.AsIMotorcycleTrack()).Value, 
			TSplineMovePattern.IPathLineMove => IPathLineMove.Pack(builder, _o.AsIPathLineMove()).Value, 
			TSplineMovePattern.IPetalGrabMove => IPetalGrabMove.Pack(builder, _o.AsIPetalGrabMove()).Value, 
			TSplineMovePattern.IRacingTrackMove => IRacingTrackMove.Pack(builder, _o.AsIRacingTrackMove()).Value, 
			TSplineMovePattern.ISlideTrackMove => ISlideTrackMove.Pack(builder, _o.AsISlideTrackMove()).Value, 
			_ => 0, 
		};
	}
}

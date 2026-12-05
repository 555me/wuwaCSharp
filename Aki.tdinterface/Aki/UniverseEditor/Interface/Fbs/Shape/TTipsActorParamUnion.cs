using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class TTipsActorParamUnion
{
	public TTipsActorParam Type { get; set; }

	public object Value { get; set; }

	public TTipsActorParamUnion()
	{
		Type = TTipsActorParam.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBottomAlignSemiBoxTipsActorT AsIBottomAlignSemiBoxTipsActor()
	{
		return As<IBottomAlignSemiBoxTipsActorT>();
	}

	public static TTipsActorParamUnion FromIBottomAlignSemiBoxTipsActor(IBottomAlignSemiBoxTipsActorT _ibottomalignsemiboxtipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.IBottomAlignSemiBoxTipsActor,
			Value = _ibottomalignsemiboxtipsactor
		};
	}

	public IBoxTipsActorT AsIBoxTipsActor()
	{
		return As<IBoxTipsActorT>();
	}

	public static TTipsActorParamUnion FromIBoxTipsActor(IBoxTipsActorT _iboxtipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.IBoxTipsActor,
			Value = _iboxtipsactor
		};
	}

	public IConeTipsActorT AsIConeTipsActor()
	{
		return As<IConeTipsActorT>();
	}

	public static TTipsActorParamUnion FromIConeTipsActor(IConeTipsActorT _iconetipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.IConeTipsActor,
			Value = _iconetipsactor
		};
	}

	public ICylinderSectorTipsActorT AsICylinderSectorTipsActor()
	{
		return As<ICylinderSectorTipsActorT>();
	}

	public static TTipsActorParamUnion FromICylinderSectorTipsActor(ICylinderSectorTipsActorT _icylindersectortipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.ICylinderSectorTipsActor,
			Value = _icylindersectortipsactor
		};
	}

	public ICylinderTipsActorT AsICylinderTipsActor()
	{
		return As<ICylinderTipsActorT>();
	}

	public static TTipsActorParamUnion FromICylinderTipsActor(ICylinderTipsActorT _icylindertipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.ICylinderTipsActor,
			Value = _icylindertipsactor
		};
	}

	public IGraphLineTipsActorT AsIGraphLineTipsActor()
	{
		return As<IGraphLineTipsActorT>();
	}

	public static TTipsActorParamUnion FromIGraphLineTipsActor(IGraphLineTipsActorT _igraphlinetipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.IGraphLineTipsActor,
			Value = _igraphlinetipsactor
		};
	}

	public IGraphPointTipsActorT AsIGraphPointTipsActor()
	{
		return As<IGraphPointTipsActorT>();
	}

	public static TTipsActorParamUnion FromIGraphPointTipsActor(IGraphPointTipsActorT _igraphpointtipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.IGraphPointTipsActor,
			Value = _igraphpointtipsactor
		};
	}

	public IHollowCylinderTipsActorT AsIHollowCylinderTipsActor()
	{
		return As<IHollowCylinderTipsActorT>();
	}

	public static TTipsActorParamUnion FromIHollowCylinderTipsActor(IHollowCylinderTipsActorT _ihollowcylindertipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.IHollowCylinderTipsActor,
			Value = _ihollowcylindertipsactor
		};
	}

	public IHollowSphereTipsActorT AsIHollowSphereTipsActor()
	{
		return As<IHollowSphereTipsActorT>();
	}

	public static TTipsActorParamUnion FromIHollowSphereTipsActor(IHollowSphereTipsActorT _ihollowspheretipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.IHollowSphereTipsActor,
			Value = _ihollowspheretipsactor
		};
	}

	public ILaserTipsActorT AsILaserTipsActor()
	{
		return As<ILaserTipsActorT>();
	}

	public static TTipsActorParamUnion FromILaserTipsActor(ILaserTipsActorT _ilasertipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.ILaserTipsActor,
			Value = _ilasertipsactor
		};
	}

	public INoiseBubbleTipsActorT AsINoiseBubbleTipsActor()
	{
		return As<INoiseBubbleTipsActorT>();
	}

	public static TTipsActorParamUnion FromINoiseBubbleTipsActor(INoiseBubbleTipsActorT _inoisebubbletipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.INoiseBubbleTipsActor,
			Value = _inoisebubbletipsactor
		};
	}

	public ISectorTipsActorT AsISectorTipsActor()
	{
		return As<ISectorTipsActorT>();
	}

	public static TTipsActorParamUnion FromISectorTipsActor(ISectorTipsActorT _isectortipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.ISectorTipsActor,
			Value = _isectortipsactor
		};
	}

	public ISphereTipsActorT AsISphereTipsActor()
	{
		return As<ISphereTipsActorT>();
	}

	public static TTipsActorParamUnion FromISphereTipsActor(ISphereTipsActorT _ispheretipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.ISphereTipsActor,
			Value = _ispheretipsactor
		};
	}

	public ISplineEffectTipsActorT AsISplineEffectTipsActor()
	{
		return As<ISplineEffectTipsActorT>();
	}

	public static TTipsActorParamUnion FromISplineEffectTipsActor(ISplineEffectTipsActorT _isplineeffecttipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.ISplineEffectTipsActor,
			Value = _isplineeffecttipsactor
		};
	}

	public ISplineTipsActorT AsISplineTipsActor()
	{
		return As<ISplineTipsActorT>();
	}

	public static TTipsActorParamUnion FromISplineTipsActor(ISplineTipsActorT _isplinetipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.ISplineTipsActor,
			Value = _isplinetipsactor
		};
	}

	public ISpotlightTipsActorT AsISpotlightTipsActor()
	{
		return As<ISpotlightTipsActorT>();
	}

	public static TTipsActorParamUnion FromISpotlightTipsActor(ISpotlightTipsActorT _ispotlighttipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.ISpotlightTipsActor,
			Value = _ispotlighttipsactor
		};
	}

	public ITargetPointTipsActorT AsITargetPointTipsActor()
	{
		return As<ITargetPointTipsActorT>();
	}

	public static TTipsActorParamUnion FromITargetPointTipsActor(ITargetPointTipsActorT _itargetpointtipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.ITargetPointTipsActor,
			Value = _itargetpointtipsactor
		};
	}

	public ITrackTipsActorT AsITrackTipsActor()
	{
		return As<ITrackTipsActorT>();
	}

	public static TTipsActorParamUnion FromITrackTipsActor(ITrackTipsActorT _itracktipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.ITrackTipsActor,
			Value = _itracktipsactor
		};
	}

	public ITurntableConnectorTipsActorT AsITurntableConnectorTipsActor()
	{
		return As<ITurntableConnectorTipsActorT>();
	}

	public static TTipsActorParamUnion FromITurntableConnectorTipsActor(ITurntableConnectorTipsActorT _iturntableconnectortipsactor)
	{
		return new TTipsActorParamUnion
		{
			Type = TTipsActorParam.ITurntableConnectorTipsActor,
			Value = _iturntableconnectortipsactor
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTipsActorParamUnion _o)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTipsActorParam.IBottomAlignSemiBoxTipsActor => IBottomAlignSemiBoxTipsActor.Pack(builder, _o.AsIBottomAlignSemiBoxTipsActor()).Value, 
			TTipsActorParam.IBoxTipsActor => IBoxTipsActor.Pack(builder, _o.AsIBoxTipsActor()).Value, 
			TTipsActorParam.IConeTipsActor => IConeTipsActor.Pack(builder, _o.AsIConeTipsActor()).Value, 
			TTipsActorParam.ICylinderSectorTipsActor => ICylinderSectorTipsActor.Pack(builder, _o.AsICylinderSectorTipsActor()).Value, 
			TTipsActorParam.ICylinderTipsActor => ICylinderTipsActor.Pack(builder, _o.AsICylinderTipsActor()).Value, 
			TTipsActorParam.IGraphLineTipsActor => IGraphLineTipsActor.Pack(builder, _o.AsIGraphLineTipsActor()).Value, 
			TTipsActorParam.IGraphPointTipsActor => IGraphPointTipsActor.Pack(builder, _o.AsIGraphPointTipsActor()).Value, 
			TTipsActorParam.IHollowCylinderTipsActor => IHollowCylinderTipsActor.Pack(builder, _o.AsIHollowCylinderTipsActor()).Value, 
			TTipsActorParam.IHollowSphereTipsActor => IHollowSphereTipsActor.Pack(builder, _o.AsIHollowSphereTipsActor()).Value, 
			TTipsActorParam.ILaserTipsActor => ILaserTipsActor.Pack(builder, _o.AsILaserTipsActor()).Value, 
			TTipsActorParam.INoiseBubbleTipsActor => INoiseBubbleTipsActor.Pack(builder, _o.AsINoiseBubbleTipsActor()).Value, 
			TTipsActorParam.ISectorTipsActor => ISectorTipsActor.Pack(builder, _o.AsISectorTipsActor()).Value, 
			TTipsActorParam.ISphereTipsActor => ISphereTipsActor.Pack(builder, _o.AsISphereTipsActor()).Value, 
			TTipsActorParam.ISplineEffectTipsActor => ISplineEffectTipsActor.Pack(builder, _o.AsISplineEffectTipsActor()).Value, 
			TTipsActorParam.ISplineTipsActor => ISplineTipsActor.Pack(builder, _o.AsISplineTipsActor()).Value, 
			TTipsActorParam.ISpotlightTipsActor => ISpotlightTipsActor.Pack(builder, _o.AsISpotlightTipsActor()).Value, 
			TTipsActorParam.ITargetPointTipsActor => ITargetPointTipsActor.Pack(builder, _o.AsITargetPointTipsActor()).Value, 
			TTipsActorParam.ITrackTipsActor => ITrackTipsActor.Pack(builder, _o.AsITrackTipsActor()).Value, 
			TTipsActorParam.ITurntableConnectorTipsActor => ITurntableConnectorTipsActor.Pack(builder, _o.AsITurntableConnectorTipsActor()).Value, 
			_ => 0, 
		};
	}
}

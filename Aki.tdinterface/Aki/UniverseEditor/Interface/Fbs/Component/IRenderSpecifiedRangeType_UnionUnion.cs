using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRenderSpecifiedRangeType_UnionUnion
{
	public IRenderSpecifiedRangeType_Union Type { get; set; }

	public object Value { get; set; }

	public IRenderSpecifiedRangeType_UnionUnion()
	{
		Type = IRenderSpecifiedRangeType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRenderSpecifiedRangeTypeT AsIRenderSpecifiedRangeType()
	{
		return As<IRenderSpecifiedRangeTypeT>();
	}

	public static IRenderSpecifiedRangeType_UnionUnion FromIRenderSpecifiedRangeType(IRenderSpecifiedRangeTypeT _irenderspecifiedrangetype)
	{
		return new IRenderSpecifiedRangeType_UnionUnion
		{
			Type = IRenderSpecifiedRangeType_Union.IRenderSpecifiedRangeType,
			Value = _irenderspecifiedrangetype
		};
	}

	public IRenderFlowerBridgeT AsIRenderFlowerBridge()
	{
		return As<IRenderFlowerBridgeT>();
	}

	public static IRenderSpecifiedRangeType_UnionUnion FromIRenderFlowerBridge(IRenderFlowerBridgeT _irenderflowerbridge)
	{
		return new IRenderSpecifiedRangeType_UnionUnion
		{
			Type = IRenderSpecifiedRangeType_Union.IRenderFlowerBridge,
			Value = _irenderflowerbridge
		};
	}

	public IRenderBookPageT AsIRenderBookPage()
	{
		return As<IRenderBookPageT>();
	}

	public static IRenderSpecifiedRangeType_UnionUnion FromIRenderBookPage(IRenderBookPageT _irenderbookpage)
	{
		return new IRenderSpecifiedRangeType_UnionUnion
		{
			Type = IRenderSpecifiedRangeType_Union.IRenderBookPage,
			Value = _irenderbookpage
		};
	}

	public IRenderFogBarrierT AsIRenderFogBarrier()
	{
		return As<IRenderFogBarrierT>();
	}

	public static IRenderSpecifiedRangeType_UnionUnion FromIRenderFogBarrier(IRenderFogBarrierT _irenderfogbarrier)
	{
		return new IRenderSpecifiedRangeType_UnionUnion
		{
			Type = IRenderSpecifiedRangeType_Union.IRenderFogBarrier,
			Value = _irenderfogbarrier
		};
	}

	public IRenderQuantumFollowShooterT AsIRenderQuantumFollowShooter()
	{
		return As<IRenderQuantumFollowShooterT>();
	}

	public static IRenderSpecifiedRangeType_UnionUnion FromIRenderQuantumFollowShooter(IRenderQuantumFollowShooterT _irenderquantumfollowshooter)
	{
		return new IRenderSpecifiedRangeType_UnionUnion
		{
			Type = IRenderSpecifiedRangeType_Union.IRenderQuantumFollowShooter,
			Value = _irenderquantumfollowshooter
		};
	}

	public IRenderBeforeYourEyesSceneRevealT AsIRenderBeforeYourEyesSceneReveal()
	{
		return As<IRenderBeforeYourEyesSceneRevealT>();
	}

	public static IRenderSpecifiedRangeType_UnionUnion FromIRenderBeforeYourEyesSceneReveal(IRenderBeforeYourEyesSceneRevealT _irenderbeforeyoureyesscenereveal)
	{
		return new IRenderSpecifiedRangeType_UnionUnion
		{
			Type = IRenderSpecifiedRangeType_Union.IRenderBeforeYourEyesSceneReveal,
			Value = _irenderbeforeyoureyesscenereveal
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRenderSpecifiedRangeType_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRenderSpecifiedRangeType_Union.IRenderSpecifiedRangeType => IRenderSpecifiedRangeType.Pack(builder, _o.AsIRenderSpecifiedRangeType()).Value, 
			IRenderSpecifiedRangeType_Union.IRenderFlowerBridge => IRenderFlowerBridge.Pack(builder, _o.AsIRenderFlowerBridge()).Value, 
			IRenderSpecifiedRangeType_Union.IRenderBookPage => IRenderBookPage.Pack(builder, _o.AsIRenderBookPage()).Value, 
			IRenderSpecifiedRangeType_Union.IRenderFogBarrier => IRenderFogBarrier.Pack(builder, _o.AsIRenderFogBarrier()).Value, 
			IRenderSpecifiedRangeType_Union.IRenderQuantumFollowShooter => IRenderQuantumFollowShooter.Pack(builder, _o.AsIRenderQuantumFollowShooter()).Value, 
			IRenderSpecifiedRangeType_Union.IRenderBeforeYourEyesSceneReveal => IRenderBeforeYourEyesSceneReveal.Pack(builder, _o.AsIRenderBeforeYourEyesSceneReveal()).Value, 
			_ => 0, 
		};
	}
}

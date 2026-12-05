using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TRenderSpecifiedRangeConfigUnion
{
	public TRenderSpecifiedRangeConfig Type { get; set; }

	public object Value { get; set; }

	public TRenderSpecifiedRangeConfigUnion()
	{
		Type = TRenderSpecifiedRangeConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRenderBeforeYourEyesSceneRevealT AsIRenderBeforeYourEyesSceneReveal()
	{
		return As<IRenderBeforeYourEyesSceneRevealT>();
	}

	public static TRenderSpecifiedRangeConfigUnion FromIRenderBeforeYourEyesSceneReveal(IRenderBeforeYourEyesSceneRevealT _irenderbeforeyoureyesscenereveal)
	{
		return new TRenderSpecifiedRangeConfigUnion
		{
			Type = TRenderSpecifiedRangeConfig.IRenderBeforeYourEyesSceneReveal,
			Value = _irenderbeforeyoureyesscenereveal
		};
	}

	public IRenderBookPageT AsIRenderBookPage()
	{
		return As<IRenderBookPageT>();
	}

	public static TRenderSpecifiedRangeConfigUnion FromIRenderBookPage(IRenderBookPageT _irenderbookpage)
	{
		return new TRenderSpecifiedRangeConfigUnion
		{
			Type = TRenderSpecifiedRangeConfig.IRenderBookPage,
			Value = _irenderbookpage
		};
	}

	public IRenderFlowerBridgeT AsIRenderFlowerBridge()
	{
		return As<IRenderFlowerBridgeT>();
	}

	public static TRenderSpecifiedRangeConfigUnion FromIRenderFlowerBridge(IRenderFlowerBridgeT _irenderflowerbridge)
	{
		return new TRenderSpecifiedRangeConfigUnion
		{
			Type = TRenderSpecifiedRangeConfig.IRenderFlowerBridge,
			Value = _irenderflowerbridge
		};
	}

	public IRenderFogBarrierT AsIRenderFogBarrier()
	{
		return As<IRenderFogBarrierT>();
	}

	public static TRenderSpecifiedRangeConfigUnion FromIRenderFogBarrier(IRenderFogBarrierT _irenderfogbarrier)
	{
		return new TRenderSpecifiedRangeConfigUnion
		{
			Type = TRenderSpecifiedRangeConfig.IRenderFogBarrier,
			Value = _irenderfogbarrier
		};
	}

	public IRenderQuantumFollowShooterT AsIRenderQuantumFollowShooter()
	{
		return As<IRenderQuantumFollowShooterT>();
	}

	public static TRenderSpecifiedRangeConfigUnion FromIRenderQuantumFollowShooter(IRenderQuantumFollowShooterT _irenderquantumfollowshooter)
	{
		return new TRenderSpecifiedRangeConfigUnion
		{
			Type = TRenderSpecifiedRangeConfig.IRenderQuantumFollowShooter,
			Value = _irenderquantumfollowshooter
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRenderSpecifiedRangeConfigUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRenderSpecifiedRangeConfig.IRenderBeforeYourEyesSceneReveal => IRenderBeforeYourEyesSceneReveal.Pack(builder, _o.AsIRenderBeforeYourEyesSceneReveal()).Value, 
			TRenderSpecifiedRangeConfig.IRenderBookPage => IRenderBookPage.Pack(builder, _o.AsIRenderBookPage()).Value, 
			TRenderSpecifiedRangeConfig.IRenderFlowerBridge => IRenderFlowerBridge.Pack(builder, _o.AsIRenderFlowerBridge()).Value, 
			TRenderSpecifiedRangeConfig.IRenderFogBarrier => IRenderFogBarrier.Pack(builder, _o.AsIRenderFogBarrier()).Value, 
			TRenderSpecifiedRangeConfig.IRenderQuantumFollowShooter => IRenderQuantumFollowShooter.Pack(builder, _o.AsIRenderQuantumFollowShooter()).Value, 
			_ => 0, 
		};
	}
}

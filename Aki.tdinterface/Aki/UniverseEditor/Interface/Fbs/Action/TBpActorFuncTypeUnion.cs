using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TBpActorFuncTypeUnion
{
	public TBpActorFuncType Type { get; set; }

	public object Value { get; set; }

	public TBpActorFuncTypeUnion()
	{
		Type = TBpActorFuncType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBrokenBridgeEffectInMobileBpActorFuncT AsIBrokenBridgeEffectInMobileBpActorFunc()
	{
		return As<IBrokenBridgeEffectInMobileBpActorFuncT>();
	}

	public static TBpActorFuncTypeUnion FromIBrokenBridgeEffectInMobileBpActorFunc(IBrokenBridgeEffectInMobileBpActorFuncT _ibrokenbridgeeffectinmobilebpactorfunc)
	{
		return new TBpActorFuncTypeUnion
		{
			Type = TBpActorFuncType.IBrokenBridgeEffectInMobileBpActorFunc,
			Value = _ibrokenbridgeeffectinmobilebpactorfunc
		};
	}

	public ICarPaintChangeBpActorFuncT AsICarPaintChangeBpActorFunc()
	{
		return As<ICarPaintChangeBpActorFuncT>();
	}

	public static TBpActorFuncTypeUnion FromICarPaintChangeBpActorFunc(ICarPaintChangeBpActorFuncT _icarpaintchangebpactorfunc)
	{
		return new TBpActorFuncTypeUnion
		{
			Type = TBpActorFuncType.ICarPaintChangeBpActorFunc,
			Value = _icarpaintchangebpactorfunc
		};
	}

	public static int Pack(FlatBufferBuilder builder, TBpActorFuncTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TBpActorFuncType.IBrokenBridgeEffectInMobileBpActorFunc => IBrokenBridgeEffectInMobileBpActorFunc.Pack(builder, _o.AsIBrokenBridgeEffectInMobileBpActorFunc()).Value, 
			TBpActorFuncType.ICarPaintChangeBpActorFunc => ICarPaintChangeBpActorFunc.Pack(builder, _o.AsICarPaintChangeBpActorFunc()).Value, 
			_ => 0, 
		};
	}
}

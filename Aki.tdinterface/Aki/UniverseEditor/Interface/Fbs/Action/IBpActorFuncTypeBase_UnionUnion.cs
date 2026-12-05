using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBpActorFuncTypeBase_UnionUnion
{
	public IBpActorFuncTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IBpActorFuncTypeBase_UnionUnion()
	{
		Type = IBpActorFuncTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBpActorFuncTypeBaseT AsIBpActorFuncTypeBase()
	{
		return As<IBpActorFuncTypeBaseT>();
	}

	public static IBpActorFuncTypeBase_UnionUnion FromIBpActorFuncTypeBase(IBpActorFuncTypeBaseT _ibpactorfunctypebase)
	{
		return new IBpActorFuncTypeBase_UnionUnion
		{
			Type = IBpActorFuncTypeBase_Union.IBpActorFuncTypeBase,
			Value = _ibpactorfunctypebase
		};
	}

	public ICarPaintChangeBpActorFuncT AsICarPaintChangeBpActorFunc()
	{
		return As<ICarPaintChangeBpActorFuncT>();
	}

	public static IBpActorFuncTypeBase_UnionUnion FromICarPaintChangeBpActorFunc(ICarPaintChangeBpActorFuncT _icarpaintchangebpactorfunc)
	{
		return new IBpActorFuncTypeBase_UnionUnion
		{
			Type = IBpActorFuncTypeBase_Union.ICarPaintChangeBpActorFunc,
			Value = _icarpaintchangebpactorfunc
		};
	}

	public IBrokenBridgeEffectInMobileBpActorFuncT AsIBrokenBridgeEffectInMobileBpActorFunc()
	{
		return As<IBrokenBridgeEffectInMobileBpActorFuncT>();
	}

	public static IBpActorFuncTypeBase_UnionUnion FromIBrokenBridgeEffectInMobileBpActorFunc(IBrokenBridgeEffectInMobileBpActorFuncT _ibrokenbridgeeffectinmobilebpactorfunc)
	{
		return new IBpActorFuncTypeBase_UnionUnion
		{
			Type = IBpActorFuncTypeBase_Union.IBrokenBridgeEffectInMobileBpActorFunc,
			Value = _ibrokenbridgeeffectinmobilebpactorfunc
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBpActorFuncTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBpActorFuncTypeBase_Union.IBpActorFuncTypeBase => IBpActorFuncTypeBase.Pack(builder, _o.AsIBpActorFuncTypeBase()).Value, 
			IBpActorFuncTypeBase_Union.ICarPaintChangeBpActorFunc => ICarPaintChangeBpActorFunc.Pack(builder, _o.AsICarPaintChangeBpActorFunc()).Value, 
			IBpActorFuncTypeBase_Union.IBrokenBridgeEffectInMobileBpActorFunc => IBrokenBridgeEffectInMobileBpActorFunc.Pack(builder, _o.AsIBrokenBridgeEffectInMobileBpActorFunc()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TModifyActorMaterialParamBySplineProgressTargetUnion
{
	public TModifyActorMaterialParamBySplineProgressTarget Type { get; set; }

	public object Value { get; set; }

	public TModifyActorMaterialParamBySplineProgressTargetUnion()
	{
		Type = TModifyActorMaterialParamBySplineProgressTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IModifyActorMaterialParamByEntitySplineProgressT AsIModifyActorMaterialParamByEntitySplineProgress()
	{
		return As<IModifyActorMaterialParamByEntitySplineProgressT>();
	}

	public static TModifyActorMaterialParamBySplineProgressTargetUnion FromIModifyActorMaterialParamByEntitySplineProgress(IModifyActorMaterialParamByEntitySplineProgressT _imodifyactormaterialparambyentitysplineprogress)
	{
		return new TModifyActorMaterialParamBySplineProgressTargetUnion
		{
			Type = TModifyActorMaterialParamBySplineProgressTarget.IModifyActorMaterialParamByEntitySplineProgress,
			Value = _imodifyactormaterialparambyentitysplineprogress
		};
	}

	public IModifyActorMaterialParamByPlayerSplineProgressT AsIModifyActorMaterialParamByPlayerSplineProgress()
	{
		return As<IModifyActorMaterialParamByPlayerSplineProgressT>();
	}

	public static TModifyActorMaterialParamBySplineProgressTargetUnion FromIModifyActorMaterialParamByPlayerSplineProgress(IModifyActorMaterialParamByPlayerSplineProgressT _imodifyactormaterialparambyplayersplineprogress)
	{
		return new TModifyActorMaterialParamBySplineProgressTargetUnion
		{
			Type = TModifyActorMaterialParamBySplineProgressTarget.IModifyActorMaterialParamByPlayerSplineProgress,
			Value = _imodifyactormaterialparambyplayersplineprogress
		};
	}

	public static int Pack(FlatBufferBuilder builder, TModifyActorMaterialParamBySplineProgressTargetUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TModifyActorMaterialParamBySplineProgressTarget.IModifyActorMaterialParamByEntitySplineProgress => IModifyActorMaterialParamByEntitySplineProgress.Pack(builder, _o.AsIModifyActorMaterialParamByEntitySplineProgress()).Value, 
			TModifyActorMaterialParamBySplineProgressTarget.IModifyActorMaterialParamByPlayerSplineProgress => IModifyActorMaterialParamByPlayerSplineProgress.Pack(builder, _o.AsIModifyActorMaterialParamByPlayerSplineProgress()).Value, 
			_ => 0, 
		};
	}
}

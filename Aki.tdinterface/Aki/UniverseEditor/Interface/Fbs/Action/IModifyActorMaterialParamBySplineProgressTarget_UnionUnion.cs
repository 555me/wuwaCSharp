using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyActorMaterialParamBySplineProgressTarget_UnionUnion
{
	public IModifyActorMaterialParamBySplineProgressTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IModifyActorMaterialParamBySplineProgressTarget_UnionUnion()
	{
		Type = IModifyActorMaterialParamBySplineProgressTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IModifyActorMaterialParamBySplineProgressTargetT AsIModifyActorMaterialParamBySplineProgressTarget()
	{
		return As<IModifyActorMaterialParamBySplineProgressTargetT>();
	}

	public static IModifyActorMaterialParamBySplineProgressTarget_UnionUnion FromIModifyActorMaterialParamBySplineProgressTarget(IModifyActorMaterialParamBySplineProgressTargetT _imodifyactormaterialparambysplineprogresstarget)
	{
		return new IModifyActorMaterialParamBySplineProgressTarget_UnionUnion
		{
			Type = IModifyActorMaterialParamBySplineProgressTarget_Union.IModifyActorMaterialParamBySplineProgressTarget,
			Value = _imodifyactormaterialparambysplineprogresstarget
		};
	}

	public IModifyActorMaterialParamByPlayerSplineProgressT AsIModifyActorMaterialParamByPlayerSplineProgress()
	{
		return As<IModifyActorMaterialParamByPlayerSplineProgressT>();
	}

	public static IModifyActorMaterialParamBySplineProgressTarget_UnionUnion FromIModifyActorMaterialParamByPlayerSplineProgress(IModifyActorMaterialParamByPlayerSplineProgressT _imodifyactormaterialparambyplayersplineprogress)
	{
		return new IModifyActorMaterialParamBySplineProgressTarget_UnionUnion
		{
			Type = IModifyActorMaterialParamBySplineProgressTarget_Union.IModifyActorMaterialParamByPlayerSplineProgress,
			Value = _imodifyactormaterialparambyplayersplineprogress
		};
	}

	public IModifyActorMaterialParamByEntitySplineProgressT AsIModifyActorMaterialParamByEntitySplineProgress()
	{
		return As<IModifyActorMaterialParamByEntitySplineProgressT>();
	}

	public static IModifyActorMaterialParamBySplineProgressTarget_UnionUnion FromIModifyActorMaterialParamByEntitySplineProgress(IModifyActorMaterialParamByEntitySplineProgressT _imodifyactormaterialparambyentitysplineprogress)
	{
		return new IModifyActorMaterialParamBySplineProgressTarget_UnionUnion
		{
			Type = IModifyActorMaterialParamBySplineProgressTarget_Union.IModifyActorMaterialParamByEntitySplineProgress,
			Value = _imodifyactormaterialparambyentitysplineprogress
		};
	}

	public static int Pack(FlatBufferBuilder builder, IModifyActorMaterialParamBySplineProgressTarget_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IModifyActorMaterialParamBySplineProgressTarget_Union.IModifyActorMaterialParamBySplineProgressTarget => IModifyActorMaterialParamBySplineProgressTarget.Pack(builder, _o.AsIModifyActorMaterialParamBySplineProgressTarget()).Value, 
			IModifyActorMaterialParamBySplineProgressTarget_Union.IModifyActorMaterialParamByPlayerSplineProgress => IModifyActorMaterialParamByPlayerSplineProgress.Pack(builder, _o.AsIModifyActorMaterialParamByPlayerSplineProgress()).Value, 
			IModifyActorMaterialParamBySplineProgressTarget_Union.IModifyActorMaterialParamByEntitySplineProgress => IModifyActorMaterialParamByEntitySplineProgress.Pack(builder, _o.AsIModifyActorMaterialParamByEntitySplineProgress()).Value, 
			_ => 0, 
		};
	}
}

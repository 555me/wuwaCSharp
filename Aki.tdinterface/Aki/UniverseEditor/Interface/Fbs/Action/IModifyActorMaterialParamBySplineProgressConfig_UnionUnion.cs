using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyActorMaterialParamBySplineProgressConfig_UnionUnion
{
	public IModifyActorMaterialParamBySplineProgressConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IModifyActorMaterialParamBySplineProgressConfig_UnionUnion()
	{
		Type = IModifyActorMaterialParamBySplineProgressConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IModifyActorMaterialParamBySplineProgressConfigT AsIModifyActorMaterialParamBySplineProgressConfig()
	{
		return As<IModifyActorMaterialParamBySplineProgressConfigT>();
	}

	public static IModifyActorMaterialParamBySplineProgressConfig_UnionUnion FromIModifyActorMaterialParamBySplineProgressConfig(IModifyActorMaterialParamBySplineProgressConfigT _imodifyactormaterialparambysplineprogressconfig)
	{
		return new IModifyActorMaterialParamBySplineProgressConfig_UnionUnion
		{
			Type = IModifyActorMaterialParamBySplineProgressConfig_Union.IModifyActorMaterialParamBySplineProgressConfig,
			Value = _imodifyactormaterialparambysplineprogressconfig
		};
	}

	public IModifyActorMaterialParamBySplineProgressEnterSplineT AsIModifyActorMaterialParamBySplineProgressEnterSpline()
	{
		return As<IModifyActorMaterialParamBySplineProgressEnterSplineT>();
	}

	public static IModifyActorMaterialParamBySplineProgressConfig_UnionUnion FromIModifyActorMaterialParamBySplineProgressEnterSpline(IModifyActorMaterialParamBySplineProgressEnterSplineT _imodifyactormaterialparambysplineprogressenterspline)
	{
		return new IModifyActorMaterialParamBySplineProgressConfig_UnionUnion
		{
			Type = IModifyActorMaterialParamBySplineProgressConfig_Union.IModifyActorMaterialParamBySplineProgressEnterSpline,
			Value = _imodifyactormaterialparambysplineprogressenterspline
		};
	}

	public IModifyActorMaterialParamBySplineProgressExitSplineT AsIModifyActorMaterialParamBySplineProgressExitSpline()
	{
		return As<IModifyActorMaterialParamBySplineProgressExitSplineT>();
	}

	public static IModifyActorMaterialParamBySplineProgressConfig_UnionUnion FromIModifyActorMaterialParamBySplineProgressExitSpline(IModifyActorMaterialParamBySplineProgressExitSplineT _imodifyactormaterialparambysplineprogressexitspline)
	{
		return new IModifyActorMaterialParamBySplineProgressConfig_UnionUnion
		{
			Type = IModifyActorMaterialParamBySplineProgressConfig_Union.IModifyActorMaterialParamBySplineProgressExitSpline,
			Value = _imodifyactormaterialparambysplineprogressexitspline
		};
	}

	public static int Pack(FlatBufferBuilder builder, IModifyActorMaterialParamBySplineProgressConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IModifyActorMaterialParamBySplineProgressConfig_Union.IModifyActorMaterialParamBySplineProgressConfig => IModifyActorMaterialParamBySplineProgressConfig.Pack(builder, _o.AsIModifyActorMaterialParamBySplineProgressConfig()).Value, 
			IModifyActorMaterialParamBySplineProgressConfig_Union.IModifyActorMaterialParamBySplineProgressEnterSpline => IModifyActorMaterialParamBySplineProgressEnterSpline.Pack(builder, _o.AsIModifyActorMaterialParamBySplineProgressEnterSpline()).Value, 
			IModifyActorMaterialParamBySplineProgressConfig_Union.IModifyActorMaterialParamBySplineProgressExitSpline => IModifyActorMaterialParamBySplineProgressExitSpline.Pack(builder, _o.AsIModifyActorMaterialParamBySplineProgressExitSpline()).Value, 
			_ => 0, 
		};
	}
}

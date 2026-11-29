using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TModifyActorMaterialParamBySplineProgressUnion
{
	public TModifyActorMaterialParamBySplineProgress Type { get; set; }

	public object Value { get; set; }

	public TModifyActorMaterialParamBySplineProgressUnion()
	{
		Type = TModifyActorMaterialParamBySplineProgress.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IModifyActorMaterialParamBySplineProgressEnterSplineT AsIModifyActorMaterialParamBySplineProgressEnterSpline()
	{
		return As<IModifyActorMaterialParamBySplineProgressEnterSplineT>();
	}

	public static TModifyActorMaterialParamBySplineProgressUnion FromIModifyActorMaterialParamBySplineProgressEnterSpline(IModifyActorMaterialParamBySplineProgressEnterSplineT _imodifyactormaterialparambysplineprogressenterspline)
	{
		return new TModifyActorMaterialParamBySplineProgressUnion
		{
			Type = TModifyActorMaterialParamBySplineProgress.IModifyActorMaterialParamBySplineProgressEnterSpline,
			Value = _imodifyactormaterialparambysplineprogressenterspline
		};
	}

	public IModifyActorMaterialParamBySplineProgressExitSplineT AsIModifyActorMaterialParamBySplineProgressExitSpline()
	{
		return As<IModifyActorMaterialParamBySplineProgressExitSplineT>();
	}

	public static TModifyActorMaterialParamBySplineProgressUnion FromIModifyActorMaterialParamBySplineProgressExitSpline(IModifyActorMaterialParamBySplineProgressExitSplineT _imodifyactormaterialparambysplineprogressexitspline)
	{
		return new TModifyActorMaterialParamBySplineProgressUnion
		{
			Type = TModifyActorMaterialParamBySplineProgress.IModifyActorMaterialParamBySplineProgressExitSpline,
			Value = _imodifyactormaterialparambysplineprogressexitspline
		};
	}

	public static int Pack(FlatBufferBuilder builder, TModifyActorMaterialParamBySplineProgressUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TModifyActorMaterialParamBySplineProgress.IModifyActorMaterialParamBySplineProgressEnterSpline => IModifyActorMaterialParamBySplineProgressEnterSpline.Pack(builder, _o.AsIModifyActorMaterialParamBySplineProgressEnterSpline()).Value, 
			TModifyActorMaterialParamBySplineProgress.IModifyActorMaterialParamBySplineProgressExitSpline => IModifyActorMaterialParamBySplineProgressExitSpline.Pack(builder, _o.AsIModifyActorMaterialParamBySplineProgressExitSpline()).Value, 
			_ => 0, 
		};
	}
}

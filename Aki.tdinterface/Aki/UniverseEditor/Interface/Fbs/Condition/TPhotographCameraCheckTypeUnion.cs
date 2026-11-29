using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TPhotographCameraCheckTypeUnion
{
	public TPhotographCameraCheckType Type { get; set; }

	public object Value { get; set; }

	public TPhotographCameraCheckTypeUnion()
	{
		Type = TPhotographCameraCheckType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhotographCameraCheckAspectRatioTypeT AsIPhotographCameraCheckAspectRatioType()
	{
		return As<IPhotographCameraCheckAspectRatioTypeT>();
	}

	public static TPhotographCameraCheckTypeUnion FromIPhotographCameraCheckAspectRatioType(IPhotographCameraCheckAspectRatioTypeT _iphotographcameracheckaspectratiotype)
	{
		return new TPhotographCameraCheckTypeUnion
		{
			Type = TPhotographCameraCheckType.IPhotographCameraCheckAspectRatioType,
			Value = _iphotographcameracheckaspectratiotype
		};
	}

	public IPhotographCameraCheckBlurIntensityT AsIPhotographCameraCheckBlurIntensity()
	{
		return As<IPhotographCameraCheckBlurIntensityT>();
	}

	public static TPhotographCameraCheckTypeUnion FromIPhotographCameraCheckBlurIntensity(IPhotographCameraCheckBlurIntensityT _iphotographcameracheckblurintensity)
	{
		return new TPhotographCameraCheckTypeUnion
		{
			Type = TPhotographCameraCheckType.IPhotographCameraCheckBlurIntensity,
			Value = _iphotographcameracheckblurintensity
		};
	}

	public IPhotographCameraCheckTemplateT AsIPhotographCameraCheckTemplate()
	{
		return As<IPhotographCameraCheckTemplateT>();
	}

	public static TPhotographCameraCheckTypeUnion FromIPhotographCameraCheckTemplate(IPhotographCameraCheckTemplateT _iphotographcamerachecktemplate)
	{
		return new TPhotographCameraCheckTypeUnion
		{
			Type = TPhotographCameraCheckType.IPhotographCameraCheckTemplate,
			Value = _iphotographcamerachecktemplate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPhotographCameraCheckTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPhotographCameraCheckType.IPhotographCameraCheckAspectRatioType => IPhotographCameraCheckAspectRatioType.Pack(builder, _o.AsIPhotographCameraCheckAspectRatioType()).Value, 
			TPhotographCameraCheckType.IPhotographCameraCheckBlurIntensity => IPhotographCameraCheckBlurIntensity.Pack(builder, _o.AsIPhotographCameraCheckBlurIntensity()).Value, 
			TPhotographCameraCheckType.IPhotographCameraCheckTemplate => IPhotographCameraCheckTemplate.Pack(builder, _o.AsIPhotographCameraCheckTemplate()).Value, 
			_ => 0, 
		};
	}
}

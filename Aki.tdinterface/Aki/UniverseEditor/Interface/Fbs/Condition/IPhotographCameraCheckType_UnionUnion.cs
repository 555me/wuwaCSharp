using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPhotographCameraCheckType_UnionUnion
{
	public IPhotographCameraCheckType_Union Type { get; set; }

	public object Value { get; set; }

	public IPhotographCameraCheckType_UnionUnion()
	{
		Type = IPhotographCameraCheckType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhotographCameraCheckTypeT AsIPhotographCameraCheckType()
	{
		return As<IPhotographCameraCheckTypeT>();
	}

	public static IPhotographCameraCheckType_UnionUnion FromIPhotographCameraCheckType(IPhotographCameraCheckTypeT _iphotographcamerachecktype)
	{
		return new IPhotographCameraCheckType_UnionUnion
		{
			Type = IPhotographCameraCheckType_Union.IPhotographCameraCheckType,
			Value = _iphotographcamerachecktype
		};
	}

	public IPhotographCameraCheckTemplateT AsIPhotographCameraCheckTemplate()
	{
		return As<IPhotographCameraCheckTemplateT>();
	}

	public static IPhotographCameraCheckType_UnionUnion FromIPhotographCameraCheckTemplate(IPhotographCameraCheckTemplateT _iphotographcamerachecktemplate)
	{
		return new IPhotographCameraCheckType_UnionUnion
		{
			Type = IPhotographCameraCheckType_Union.IPhotographCameraCheckTemplate,
			Value = _iphotographcamerachecktemplate
		};
	}

	public IPhotographCameraCheckAspectRatioTypeT AsIPhotographCameraCheckAspectRatioType()
	{
		return As<IPhotographCameraCheckAspectRatioTypeT>();
	}

	public static IPhotographCameraCheckType_UnionUnion FromIPhotographCameraCheckAspectRatioType(IPhotographCameraCheckAspectRatioTypeT _iphotographcameracheckaspectratiotype)
	{
		return new IPhotographCameraCheckType_UnionUnion
		{
			Type = IPhotographCameraCheckType_Union.IPhotographCameraCheckAspectRatioType,
			Value = _iphotographcameracheckaspectratiotype
		};
	}

	public IPhotographCameraCheckBlurIntensityT AsIPhotographCameraCheckBlurIntensity()
	{
		return As<IPhotographCameraCheckBlurIntensityT>();
	}

	public static IPhotographCameraCheckType_UnionUnion FromIPhotographCameraCheckBlurIntensity(IPhotographCameraCheckBlurIntensityT _iphotographcameracheckblurintensity)
	{
		return new IPhotographCameraCheckType_UnionUnion
		{
			Type = IPhotographCameraCheckType_Union.IPhotographCameraCheckBlurIntensity,
			Value = _iphotographcameracheckblurintensity
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPhotographCameraCheckType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPhotographCameraCheckType_Union.IPhotographCameraCheckType => IPhotographCameraCheckType.Pack(builder, _o.AsIPhotographCameraCheckType()).Value, 
			IPhotographCameraCheckType_Union.IPhotographCameraCheckTemplate => IPhotographCameraCheckTemplate.Pack(builder, _o.AsIPhotographCameraCheckTemplate()).Value, 
			IPhotographCameraCheckType_Union.IPhotographCameraCheckAspectRatioType => IPhotographCameraCheckAspectRatioType.Pack(builder, _o.AsIPhotographCameraCheckAspectRatioType()).Value, 
			IPhotographCameraCheckType_Union.IPhotographCameraCheckBlurIntensity => IPhotographCameraCheckBlurIntensity.Pack(builder, _o.AsIPhotographCameraCheckBlurIntensity()).Value, 
			_ => 0, 
		};
	}
}

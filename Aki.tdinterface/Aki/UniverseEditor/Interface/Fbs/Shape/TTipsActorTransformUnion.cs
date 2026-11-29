using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class TTipsActorTransformUnion
{
	public TTipsActorTransform Type { get; set; }

	public object Value { get; set; }

	public TTipsActorTransformUnion()
	{
		Type = TTipsActorTransform.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAbsoluteTipActorTransformT AsIAbsoluteTipActorTransform()
	{
		return As<IAbsoluteTipActorTransformT>();
	}

	public static TTipsActorTransformUnion FromIAbsoluteTipActorTransform(IAbsoluteTipActorTransformT _iabsolutetipactortransform)
	{
		return new TTipsActorTransformUnion
		{
			Type = TTipsActorTransform.IAbsoluteTipActorTransform,
			Value = _iabsolutetipactortransform
		};
	}

	public IRelativeTipActorTransformT AsIRelativeTipActorTransform()
	{
		return As<IRelativeTipActorTransformT>();
	}

	public static TTipsActorTransformUnion FromIRelativeTipActorTransform(IRelativeTipActorTransformT _irelativetipactortransform)
	{
		return new TTipsActorTransformUnion
		{
			Type = TTipsActorTransform.IRelativeTipActorTransform,
			Value = _irelativetipactortransform
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTipsActorTransformUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTipsActorTransform.IAbsoluteTipActorTransform => IAbsoluteTipActorTransform.Pack(builder, _o.AsIAbsoluteTipActorTransform()).Value, 
			TTipsActorTransform.IRelativeTipActorTransform => IRelativeTipActorTransform.Pack(builder, _o.AsIRelativeTipActorTransform()).Value, 
			_ => 0, 
		};
	}
}

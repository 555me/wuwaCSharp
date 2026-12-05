using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ITipActorTransform_UnionUnion
{
	public ITipActorTransform_Union Type { get; set; }

	public object Value { get; set; }

	public ITipActorTransform_UnionUnion()
	{
		Type = ITipActorTransform_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITipActorTransformT AsITipActorTransform()
	{
		return As<ITipActorTransformT>();
	}

	public static ITipActorTransform_UnionUnion FromITipActorTransform(ITipActorTransformT _itipactortransform)
	{
		return new ITipActorTransform_UnionUnion
		{
			Type = ITipActorTransform_Union.ITipActorTransform,
			Value = _itipactortransform
		};
	}

	public IAbsoluteTipActorTransformT AsIAbsoluteTipActorTransform()
	{
		return As<IAbsoluteTipActorTransformT>();
	}

	public static ITipActorTransform_UnionUnion FromIAbsoluteTipActorTransform(IAbsoluteTipActorTransformT _iabsolutetipactortransform)
	{
		return new ITipActorTransform_UnionUnion
		{
			Type = ITipActorTransform_Union.IAbsoluteTipActorTransform,
			Value = _iabsolutetipactortransform
		};
	}

	public IRelativeTipActorTransformT AsIRelativeTipActorTransform()
	{
		return As<IRelativeTipActorTransformT>();
	}

	public static ITipActorTransform_UnionUnion FromIRelativeTipActorTransform(IRelativeTipActorTransformT _irelativetipactortransform)
	{
		return new ITipActorTransform_UnionUnion
		{
			Type = ITipActorTransform_Union.IRelativeTipActorTransform,
			Value = _irelativetipactortransform
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITipActorTransform_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITipActorTransform_Union.ITipActorTransform => ITipActorTransform.Pack(builder, _o.AsITipActorTransform()).Value, 
			ITipActorTransform_Union.IAbsoluteTipActorTransform => IAbsoluteTipActorTransform.Pack(builder, _o.AsIAbsoluteTipActorTransform()).Value, 
			ITipActorTransform_Union.IRelativeTipActorTransform => IRelativeTipActorTransform.Pack(builder, _o.AsIRelativeTipActorTransform()).Value, 
			_ => 0, 
		};
	}
}

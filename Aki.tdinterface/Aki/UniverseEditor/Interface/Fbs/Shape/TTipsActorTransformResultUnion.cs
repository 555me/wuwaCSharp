using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class TTipsActorTransformResultUnion
{
	public TTipsActorTransformResult Type { get; set; }

	public object Value { get; set; }

	public TTipsActorTransformResultUnion()
	{
		Type = TTipsActorTransformResult.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAbsoluteTipsActorTransformResultT AsIAbsoluteTipsActorTransformResult()
	{
		return As<IAbsoluteTipsActorTransformResultT>();
	}

	public static TTipsActorTransformResultUnion FromIAbsoluteTipsActorTransformResult(IAbsoluteTipsActorTransformResultT _iabsolutetipsactortransformresult)
	{
		return new TTipsActorTransformResultUnion
		{
			Type = TTipsActorTransformResult.IAbsoluteTipsActorTransformResult,
			Value = _iabsolutetipsactortransformresult
		};
	}

	public IRelativeTipsActorTransformResultT AsIRelativeTipsActorTransformResult()
	{
		return As<IRelativeTipsActorTransformResultT>();
	}

	public static TTipsActorTransformResultUnion FromIRelativeTipsActorTransformResult(IRelativeTipsActorTransformResultT _irelativetipsactortransformresult)
	{
		return new TTipsActorTransformResultUnion
		{
			Type = TTipsActorTransformResult.IRelativeTipsActorTransformResult,
			Value = _irelativetipsactortransformresult
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTipsActorTransformResultUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTipsActorTransformResult.IAbsoluteTipsActorTransformResult => IAbsoluteTipsActorTransformResult.Pack(builder, _o.AsIAbsoluteTipsActorTransformResult()).Value, 
			TTipsActorTransformResult.IRelativeTipsActorTransformResult => IRelativeTipsActorTransformResult.Pack(builder, _o.AsIRelativeTipsActorTransformResult()).Value, 
			_ => 0, 
		};
	}
}

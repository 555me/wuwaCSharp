using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ITipsActorTransformResult_UnionUnion
{
	public ITipsActorTransformResult_Union Type { get; set; }

	public object Value { get; set; }

	public ITipsActorTransformResult_UnionUnion()
	{
		Type = ITipsActorTransformResult_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITipsActorTransformResultT AsITipsActorTransformResult()
	{
		return As<ITipsActorTransformResultT>();
	}

	public static ITipsActorTransformResult_UnionUnion FromITipsActorTransformResult(ITipsActorTransformResultT _itipsactortransformresult)
	{
		return new ITipsActorTransformResult_UnionUnion
		{
			Type = ITipsActorTransformResult_Union.ITipsActorTransformResult,
			Value = _itipsactortransformresult
		};
	}

	public IAbsoluteTipsActorTransformResultT AsIAbsoluteTipsActorTransformResult()
	{
		return As<IAbsoluteTipsActorTransformResultT>();
	}

	public static ITipsActorTransformResult_UnionUnion FromIAbsoluteTipsActorTransformResult(IAbsoluteTipsActorTransformResultT _iabsolutetipsactortransformresult)
	{
		return new ITipsActorTransformResult_UnionUnion
		{
			Type = ITipsActorTransformResult_Union.IAbsoluteTipsActorTransformResult,
			Value = _iabsolutetipsactortransformresult
		};
	}

	public IRelativeTipsActorTransformResultT AsIRelativeTipsActorTransformResult()
	{
		return As<IRelativeTipsActorTransformResultT>();
	}

	public static ITipsActorTransformResult_UnionUnion FromIRelativeTipsActorTransformResult(IRelativeTipsActorTransformResultT _irelativetipsactortransformresult)
	{
		return new ITipsActorTransformResult_UnionUnion
		{
			Type = ITipsActorTransformResult_Union.IRelativeTipsActorTransformResult,
			Value = _irelativetipsactortransformresult
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITipsActorTransformResult_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITipsActorTransformResult_Union.ITipsActorTransformResult => ITipsActorTransformResult.Pack(builder, _o.AsITipsActorTransformResult()).Value, 
			ITipsActorTransformResult_Union.IAbsoluteTipsActorTransformResult => IAbsoluteTipsActorTransformResult.Pack(builder, _o.AsIAbsoluteTipsActorTransformResult()).Value, 
			ITipsActorTransformResult_Union.IRelativeTipsActorTransformResult => IRelativeTipsActorTransformResult.Pack(builder, _o.AsIRelativeTipsActorTransformResult()).Value, 
			_ => 0, 
		};
	}
}

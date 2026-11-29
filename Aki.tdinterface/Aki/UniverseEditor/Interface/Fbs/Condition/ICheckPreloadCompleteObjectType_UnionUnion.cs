using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPreloadCompleteObjectType_UnionUnion
{
	public ICheckPreloadCompleteObjectType_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckPreloadCompleteObjectType_UnionUnion()
	{
		Type = ICheckPreloadCompleteObjectType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckPreloadCompleteObjectTypeT AsICheckPreloadCompleteObjectType()
	{
		return As<ICheckPreloadCompleteObjectTypeT>();
	}

	public static ICheckPreloadCompleteObjectType_UnionUnion FromICheckPreloadCompleteObjectType(ICheckPreloadCompleteObjectTypeT _icheckpreloadcompleteobjecttype)
	{
		return new ICheckPreloadCompleteObjectType_UnionUnion
		{
			Type = ICheckPreloadCompleteObjectType_Union.ICheckPreloadCompleteObjectType,
			Value = _icheckpreloadcompleteobjecttype
		};
	}

	public ICheckPreloadCompleteLinkResourceT AsICheckPreloadCompleteLinkResource()
	{
		return As<ICheckPreloadCompleteLinkResourceT>();
	}

	public static ICheckPreloadCompleteObjectType_UnionUnion FromICheckPreloadCompleteLinkResource(ICheckPreloadCompleteLinkResourceT _icheckpreloadcompletelinkresource)
	{
		return new ICheckPreloadCompleteObjectType_UnionUnion
		{
			Type = ICheckPreloadCompleteObjectType_Union.ICheckPreloadCompleteLinkResource,
			Value = _icheckpreloadcompletelinkresource
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckPreloadCompleteObjectType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckPreloadCompleteObjectType_Union.ICheckPreloadCompleteObjectType => ICheckPreloadCompleteObjectType.Pack(builder, _o.AsICheckPreloadCompleteObjectType()).Value, 
			ICheckPreloadCompleteObjectType_Union.ICheckPreloadCompleteLinkResource => ICheckPreloadCompleteLinkResource.Pack(builder, _o.AsICheckPreloadCompleteLinkResource()).Value, 
			_ => 0, 
		};
	}
}

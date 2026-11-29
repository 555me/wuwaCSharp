using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWordArtResourceType_UnionUnion
{
	public IWordArtResourceType_Union Type { get; set; }

	public object Value { get; set; }

	public IWordArtResourceType_UnionUnion()
	{
		Type = IWordArtResourceType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWordArtResourceTypeT AsIWordArtResourceType()
	{
		return As<IWordArtResourceTypeT>();
	}

	public static IWordArtResourceType_UnionUnion FromIWordArtResourceType(IWordArtResourceTypeT _iwordartresourcetype)
	{
		return new IWordArtResourceType_UnionUnion
		{
			Type = IWordArtResourceType_Union.IWordArtResourceType,
			Value = _iwordartresourcetype
		};
	}

	public IWordArtDefaultResourceTypeT AsIWordArtDefaultResourceType()
	{
		return As<IWordArtDefaultResourceTypeT>();
	}

	public static IWordArtResourceType_UnionUnion FromIWordArtDefaultResourceType(IWordArtDefaultResourceTypeT _iwordartdefaultresourcetype)
	{
		return new IWordArtResourceType_UnionUnion
		{
			Type = IWordArtResourceType_Union.IWordArtDefaultResourceType,
			Value = _iwordartdefaultresourcetype
		};
	}

	public static int Pack(FlatBufferBuilder builder, IWordArtResourceType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IWordArtResourceType_Union.IWordArtResourceType => IWordArtResourceType.Pack(builder, _o.AsIWordArtResourceType()).Value, 
			IWordArtResourceType_Union.IWordArtDefaultResourceType => IWordArtDefaultResourceType.Pack(builder, _o.AsIWordArtDefaultResourceType()).Value, 
			_ => 0, 
		};
	}
}

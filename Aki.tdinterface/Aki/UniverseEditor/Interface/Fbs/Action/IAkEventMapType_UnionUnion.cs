using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAkEventMapType_UnionUnion
{
	public IAkEventMapType_Union Type { get; set; }

	public object Value { get; set; }

	public IAkEventMapType_UnionUnion()
	{
		Type = IAkEventMapType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAkEventMapTypeT AsIAkEventMapType()
	{
		return As<IAkEventMapTypeT>();
	}

	public static IAkEventMapType_UnionUnion FromIAkEventMapType(IAkEventMapTypeT _iakeventmaptype)
	{
		return new IAkEventMapType_UnionUnion
		{
			Type = IAkEventMapType_Union.IAkEventMapType,
			Value = _iakeventmaptype
		};
	}

	public IPlayMapMusicT AsIPlayMapMusic()
	{
		return As<IPlayMapMusicT>();
	}

	public static IAkEventMapType_UnionUnion FromIPlayMapMusic(IPlayMapMusicT _iplaymapmusic)
	{
		return new IAkEventMapType_UnionUnion
		{
			Type = IAkEventMapType_Union.IPlayMapMusic,
			Value = _iplaymapmusic
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAkEventMapType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAkEventMapType_Union.IAkEventMapType => IAkEventMapType.Pack(builder, _o.AsIAkEventMapType()).Value, 
			IAkEventMapType_Union.IPlayMapMusic => IPlayMapMusic.Pack(builder, _o.AsIPlayMapMusic()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TPostAkEventUnion
{
	public TPostAkEvent Type { get; set; }

	public object Value { get; set; }

	public TPostAkEventUnion()
	{
		Type = TPostAkEvent.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPostAkEventGlobalT AsIPostAkEventGlobal()
	{
		return As<IPostAkEventGlobalT>();
	}

	public static TPostAkEventUnion FromIPostAkEventGlobal(IPostAkEventGlobalT _ipostakeventglobal)
	{
		return new TPostAkEventUnion
		{
			Type = TPostAkEvent.IPostAkEventGlobal,
			Value = _ipostakeventglobal
		};
	}

	public IPostAkEventMapT AsIPostAkEventMap()
	{
		return As<IPostAkEventMapT>();
	}

	public static TPostAkEventUnion FromIPostAkEventMap(IPostAkEventMapT _ipostakeventmap)
	{
		return new TPostAkEventUnion
		{
			Type = TPostAkEvent.IPostAkEventMap,
			Value = _ipostakeventmap
		};
	}

	public IPostAkEventMusicSubtitleT AsIPostAkEventMusicSubtitle()
	{
		return As<IPostAkEventMusicSubtitleT>();
	}

	public static TPostAkEventUnion FromIPostAkEventMusicSubtitle(IPostAkEventMusicSubtitleT _ipostakeventmusicsubtitle)
	{
		return new TPostAkEventUnion
		{
			Type = TPostAkEvent.IPostAkEventMusicSubtitle,
			Value = _ipostakeventmusicsubtitle
		};
	}

	public IPostAkEventTargetedT AsIPostAkEventTargeted()
	{
		return As<IPostAkEventTargetedT>();
	}

	public static TPostAkEventUnion FromIPostAkEventTargeted(IPostAkEventTargetedT _ipostakeventtargeted)
	{
		return new TPostAkEventUnion
		{
			Type = TPostAkEvent.IPostAkEventTargeted,
			Value = _ipostakeventtargeted
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPostAkEventUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPostAkEvent.IPostAkEventGlobal => IPostAkEventGlobal.Pack(builder, _o.AsIPostAkEventGlobal()).Value, 
			TPostAkEvent.IPostAkEventMap => IPostAkEventMap.Pack(builder, _o.AsIPostAkEventMap()).Value, 
			TPostAkEvent.IPostAkEventMusicSubtitle => IPostAkEventMusicSubtitle.Pack(builder, _o.AsIPostAkEventMusicSubtitle()).Value, 
			TPostAkEvent.IPostAkEventTargeted => IPostAkEventTargeted.Pack(builder, _o.AsIPostAkEventTargeted()).Value, 
			_ => 0, 
		};
	}
}

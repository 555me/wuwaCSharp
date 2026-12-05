using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPostAkEventType_UnionUnion
{
	public IPostAkEventType_Union Type { get; set; }

	public object Value { get; set; }

	public IPostAkEventType_UnionUnion()
	{
		Type = IPostAkEventType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPostAkEventTypeT AsIPostAkEventType()
	{
		return As<IPostAkEventTypeT>();
	}

	public static IPostAkEventType_UnionUnion FromIPostAkEventType(IPostAkEventTypeT _ipostakeventtype)
	{
		return new IPostAkEventType_UnionUnion
		{
			Type = IPostAkEventType_Union.IPostAkEventType,
			Value = _ipostakeventtype
		};
	}

	public IPostAkEventTargetedT AsIPostAkEventTargeted()
	{
		return As<IPostAkEventTargetedT>();
	}

	public static IPostAkEventType_UnionUnion FromIPostAkEventTargeted(IPostAkEventTargetedT _ipostakeventtargeted)
	{
		return new IPostAkEventType_UnionUnion
		{
			Type = IPostAkEventType_Union.IPostAkEventTargeted,
			Value = _ipostakeventtargeted
		};
	}

	public IPostAkEventGlobalT AsIPostAkEventGlobal()
	{
		return As<IPostAkEventGlobalT>();
	}

	public static IPostAkEventType_UnionUnion FromIPostAkEventGlobal(IPostAkEventGlobalT _ipostakeventglobal)
	{
		return new IPostAkEventType_UnionUnion
		{
			Type = IPostAkEventType_Union.IPostAkEventGlobal,
			Value = _ipostakeventglobal
		};
	}

	public IPostAkEventMapT AsIPostAkEventMap()
	{
		return As<IPostAkEventMapT>();
	}

	public static IPostAkEventType_UnionUnion FromIPostAkEventMap(IPostAkEventMapT _ipostakeventmap)
	{
		return new IPostAkEventType_UnionUnion
		{
			Type = IPostAkEventType_Union.IPostAkEventMap,
			Value = _ipostakeventmap
		};
	}

	public IPostAkEventMusicSubtitleT AsIPostAkEventMusicSubtitle()
	{
		return As<IPostAkEventMusicSubtitleT>();
	}

	public static IPostAkEventType_UnionUnion FromIPostAkEventMusicSubtitle(IPostAkEventMusicSubtitleT _ipostakeventmusicsubtitle)
	{
		return new IPostAkEventType_UnionUnion
		{
			Type = IPostAkEventType_Union.IPostAkEventMusicSubtitle,
			Value = _ipostakeventmusicsubtitle
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPostAkEventType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPostAkEventType_Union.IPostAkEventType => IPostAkEventType.Pack(builder, _o.AsIPostAkEventType()).Value, 
			IPostAkEventType_Union.IPostAkEventTargeted => IPostAkEventTargeted.Pack(builder, _o.AsIPostAkEventTargeted()).Value, 
			IPostAkEventType_Union.IPostAkEventGlobal => IPostAkEventGlobal.Pack(builder, _o.AsIPostAkEventGlobal()).Value, 
			IPostAkEventType_Union.IPostAkEventMap => IPostAkEventMap.Pack(builder, _o.AsIPostAkEventMap()).Value, 
			IPostAkEventType_Union.IPostAkEventMusicSubtitle => IPostAkEventMusicSubtitle.Pack(builder, _o.AsIPostAkEventMusicSubtitle()).Value, 
			_ => 0, 
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPostAkEventMap : IPostAkEventType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPostAkEventMap Instance;

	private IPlayMapMusic? _MapEventTypeCache;

	private bool _MapEventTypeInited;

	public override EPostAkEvent Type => (EPostAkEvent)Instance.Type;

	public virtual IPlayMapMusic MapEventType
	{
		get
		{
			if (_MapEventTypeInited)
			{
				return _MapEventTypeCache;
			}
			_MapEventTypeInited = true;
			_MapEventTypeCache = IPlayMapMusic.Create(Instance.MapEventType);
			return _MapEventTypeCache;
		}
	}

	public virtual string AkEvent => Instance.AkEvent;

	public static IPostAkEventMap Create(Aki.UniverseEditor.Interface.Fbs.Action.IPostAkEventMap? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPostAkEventMap
		{
			Instance = instance.Value
		};
	}
}

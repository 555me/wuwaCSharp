using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBoxAkEvent : IAkEventTypeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBoxAkEvent Instance;

	public override EAkEventType Type => (EAkEventType)Instance.Type;

	public virtual EAudioType AudioType => (EAudioType)Instance.AudioType;

	public virtual int Priority => Instance.Priority;

	public static IBoxAkEvent Create(Aki.UniverseEditor.Interface.Fbs.Component.IBoxAkEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBoxAkEvent
		{
			Instance = instance.Value
		};
	}
}

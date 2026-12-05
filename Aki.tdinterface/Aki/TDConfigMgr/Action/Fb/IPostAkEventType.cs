using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPostAkEventType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPostAkEventType Instance;

	public virtual EPostAkEvent Type => (EPostAkEvent)Instance.Type;

	public static IPostAkEventType Create(Aki.UniverseEditor.Interface.Fbs.Action.IPostAkEventType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPostAkEventType
		{
			Instance = instance.Value
		};
	}
}

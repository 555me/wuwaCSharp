using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPostAkEventGlobal : IPostAkEventType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPostAkEventGlobal Instance;

	public override EPostAkEvent Type => (EPostAkEvent)Instance.Type;

	public virtual string AkEvent => Instance.AkEvent;

	public static IPostAkEventGlobal Create(Aki.UniverseEditor.Interface.Fbs.Action.IPostAkEventGlobal? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPostAkEventGlobal
		{
			Instance = instance.Value
		};
	}
}

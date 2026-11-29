using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IShowTalkFrameEventPosition
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkFrameEventPosition Instance;

	public virtual int TalkItemId => Instance.TalkItemId;

	public virtual int Offset => Instance.Offset;

	public static IShowTalkFrameEventPosition Create(Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkFrameEventPosition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowTalkFrameEventPosition
		{
			Instance = instance.Value
		};
	}
}

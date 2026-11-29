using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class JumpTalk : ActionParams
{
	private IJumpTalk Instance;

	public virtual int TalkId => Instance.TalkId;

	public static JumpTalk Create(IJumpTalk? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new JumpTalk
		{
			Instance = instance.Value
		};
	}
}

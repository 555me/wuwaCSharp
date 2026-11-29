using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IShowTalkCameraMotion
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkCameraMotion Instance;

	public virtual EShowTalkCameraMotionType Type => (EShowTalkCameraMotionType)Instance.Type;

	public static IShowTalkCameraMotion Create(Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkCameraMotion? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowTalkCameraMotion
		{
			Instance = instance.Value
		};
	}
}

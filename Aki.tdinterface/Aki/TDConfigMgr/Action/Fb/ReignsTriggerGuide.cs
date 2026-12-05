using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ReignsTriggerGuide : ActionParams
{
	private IReignsTriggerGuide Instance;

	public virtual int GuideId => Instance.GuideId;

	public static ReignsTriggerGuide Create(IReignsTriggerGuide? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ReignsTriggerGuide
		{
			Instance = instance.Value
		};
	}
}

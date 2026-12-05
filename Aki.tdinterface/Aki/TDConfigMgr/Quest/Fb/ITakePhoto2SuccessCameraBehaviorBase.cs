using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2SuccessCameraBehaviorBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2SuccessCameraBehaviorBase Instance;

	public virtual ETakePhoto2SuccessCameraBehavior Type => (ETakePhoto2SuccessCameraBehavior)Instance.Type;

	public static ITakePhoto2SuccessCameraBehaviorBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2SuccessCameraBehaviorBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2SuccessCameraBehaviorBase
		{
			Instance = instance.Value
		};
	}
}

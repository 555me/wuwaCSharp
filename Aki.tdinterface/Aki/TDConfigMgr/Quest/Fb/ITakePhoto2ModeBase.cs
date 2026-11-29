using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2ModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2ModeBase Instance;

	public virtual ETakePhoto2Mode Type => (ETakePhoto2Mode)Instance.Type;

	public static ITakePhoto2ModeBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2ModeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2ModeBase
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IEnableSystemConfig Instance;

	public virtual EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public static IEnableSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IEnableSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableSystemConfig
		{
			Instance = instance.Value
		};
	}
}

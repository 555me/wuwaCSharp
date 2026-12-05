using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IWaveConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IWaveConfig Instance;

	public virtual int Id => Instance.Id;

	public static IWaveConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IWaveConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWaveConfig
		{
			Instance = instance.Value
		};
	}
}

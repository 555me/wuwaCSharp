using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRecallConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRecallConfig Instance;

	public virtual int RecallId => Instance.RecallId;

	public static IRecallConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRecallConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRecallConfig
		{
			Instance = instance.Value
		};
	}
}

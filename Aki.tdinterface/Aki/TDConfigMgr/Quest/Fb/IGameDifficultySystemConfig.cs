using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IGameDifficultySystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IGameDifficultySystemConfig Instance;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public static IGameDifficultySystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IGameDifficultySystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGameDifficultySystemConfig
		{
			Instance = instance.Value
		};
	}
}

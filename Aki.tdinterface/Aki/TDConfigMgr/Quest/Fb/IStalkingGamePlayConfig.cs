using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IStalkingGamePlayConfig : ISpecialGamePlayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IStalkingGamePlayConfig Instance;

	public override ESpecialGamePlayConfigType Type => (ESpecialGamePlayConfigType)Instance.Type;

	public static IStalkingGamePlayConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IStalkingGamePlayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStalkingGamePlayConfig
		{
			Instance = instance.Value
		};
	}
}

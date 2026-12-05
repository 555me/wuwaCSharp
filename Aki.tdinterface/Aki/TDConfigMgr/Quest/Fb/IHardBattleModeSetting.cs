using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IHardBattleModeSetting
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IHardBattleModeSetting Instance;

	public virtual bool? CanOpenHardBattleMode
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.CanOpenHardBattleMode;
		}
	}

	public static IHardBattleModeSetting Create(Aki.UniverseEditor.Interface.Fbs.Quest.IHardBattleModeSetting? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHardBattleModeSetting
		{
			Instance = instance.Value
		};
	}
}

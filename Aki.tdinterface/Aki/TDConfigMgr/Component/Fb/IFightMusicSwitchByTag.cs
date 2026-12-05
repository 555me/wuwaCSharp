using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFightMusicSwitchByTag
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFightMusicSwitchByTag Instance;

	public virtual string FightMusic => Instance.FightMusic;

	public virtual string? ActivateTag => Instance.ActivateTag;

	public static IFightMusicSwitchByTag Create(Aki.UniverseEditor.Interface.Fbs.Component.IFightMusicSwitchByTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFightMusicSwitchByTag
		{
			Instance = instance.Value
		};
	}
}

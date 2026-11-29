using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFightMusicsSwitchType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFightMusicsSwitchType Instance;

	public virtual EFightMusicsSwitchType Type => (EFightMusicsSwitchType)Instance.Type;

	public static IFightMusicsSwitchType Create(Aki.UniverseEditor.Interface.Fbs.Component.IFightMusicsSwitchType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFightMusicsSwitchType
		{
			Instance = instance.Value
		};
	}
}

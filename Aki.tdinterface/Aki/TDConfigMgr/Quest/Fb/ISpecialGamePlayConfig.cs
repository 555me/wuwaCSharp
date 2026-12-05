using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISpecialGamePlayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISpecialGamePlayConfig Instance;

	public virtual ESpecialGamePlayConfigType Type => (ESpecialGamePlayConfigType)Instance.Type;

	public static ISpecialGamePlayConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISpecialGamePlayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpecialGamePlayConfig
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IFreezeOnSightGamePlayConfig : ISpecialGamePlayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IFreezeOnSightGamePlayConfig Instance;

	public override ESpecialGamePlayConfigType Type => (ESpecialGamePlayConfigType)Instance.Type;

	public static IFreezeOnSightGamePlayConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IFreezeOnSightGamePlayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFreezeOnSightGamePlayConfig
		{
			Instance = instance.Value
		};
	}
}

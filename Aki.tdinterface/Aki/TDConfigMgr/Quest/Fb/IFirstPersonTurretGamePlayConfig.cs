using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IFirstPersonTurretGamePlayConfig : ISpecialGamePlayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IFirstPersonTurretGamePlayConfig Instance;

	public override ESpecialGamePlayConfigType Type => (ESpecialGamePlayConfigType)Instance.Type;

	public static IFirstPersonTurretGamePlayConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IFirstPersonTurretGamePlayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFirstPersonTurretGamePlayConfig
		{
			Instance = instance.Value
		};
	}
}

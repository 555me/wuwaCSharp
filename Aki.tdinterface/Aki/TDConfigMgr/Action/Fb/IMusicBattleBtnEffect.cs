using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMusicBattleBtnEffect : ISkillBtnEffectBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMusicBattleBtnEffect Instance;

	public override ESkillBtnEffectType Type => (ESkillBtnEffectType)Instance.Type;

	public static IMusicBattleBtnEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IMusicBattleBtnEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMusicBattleBtnEffect
		{
			Instance = instance.Value
		};
	}
}

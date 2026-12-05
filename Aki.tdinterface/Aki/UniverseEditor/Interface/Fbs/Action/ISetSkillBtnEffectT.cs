namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetSkillBtnEffectT
{
	public ESkillButtonType SkillBtnType { get; set; }

	public IMusicBattleBtnEffectT SkillBtnEffectData { get; set; }

	public float Time { get; set; }

	public ISetSkillBtnEffectT()
	{
		SkillBtnType = ESkillButtonType.None;
		SkillBtnEffectData = null;
		Time = 0f;
	}
}

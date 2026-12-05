namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonTypeFormationData
{
	public string? SkillIconPath;

	public int EnableSkillId;

	public bool IsLongPressControlCamera;

	public int LongPressTime;

	public bool IgnoreHiddenTag;

	public bool IgnoreDefaultHidden;

	public ESkillButtonExtraEffect ExtraEffect;

	public float ExtraEffectDuration;

	public void Clear()
	{
		SkillIconPath = null;
		EnableSkillId = 0;
		IsLongPressControlCamera = false;
		LongPressTime = 0;
		IgnoreHiddenTag = false;
		IgnoreDefaultHidden = false;
		ExtraEffect = ESkillButtonExtraEffect.None;
		ExtraEffectDuration = 0f;
	}
}

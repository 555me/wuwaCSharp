namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct SkillTipEvent(string? icon, string? nameKey, bool isUltimate, ESkillCastEffect castEffect)
{
	public string? Icon = icon;

	public string? NameKey = nameKey;

	public bool IsUltimate = isUltimate;

	public ESkillCastEffect CastEffect = castEffect;
}

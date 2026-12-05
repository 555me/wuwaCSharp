namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoRoleSkillInfo : IKurotatoRoleSkillInfo
{
	public int AttrId { get; set; }

	public int Value { get; set; }

	public bool IsRecommend { get; set; }

	public bool? IsAddition { get; set; }

	public int? BaseValue { get; set; }

	public bool? IsLocked { get; set; }

	public int? LockedValue { get; set; }
}

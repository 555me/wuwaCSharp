namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoRoleSkillInfo
{
	int AttrId { get; set; }

	int Value { get; set; }

	bool IsRecommend { get; set; }

	bool? IsAddition { get; set; }

	int? BaseValue { get; set; }

	bool? IsLocked { get; set; }

	int? LockedValue { get; set; }
}

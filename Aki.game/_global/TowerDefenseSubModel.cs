public class TowerDefenseSubModel : KscSubModelBase
{
	public static readonly string SkillDtPath;

	public static readonly string EntityDtPath;

	static TowerDefenseSubModel()
	{
		SkillDtPath = "/Game/Aki/Data/SimpleCombat/2_6TaFang/Player/AssistMachine/SkillComp/DT_KscSkill_AssistMachine.DT_KscSkill_AssistMachine";
		EntityDtPath = "/Game/Aki/Data/SimpleCombat/2_6TaFang/Player/DT_KscEntity.DT_KscEntity";
	}

	public override string GetSkillDtPath()
	{
		return SkillDtPath;
	}

	public override string GetEntityDtPath()
	{
		return EntityDtPath;
	}
}

public class MonsterGroupAiComponent : BaseGroupAiComponent
{
	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override void OnGroupPatrolRegistered()
	{
		((EntityComponent)this).Entity.GetComponent<BaseTagComponent>()?.AddTag(GameplayTagDefine.EGameplayTagId["怪物.common.关卡.群组巡逻"]);
	}

	public override bool ShouldForceResetPatrolOnLargeDelta()
	{
		return false;
	}

	public override void PushPatrolMoveInfo(EGroupPatrolMemberRole role)
	{
		if (role != EGroupPatrolMemberRole.Captain)
		{
			base.PushPatrolMoveInfo(role);
		}
	}
}

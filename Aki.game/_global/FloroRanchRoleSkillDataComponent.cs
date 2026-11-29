using System;
using Aki.Protocol;

[FloroRanchEntityComponent(EFloroRanchEntityComponent.FloroRanchRoleSkillDataComponent)]
public class FloroRanchRoleSkillDataComponent : FloroRanchEntityDataBaseComponent
{
	public FloroRanchSkillData? SkillData;

	public int CanUseCount;

	public int CurDayCanUseNum;

	public override void RefreshEntityData(FloroRanchPlayUnit entityData)
	{
		if (entityData.SKillData == null)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)59, GetType().Name + " RefreshEntityData failed, SkillData is undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SkillData = FloroRanchModel.Instance.GetFloroRanchSkillData(entityData.SKillData.SkillId);
		CanUseCount = entityData.SKillData.CurCanUseNum;
		CurDayCanUseNum = entityData.SKillData.CurDayCanUseNum;
	}

	public bool CanUseSkill()
	{
		if (CanUseCount > 0)
		{
			return CurDayCanUseNum > 0;
		}
		return false;
	}

	public override string Info()
	{
		return $"SkillId: {SkillData.Id}, SkillName: {SkillData.GetRealName()}";
	}

	public override string DebugInfo()
	{
		return SkillData.GetRealName();
	}
}

using System;
using System.Collections.Generic;
using Aki.Config;

public class RoleFavorExperienceClassifyData : RoleFavorClassifyDataBase
{
	private readonly EFavorExperienceType ExperienceType = EFavorExperienceType.File;

	public RoleFavorExperienceClassifyData(string titleTableId, int roleId, EFavorExperienceType experienceType)
		: base(titleTableId, roleId)
	{
		ExperienceType = experienceType;
	}

	protected override EFavorTabType GetFavorTabType()
	{
		return EFavorTabType.Experience;
	}

	protected override void InitContentDataList()
	{
		if (ExperienceType == EFavorExperienceType.File)
		{
			InitRoleInfoContentData();
		}
		else
		{
			InitRoleStoryContentData();
		}
	}

	private void InitRoleInfoContentData()
	{
		ContentDataList.Clear();
		ContentDataList.Add(CreateRoleInfoContentData(EFavorExperienceSubType.RoleBaseInfo));
		ContentDataList.Add(CreateRoleInfoContentData(EFavorExperienceSubType.RolePowerFile));
	}

	private void InitRoleStoryContentData()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		ContentDataList.Clear();
		IReadOnlyList<FavorStory> favorStoryConfig = RoleFavorConfig.Instance.GetFavorStoryConfig(RoleId);
		if (favorStoryConfig != null)
		{
			int count = favorStoryConfig.Count;
			for (int i = 0; i < count; i++)
			{
				FavorStory config = favorStoryConfig[i];
				ContentDataList.Add(CreateRoleStoryContentData(config));
			}
		}
	}

	private RoleFavorRoleInfoContentData CreateRoleInfoContentData(EFavorExperienceSubType favorRoleInfoType)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int roleId = RoleId;
		Nullable favorRoleInfoConfig = RoleFavorConfig.Instance.GetFavorRoleInfoConfig(roleId);
		if (!favorRoleInfoConfig.HasValue)
		{
			throw new Exception("GetFavorRoleInfoConfig failed");
		}
		return new RoleFavorRoleInfoContentData(roleId, favorRoleInfoType, favorRoleInfoConfig.Value);
	}

	private RoleFavorStoryContentData CreateRoleStoryContentData(FavorStory config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new RoleFavorStoryContentData(RoleId, config);
	}
}

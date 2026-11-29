using Aki.Config;

public class RoleFavorRoleInfoContentData : RoleFavorContentDataBase
{
	public FavorRoleInfo ConfigData;

	public EFavorExperienceSubType FavorExperienceSubType = EFavorExperienceSubType.RoleBaseInfo;

	public override int ConfigId => ConfigData.Id;

	public override int ConfigConGroupId => ConfigData.CondGroupId;

	public override string TitleTextId => "";

	public override string ContentTextId => "";

	public RoleFavorRoleInfoContentData(int roleId, EFavorExperienceSubType favorExperienceSubType, FavorRoleInfo configData)
		: base(roleId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		FavorExperienceSubType = favorExperienceSubType;
		ConfigData = configData;
	}

	protected override EFavorContentType GetFavorContentType()
	{
		return EFavorContentType.ExperienceFile;
	}
}

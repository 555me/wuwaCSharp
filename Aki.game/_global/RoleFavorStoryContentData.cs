using Aki.Config;

public class RoleFavorStoryContentData : RoleFavorContentDataBase
{
	public FavorStory ConfigData;

	public EFavorExperienceSubType FavorExperienceSubType = EFavorExperienceSubType.RoleStory;

	public override int ConfigId => ConfigData.Id;

	public override int ConfigConGroupId => ConfigData.CondGroupId;

	public override string TitleTextId => ConfigData.Title;

	public override string ContentTextId => ConfigData.Content;

	public RoleFavorStoryContentData(int roleId, FavorStory configData)
		: base(roleId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ConfigData = configData;
	}

	protected override EFavorContentType GetFavorContentType()
	{
		return EFavorContentType.ExperienceStory;
	}
}

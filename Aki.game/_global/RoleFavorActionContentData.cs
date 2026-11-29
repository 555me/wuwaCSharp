using Aki.Config;

public class RoleFavorActionContentData : RoleFavorContentDataBase
{
	public EFavorActionType FavorActionParamType = EFavorActionType.IdleAction;

	public Motion ConfigData;

	public override int ConfigId => ConfigData.Id;

	public override int ConfigConGroupId => ConfigData.CondGroupId;

	public override string TitleTextId => ConfigData.Title;

	public override string ContentTextId => ConfigData.Content;

	public RoleFavorActionContentData(int roleId, EFavorActionType favorActionParamType, Motion configData)
		: base(roleId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		FavorActionParamType = favorActionParamType;
		ConfigData = configData;
	}

	protected override EFavorContentType GetFavorContentType()
	{
		return EFavorContentType.Action;
	}
}

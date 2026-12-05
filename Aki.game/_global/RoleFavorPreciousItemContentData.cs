using Aki.Config;

public class RoleFavorPreciousItemContentData : RoleFavorContentDataBase
{
	public FavorGoods ConfigData;

	public override int ConfigId => ConfigData.Id;

	public override int ConfigConGroupId => ConfigData.CondGroupId;

	public override string TitleTextId => ConfigData.Title;

	public override string ContentTextId => ConfigData.Content;

	public RoleFavorPreciousItemContentData(int roleId, FavorGoods configData)
		: base(roleId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		ConfigData = configData;
	}

	protected override EFavorContentType GetFavorContentType()
	{
		return EFavorContentType.PreciousItem;
	}
}

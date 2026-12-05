using System.Collections.Generic;
using Aki.Config;

public class RoleFavorPreciousItemClassifyData : RoleFavorClassifyDataBase
{
	public RoleFavorPreciousItemClassifyData(string titleTableId, int roleId)
		: base(titleTableId, roleId)
	{
	}

	protected override EFavorTabType GetFavorTabType()
	{
		return EFavorTabType.PreciousItem;
	}

	protected override void InitContentDataList()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		ContentDataList.Clear();
		IReadOnlyList<FavorGoods> favorGoodsConfig = RoleFavorConfig.Instance.GetFavorGoodsConfig(RoleId);
		if (favorGoodsConfig != null)
		{
			int count = favorGoodsConfig.Count;
			for (int i = 0; i < count; i++)
			{
				FavorGoods config = favorGoodsConfig[i];
				ContentDataList.Add(CreatePreciousItemContentData(config));
			}
		}
	}

	private RoleFavorPreciousItemContentData CreatePreciousItemContentData(FavorGoods config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new RoleFavorPreciousItemContentData(RoleId, config);
	}
}

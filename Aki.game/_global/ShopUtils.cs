public class ShopUtils
{
	private const int EXP_ID = 1;

	private const int GOLD_ID = 2;

	private const int DIAMOND_ID = 3;

	public static int GetResource(int id)
	{
		switch (id)
		{
		case 1:
		{
			int? numberPropById3 = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.Experience);
			if (!numberPropById3.HasValue)
			{
				return 0;
			}
			return numberPropById3.Value;
		}
		case 2:
		{
			int? numberPropById2 = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.MoneyGold);
			if (!numberPropById2.HasValue)
			{
				return 0;
			}
			return numberPropById2.Value;
		}
		case 3:
		{
			int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.MoneyDiamond);
			if (!numberPropById.HasValue)
			{
				return 0;
			}
			return numberPropById.Value;
		}
		default:
			return InventoryModel.Instance.GetItemCountByConfigId(id);
		}
	}

	public static string FormatTime(int seconds)
	{
		int num = seconds / 86400;
		int num2 = seconds % 86400 / 3600;
		int num3 = seconds % 3600 / 60;
		int num4 = seconds % 60;
		if (num > 0)
		{
			return StringUtils.Format(TextConfig.Instance.GetTextById("ShopTimeStr1"), new string[2]
			{
				num.ToString(),
				num2.ToString()
			});
		}
		if (num2 > 0)
		{
			return StringUtils.Format(TextConfig.Instance.GetTextById("ShopTimeStr2"), new string[2]
			{
				num2.ToString(),
				num3.ToString()
			});
		}
		if (num3 > 0)
		{
			return StringUtils.Format(TextConfig.Instance.GetTextById("ShopTimeStr3"), new string[1] { num3.ToString() });
		}
		return StringUtils.Format(TextConfig.Instance.GetTextById("ShopTimeStr4"), new string[1] { num4.ToString() });
	}
}

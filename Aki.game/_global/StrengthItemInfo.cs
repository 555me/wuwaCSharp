public class StrengthItemInfo
{
	public EStrengthItemType ItemType;

	public StrengthItemConfig Config;

	public bool Enable;

	public bool Visible;

	public StrengthItemBase? StrengthItem;

	public StrengthItemInfo(EStrengthItemType itemType, StrengthItemConfig config)
	{
		ItemType = itemType;
		Config = config;
	}
}

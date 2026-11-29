using System.Collections.Generic;

public class ItemViewDefine
{
	public interface IDestroyPreviewData
	{
		List<TItem> OriginList { get; set; }

		List<TItem> ResultList { get; set; }
	}

	public class DestroyPreviewData : IDestroyPreviewData
	{
		public List<TItem> OriginList { get; set; }

		public List<TItem> ResultList { get; set; }
	}

	public enum EItemOperationMode
	{
		Normal,
		Destruction
	}

	public enum EDestroyViewMode
	{
		Default,
		Disabled,
		Multiple
	}

	public enum ETipsButtonType
	{
		Use,
		RouletteEquip,
		WeaponCultivate,
		VisionCultivate,
		FragmentMemory,
		EquipBuffItem,
		QuestReview,
		ChineseZither
	}

	public const int REFRESH_CD_INTERVAL = 500;

	public const int MAX_DESTROY_MODE_COUNT = 100;
}

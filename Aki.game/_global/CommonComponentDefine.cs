public class CommonComponentDefine
{
	public enum ECommonTipsType
	{
		Weapon = 2,
		Phantom = 9
	}

	public enum ECommonTipsHighType
	{
		WeaponType,
		PhantomType
	}

	public enum ENurturePropType
	{
		Weapon = 2,
		WeaponMaterial = 4
	}

	public enum ENurturePropUseType
	{
		UseItemId,
		UseIncId
	}

	public class TipsAttributeData
	{
		public int Id;

		public double Value;

		public bool IsRatio;

		public TipsAttributeData(int id, double value, bool isRatio)
		{
			Id = id;
			Value = value;
			IsRatio = isRatio;
		}
	}

	public class NurturePropItemData
	{
		public int Id;

		public int Count;

		public ENurturePropType ItemType = ENurturePropType.Weapon;

		public string BottomText = "";

		public string TopText = "";

		public int RoleId;

		public bool IsSingle;

		public int? HoleId;
	}

	public enum EAttributeType
	{
		NormalType,
		PhantomType,
		VisionLevelUp,
		VisionSlotLevelUp,
		VisionSlot
	}

	public const int WEAPON_ITEMTYPE = 2;

	public const int WEAPONMATERIAL_ITEMTYPE = 4;

	public const float UNPHANTOMTYPEALPHA = 0.5f;

	public const int PHANTOMTYPEALPHA = 1;

	public const int MINLEVEL = 5;

	public const int RATIO = 2;

	public const int FIXED = 1;
}

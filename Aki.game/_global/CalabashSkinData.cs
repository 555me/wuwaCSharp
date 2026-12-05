using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin;

public class CalabashSkinData
{
	public int SkinId { get; }

	public bool IsEmptyData => SkinId == 0;

	public int? QualityId
	{
		get
		{
			if (IsEmptyData)
			{
				return null;
			}
			return InventoryConfig.Instance.GetItemConfigData(SkinId)?.QualityId;
		}
	}

	public int SortIndex
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			if (IsEmptyData)
			{
				return 0;
			}
			CalabashSkin calabashSkinConfig = SkinConfig.Instance.GetCalabashSkinConfig(SkinId);
			return calabashSkinConfig.SortIndex;
		}
	}

	public string Name
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (IsEmptyData)
			{
				return SkinConfig.Instance.GetDefaultCalabashSkinName();
			}
			CalabashSkin calabashSkinConfig = SkinConfig.Instance.GetCalabashSkinConfig(SkinId);
			return calabashSkinConfig.Name;
		}
	}

	public string Description
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (IsEmptyData)
			{
				return SkinConfig.Instance.GetDefaultCalabashSkinDescription();
			}
			CalabashSkin calabashSkinConfig = SkinConfig.Instance.GetCalabashSkinConfig(SkinId);
			return calabashSkinConfig.BgDescription;
		}
	}

	public bool IsNew
	{
		get
		{
			if (IsEmptyData)
			{
				return false;
			}
			return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.CalabashSkinRedDot, SkinId);
		}
	}

	public CalabashSkinData(int skinId)
	{
		SkinId = skinId;
	}

	public bool GetIsLock()
	{
		if (IsEmptyData)
		{
			return false;
		}
		return InventoryModel.Instance.GetItemCountByConfigId(SkinId) <= 0;
	}

	public bool IsCurrentEquipSkinId()
	{
		int currentEquipSkinId = CalabashSkinModel.Instance.GetCurrentEquipSkinId();
		return SkinId == currentEquipSkinId;
	}
}

using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin;

public class FlySkinData
{
	public readonly int ItemId;

	private readonly FlySkinConfig FlySkinConfig;

	private bool IsLock = true;

	public FlySkinData(int itemId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ItemId = itemId;
		FlySkinConfig = SkinConfig.Instance.GetFlySkinConfig(ItemId).Value;
	}

	public ItemConfig? GetItemConfig()
	{
		return InventoryConfig.Instance.GetItemConfigData(ItemId);
	}

	public int GetItemId()
	{
		return ItemId;
	}

	public string GetName()
	{
		return GetItemConfig().Name;
	}

	public string GetDesc()
	{
		return GetItemConfig().BgDescription;
	}

	public int GetQuality()
	{
		return GetItemConfig().QualityId;
	}

	public bool IsLocked()
	{
		return IsLock;
	}

	public void UnlockSkin()
	{
		IsLock = false;
	}

	public int GetItemCount()
	{
		return (!IsLocked()) ? 1 : 0;
	}

	public FlySkinConfig GetFlySkinConfig()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return FlySkinConfig;
	}

	public int GetUiMeshId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlySkinConfig flySkinConfig = FlySkinConfig;
		return flySkinConfig.ModelId;
	}

	public string GetTitleName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlySkinConfig flySkinConfig = GetFlySkinConfig();
		return flySkinConfig.Name;
	}

	public string GetSubTitle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlySkinConfig flySkinConfig = GetFlySkinConfig();
		return flySkinConfig.TypeDescription;
	}

	public int GetSkinGrade()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlySkinConfig flySkinConfig = GetFlySkinConfig();
		return flySkinConfig.SkinGrade;
	}

	public string GetPreviewTextureInPayShop()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlySkinConfig flySkinConfig = GetFlySkinConfig();
		return flySkinConfig.PreviewTextureInPayShop;
	}

	public string GetPreviewTextureInBuyView()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlySkinConfig flySkinConfig = GetFlySkinConfig();
		return flySkinConfig.PreviewTextureInBuyView;
	}

	public string GetPreviewTextureInPop()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlySkinConfig flySkinConfig = GetFlySkinConfig();
		return flySkinConfig.PreviewTextureInPop;
	}

	public string GetBuyPreviewQualityBgPath()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		QualityInfo value = ConfigQualityInfoById.GetConfig(GetQuality(), true).Value;
		return value.RoleSkinQualityBg;
	}

	public string GetObtainFrameColor1()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlySkinConfig flySkinConfig = GetFlySkinConfig();
		return flySkinConfig.SkinObtainColor1;
	}

	public string GetObtainFrameColor2()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlySkinConfig flySkinConfig = GetFlySkinConfig();
		return flySkinConfig.SkinObtainColor2;
	}

	public string GetTextureInSkinObtainView()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlySkinConfig flySkinConfig = GetFlySkinConfig();
		return flySkinConfig.SkinObtainImage;
	}

	public bool GetHasNewFlag()
	{
		return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RoleSkinRedDot, GetItemId());
	}
}

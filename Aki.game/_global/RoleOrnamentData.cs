using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;

public class RoleOrnamentData
{
	private readonly int Id;

	public RoleOrnamentData(int id)
	{
		Id = id;
	}

	public Ornament GetOrnamentConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return RoleConfig.Instance.GetOrnamentConfig(Id).Value;
	}

	public ItemConfig GetItemConfig()
	{
		return InventoryConfig.Instance.GetItemConfigData(Id);
	}

	public int GetId()
	{
		return Id;
	}

	public int[] GetRoleSkinIds()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Ornament ornamentConfig = GetOrnamentConfig();
		return NoLinq.ToArray<int>(ornamentConfig.RoleSkinIdsIter());
	}

	public int GetGroupId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Ornament ornamentConfig = GetOrnamentConfig();
		return ornamentConfig.OrGroupId;
	}

	public string GetName()
	{
		return GetItemConfig().Name;
	}

	public string GetTitleName()
	{
		return GetName();
	}

	public string GetTypeDescription()
	{
		return GetItemConfig().TypeDescription;
	}

	public string GetSubTitle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Ornament ornamentConfig = GetOrnamentConfig();
		return ornamentConfig.ShopPreviewSubTitle;
	}

	public string GetBgDescription()
	{
		return GetItemConfig().BgDescription ?? "";
	}

	public int GetQuality()
	{
		return GetItemConfig().QualityId;
	}

	public bool IsOwn()
	{
		return RoleOrnamentModel.Instance.IsOwnOrnament(Id);
	}

	public int GetSortIndex()
	{
		return GetItemConfig().SortIndex;
	}

	public string GetBuyPreviewQualityBgPath()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		QualityInfo value = ConfigQualityInfoById.GetConfig(GetQuality(), true).Value;
		return value.RoleSkinQualityBg;
	}

	public string GetPreviewTextureInBuyView()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Ornament ornamentConfig = GetOrnamentConfig();
		return ornamentConfig.PreviewTextureInBuyView;
	}

	public string GetPreviewTextureInPayShop()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Ornament ornamentConfig = GetOrnamentConfig();
		return ornamentConfig.PreviewTextureInPayShop;
	}

	public string GetPreviewTextureInPop()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Ornament ornamentConfig = GetOrnamentConfig();
		return ornamentConfig.PopPreviewTexture;
	}
}

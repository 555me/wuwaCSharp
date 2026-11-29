using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPickRoleViewModel
{
	private class TotalTopUpPickRoleRewardItemData : ITotalTopUpPickRoleRewardItemData
	{
		public int Index { get; set; }

		public int ItemId { get; set; }

		public int ItemCount { get; set; }

		public int RoleId { get; set; }

		public int RoleChain { get; set; }

		public bool RoleOwned { get; set; }

		public bool CanClaim { get; set; }
	}

	private TotalTopUpRewardData? RewardData;

	private readonly Dictionary<int, ItemConfig> ItemConfigDataMap = new Dictionary<int, ItemConfig>();

	private int GiftBagItemId;

	public readonly List<ITotalTopUpPickRoleRewardItemData> ItemDataList = new List<ITotalTopUpPickRoleRewardItemData>();

	public int SelectedIndex = -1;

	public bool CanClaim;

	public bool IsRole;

	public int CurrentRoleId;

	public bool CurrentRoleOwned;

	public int CurrentRoleChainNum;

	public bool CurrentIsFullChain;

	public int CurrentItemId;

	public int CurrentItemCount;

	public string CurrentRoleBackgroundPath = "";

	public ItemConfig? CurrentSelectItemConfigData;

	public int FirstCanClaimIndex = -1;

	private Action<int, int>? ClaimHandler;

	private bool IsLoadedFromActivity;

	private const int FULL_CHAIN = 6;

	public bool IsFromActivity => IsLoadedFromActivity;

	public void LoadFromActivityData(TotalTopUpData actData, int rewardIndex)
	{
		IsLoadedFromActivity = true;
		RewardData = actData.RewardDataList[rewardIndex];
		TotalTopUpRewardData totalTopUpRewardData = actData.RewardDataList[rewardIndex];
		if (totalTopUpRewardData == null || totalTopUpRewardData.TotalTopUpRolePackageData == null)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("RewardIndex", rewardIndex);
			buffer[1] = ("PackageData", (totalTopUpRewardData != null && totalTopUpRewardData.TotalTopUpRolePackageData != null) ? "exist" : "null");
			TotalTopUpUtil.Error("加载角色选择数据失败，奖励数据不存在", buffer);
		}
		else
		{
			TotalTopUpRolePackageData totalTopUpRolePackageData = totalTopUpRewardData.TotalTopUpRolePackageData;
			LoadContentDataFromGiftPackageData(totalTopUpRolePackageData);
			ClaimHandler = ClaimInActivity;
		}
	}

	public void LoadFromGiftPackageInBag(TotalTopUpRolePackageData packageData)
	{
		IsLoadedFromActivity = false;
		LoadContentDataFromGiftPackageData(packageData);
		ClaimHandler = ClaimInBag;
	}

	private void LoadContentDataFromGiftPackageData(TotalTopUpRolePackageData packageData)
	{
		ItemConfigDataMap.Clear();
		GiftBagItemId = packageData.GiftBagItemId;
		ItemDataList.Clear();
		foreach (int role in packageData.RoleList)
		{
			int roleChainNum = GetRoleChainNum(role);
			bool roleOwned = GetRoleOwned(role);
			TotalTopUpPickRoleRewardItemData item = new TotalTopUpPickRoleRewardItemData
			{
				Index = ItemDataList.Count,
				ItemCount = 1,
				ItemId = 0,
				RoleId = role,
				RoleChain = roleChainNum,
				RoleOwned = roleOwned,
				CanClaim = (roleChainNum < 6)
			};
			ItemDataList.Add(item);
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(role);
			if (itemConfigData != null)
			{
				ItemConfigDataMap[role] = itemConfigData;
			}
		}
		TotalTopUpPickRoleRewardItemData item2 = new TotalTopUpPickRoleRewardItemData
		{
			Index = ItemDataList.Count,
			ItemId = packageData.ItemId,
			ItemCount = packageData.ItemCount,
			RoleId = 0,
			RoleChain = 0,
			RoleOwned = false,
			CanClaim = true
		};
		ItemDataList.Add(item2);
		ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(packageData.ItemId);
		if (itemConfigData2 != null)
		{
			ItemConfigDataMap[packageData.ItemId] = itemConfigData2;
		}
		FirstCanClaimIndex = -1;
		for (int i = 0; i < ItemDataList.Count; i++)
		{
			if (ItemDataList[i].CanClaim)
			{
				FirstCanClaimIndex = i;
				break;
			}
		}
	}

	public void SelectItem(int index)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		SelectedIndex = index;
		ITotalTopUpPickRoleRewardItemData totalTopUpPickRoleRewardItemData = ItemDataList[index];
		IsRole = totalTopUpPickRoleRewardItemData.RoleId > 0;
		CurrentRoleId = totalTopUpPickRoleRewardItemData.RoleId;
		CurrentRoleChainNum = totalTopUpPickRoleRewardItemData.RoleChain;
		CurrentIsFullChain = CurrentRoleChainNum >= 6;
		CurrentRoleOwned = totalTopUpPickRoleRewardItemData.RoleOwned;
		CurrentItemId = totalTopUpPickRoleRewardItemData.ItemId;
		CurrentItemCount = totalTopUpPickRoleRewardItemData.ItemCount;
		CanClaim = totalTopUpPickRoleRewardItemData.CanClaim;
		int num = ((totalTopUpPickRoleRewardItemData.RoleId > 0) ? totalTopUpPickRoleRewardItemData.RoleId : totalTopUpPickRoleRewardItemData.ItemId);
		CurrentSelectItemConfigData = ItemConfigDataMap.GetValueOrDefault(num);
		TotalTopUpConfig instance = TotalTopUpConfig.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			Nullable roleViewConfigByRoleIdOrItemId = instance.GetRoleViewConfigByRoleIdOrItemId(num);
			if (!roleViewConfigByRoleIdOrItemId.HasValue)
			{
				obj = null;
			}
			else
			{
				TotalTopUpRoleViewConfig valueOrDefault = roleViewConfigByRoleIdOrItemId.GetValueOrDefault();
				obj = valueOrDefault.RoleBackgroundPath;
			}
		}
		if (obj == null)
		{
			obj = "";
		}
		CurrentRoleBackgroundPath = (string)obj;
	}

	public void Claim(Action callback)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (!CanClaim)
		{
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TotalTopUpClaimRoleConfirm);
		ITotalTopUpPickRoleRewardItemData totalTopUpPickRoleRewardItemData = ItemDataList[SelectedIndex];
		int selectId = ((totalTopUpPickRoleRewardItemData.RoleId > 0) ? totalTopUpPickRoleRewardItemData.RoleId : totalTopUpPickRoleRewardItemData.ItemId);
		int rewardId = RewardData?.Id ?? 0;
		string text = null;
		if (totalTopUpPickRoleRewardItemData.RoleId > 0)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(totalTopUpPickRoleRewardItemData.RoleId);
			object obj;
			if (!roleConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			text = (string)obj;
		}
		else
		{
			text = InventoryConfig.Instance.GetItemConfigData(totalTopUpPickRoleRewardItemData.ItemId)?.Name;
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(text ?? string.Empty, (string)null);
		confirmBoxDataNew.SetTextArgs(localTextNew);
		confirmBoxDataNew.FunctionMap[2] = ConfirmFunction;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void ConfirmFunction()
		{
			ClaimHandler?.Invoke(rewardId, selectId);
			callback();
		}
	}

	private void ClaimInActivity(int rewardId, int selectId)
	{
		TotalTopUpController.Instance.RequestClaim(rewardId, selectId);
	}

	private void ClaimInBag(int rewardId, int selectId)
	{
		InventoryGiftController.Instance.SendItemGiftUseRequest(GiftBagItemId, 1, new int[1] { selectId });
	}

	private int GetRoleChainNum(int roleId)
	{
		RoleModel instance = RoleModel.Instance;
		if (!instance.IsRoleOwned(roleId))
		{
			return 0;
		}
		if (instance.GetRoleInstanceById(roleId) == null)
		{
			return 0;
		}
		int roleLeftResonantCountWithInventoryItem = RoleModel.Instance.GetRoleLeftResonantCountWithInventoryItem(roleId);
		return RoleResonanceConfig.Instance.GetResonanceMaxLevel() - roleLeftResonantCountWithInventoryItem;
	}

	private bool GetRoleOwned(int roleId)
	{
		return RoleModel.Instance.IsRoleOwned(roleId);
	}

	public void PreviewAllRoles()
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentRoleId <= 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (ITotalTopUpPickRoleRewardItemData itemData in ItemDataList)
		{
			if (itemData.RoleId > 0)
			{
				list.Add(itemData.RoleId);
			}
		}
		if (list.Count == 0)
		{
			TotalTopUpUtil.Error("[PreviewAllRoles]预览角色失败，未找到角色数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int selectRoleId = 0;
		List<int> list2 = new List<int>();
		foreach (int item in list)
		{
			Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(item);
			if (!gachaTextureInfo.HasValue)
			{
				TotalTopUpUtil.Error("[PreviewAllRoles]预览角色失败，找不到角色Trial配置", ("RoleId", (object)item));
				continue;
			}
			GachaTextureInfo value;
			if (item == CurrentRoleId)
			{
				value = gachaTextureInfo.Value;
				selectRoleId = value.TrialId;
			}
			value = gachaTextureInfo.Value;
			list2.Add(value.TrialId);
		}
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, selectRoleId, list2);
	}
}

using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class RewardItemToggle : GridProxyAbstract<MapRogueRewardItemData>
{
	protected MapRogueRewardItemData Data;

	protected UUIExtendToggle? Toggle;

	public bool IsAllSelect;

	public Action<bool, MapRogueRewardItemData>? OnExtendToggleClicked;

	public Func<bool, MapRogueRewardItemData, bool>? OnCanExecuteChangeFunc;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(0);
		((UUISelectableComponent)Toggle).SetSelfInteractive(!IsAllSelect);
		Toggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			((FScriptDelegate)toggle.CanExecuteChange).Unbind();
		}
		Toggle = null;
	}

	public override void Refresh(MapRogueRewardItemData rewardData, bool isSelected, int gridIndex)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		Data = rewardData;
		UUITexture texture = GetTexture(7);
		UUITexture texture2 = GetTexture(1);
		UUIText text = GetText(2);
		UUIText text2 = GetText(5);
		int num = 1;
		if (rewardData.IsRole)
		{
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(rewardData.ConfigId);
			if (roleDataById == null)
			{
				return;
			}
			int roleSkinId = roleDataById.GetRoleSkinId();
			Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId);
			((UUIItem)texture2).SetUIActive(false);
			RoleSkin value = roleSkinConfig.Value;
			SetTextureShowUntilLoaded(value.FormationRoleCard, texture);
			text.SetText(roleDataById.GetName(), true);
			LguiUtil.Instance.SetLocalTextNew(text2, "RogueRes_AddRole_Desc", new _003C_003Ez__ReadOnlySingleElementList<object>(roleDataById.GetName()));
			RoleQualityInfo qualityConfig = roleDataById.GetQualityConfig();
			num = qualityConfig.Id;
		}
		else
		{
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(rewardData.ConfigId);
			if (itemConfigData == null)
			{
				return;
			}
			SetItemIcon(texture2, rewardData.ConfigId);
			((UUIItem)texture2).SetUIActive(true);
			((UUIItem)texture).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(text, itemConfigData.Name);
			LguiUtil.Instance.SetLocalTextNew(text2, itemConfigData.AttributesDescription);
			num = itemConfigData.QualityId;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "RogueRes_AccuracyNumShow", new _003C_003Ez__ReadOnlySingleElementList<object>(rewardData.Count));
		string resourceId = $"T_RogueItemQualityBg{num}";
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureShowUntilLoaded(resourcePath, GetTexture(4));
		SetItemDone(rewardData.IsSelect);
	}

	public void SetToggleState(bool bSelectOn, bool bFireEvent = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bSelectOn ? 1 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, bFireEvent, false, false);
	}

	public void SetItemDone(bool bDone)
	{
		((UUIItem)GetText(6)).SetUIActive(!bDone);
		GetItem(3).SetUIActive(bDone);
	}

	private bool CanExecuteChange()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (OnCanExecuteChangeFunc != null)
		{
			Func<bool, MapRogueRewardItemData, bool>? onCanExecuteChangeFunc = OnCanExecuteChangeFunc;
			UUIExtendToggle? toggle = Toggle;
			return onCanExecuteChangeFunc(toggle != null && (int)toggle.GetToggleState() == 1, Data);
		}
		return true;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		OnExtendToggleClicked?.Invoke((int)state == 1, Data);
	}

	public override object GetKey(MapRogueRewardItemData data, int displayIndex)
	{
		return Data.Index;
	}
}

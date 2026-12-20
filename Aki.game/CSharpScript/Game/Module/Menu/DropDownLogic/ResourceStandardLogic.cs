using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.DropDownLogic;

public class ResourceStandardLogic : DropDownLogicBase
{
	public override IReadOnlyList<object> GetDropDownDataList()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		List<ResourceStandardDropDownData> list = new List<ResourceStandardDropDownData>();
		Nullable menuConfigByFunctionId = MenuBaseConfig.Instance.GetMenuConfigByFunctionId(20070);
		if (!menuConfigByFunctionId.HasValue)
		{
			return list;
		}
		MenuConfig value = menuConfigByFunctionId.Value;
		string[] array = value.OptionsName();
		for (int i = 0; i < array.Length; i++)
		{
			string textId = array[i];
			list.Add(new ResourceStandardDropDownData(i, textId));
		}
		return list;
	}

	public override TableTextArgNew GetDataTextId(object data, MenuData menuData)
	{
		ResourceStandardDropDownData resourceStandardDropDownData = (ResourceStandardDropDownData)data;
		IReadOnlyList<string> optionsNameList = menuData.OptionsNameList;
		int index = resourceStandardDropDownData.Index;
		return new TableTextArgNew((index >= 0 && index < optionsNameList.Count) ? optionsNameList[index] : resourceStandardDropDownData.TextId);
	}

	public override void TriggerSelectChange(object data, MenuData menuData)
	{
	}

	public override bool CanSelectChange(int curIndex, int newIndex, MenuData menuData)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (curIndex == newIndex)
		{
			return false;
		}
		if (curIndex == -1)
		{
			return true;
		}
		IReadOnlyList<ETier> supportedResourceQualityTiers = HotFixManager.GetSupportedResourceQualityTiers();
		if (newIndex < 0 || newIndex >= supportedResourceQualityTiers.Count)
		{
			return false;
		}
		ETier targetTier = supportedResourceQualityTiers[newIndex];
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ResourceStandardChangeConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			ETier localResourceQualityTier = HotFixManager.GetLocalResourceQualityTier();
			HotFixManager.SetTargetResourceQualityTier(targetTier);
			HotFixManager.MobilePreDownloadApplyTierChangeHandler?.Invoke(localResourceQualityTier, targetTier);
			ReConnectController.Instance.Logout(ELogoutReason.ChangePackTier);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return false;
	}

	public override int GetDefaultIndex(MenuData menuData)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ETier val = (ETier)MenuController.Instance.GetTargetConfig(menuData.FunctionId);
		int num = ListExtensions.IndexOf<ETier>(HotFixManager.GetSupportedResourceQualityTiers(), val);
		if (num < 0)
		{
			return 0;
		}
		return num;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GachaSelectionItem : GridProxyAbstract<GachaPoolData>
{
	private enum EComponent
	{
		Toggle,
		MainTexture,
		ElementItem,
		ElementTexture,
		StarLayout,
		PoolTitleText,
		LeftTimeText,
		CardNameText,
		PreviewBtn,
		CurrentItem
	}

	private SimpleGenericLayout? StarLayout;

	private GachaPoolData? Data;

	private TimerHandle? TimerHandle;

	private Nullable PoolConfig;

	private bool IsRole;

	public Action<int>? ToggleCallBack;

	public Func<int, bool>? CanToggleChange;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnPreviewBtnClick));
		num++;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	private void OnToggleClick(EToggleState toggleState)
	{
		ToggleCallBack?.Invoke(GridIndex);
	}

	private void OnPreviewBtnClick()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		GachaViewInfo value = PoolConfig.Value;
		int itemId = value.ShowIdList()[0];
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(itemId);
		GachaTextureInfo value2;
		if (IsRole)
		{
			List<int> list = new List<int>();
			value2 = gachaTextureInfo.Value;
			list.Add(value2.TrialId);
			List<int> roleIdList = list;
			RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, 0, roleIdList);
			return;
		}
		WeaponTrialData weaponTrialData = new WeaponTrialData();
		value2 = gachaTextureInfo.Value;
		weaponTrialData.SetTrialId(value2.TrialId);
		WeaponPreviewViewParam weaponPreviewViewParam = new WeaponPreviewViewParam();
		WeaponDataBase[] weaponDataList = new WeaponTrialData[1] { weaponTrialData };
		weaponPreviewViewParam.WeaponDataList = weaponDataList;
		weaponPreviewViewParam.SelectedIndex = 0;
		WeaponPreviewViewParam param = weaponPreviewViewParam;
		UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
	}

	protected override void OnStart()
	{
		StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)GetHorizontalLayout(4));
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => CanToggleChange == null || CanToggleChange(GridIndex)));
		}
	}

	public override void Refresh(GachaPoolData data, bool isSelected, int gridIndex)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		ProtoGachaInfo gachaInfo = data.GachaInfo;
		int id = data.PoolInfo.Id;
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(gachaInfo.UsePoolId == id);
		}
		GachaViewInfo value = GachaConfig.Instance.GetGachaViewInfo(id).Value;
		PoolConfig = value;
		int type = value.Type;
		IsRole = GachaModel.Instance.IsRolePool((GachaDefine.EGachaViewType)type);
		int itemId = value.ShowIdList()[0];
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(itemId);
		GachaTextureInfo value2 = gachaTextureInfo.Value;
		SetTextureByPath(value2.GachaResultViewTexture, GetTexture(1));
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(data.GachaInfo.GetPoolInfo(id).Title, true);
		}
		RefreshLeftTime(0f);
		if (IsRole)
		{
			HandleRole();
		}
		else
		{
			HandleWeapon();
		}
		if (isSelected)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void HandleRole()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		GachaViewInfo value = PoolConfig.Value;
		int itemId = value.ShowIdList()[0];
		Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(itemId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(7);
		RoleInfo value2 = roleInfoById.Value;
		instance.SetLocalTextNew(text, value2.Name);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		GachaConfig instance2 = GachaConfig.Instance;
		value2 = roleInfoById.Value;
		string gachaElementTexturePath = instance2.GetGachaElementTexturePath(value2.ElementId);
		UUITexture? texture = GetTexture(3);
		value2 = roleInfoById.Value;
		SetElementIcon(gachaElementTexturePath, texture, value2.ElementId);
		value2 = roleInfoById.Value;
		int qualityId = value2.QualityId;
		StarLayout?.RebuildLayout(qualityId);
	}

	private void HandleWeapon()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		GachaViewInfo value = PoolConfig.Value;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		int configId = value.ShowIdList()[0];
		Nullable weaponItemConfig = InventoryConfig.Instance.GetWeaponItemConfig(configId);
		if (weaponItemConfig.HasValue)
		{
			GachaConfig instance = GachaConfig.Instance;
			WeaponConf value2 = weaponItemConfig.Value;
			Nullable gachaWeaponTransformConfig = instance.GetGachaWeaponTransformConfig(value2.WeaponType);
			FVector uIItemScale = new FVector(0.6f, 0.6f, 0.6f);
			((UUIItem)GetTexture(3)).SetUIItemScale(uIItemScale);
			GachaWeaponTransform value3 = gachaWeaponTransformConfig.Value;
			SetTextureByPath(value3.WeaponTypeTexture, GetTexture(3));
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(7);
			value2 = weaponItemConfig.Value;
			instance2.SetLocalTextNew(text, value2.WeaponName);
			value2 = weaponItemConfig.Value;
			int qualityId = value2.QualityId;
			StarLayout?.RebuildLayout(qualityId);
		}
	}

	public void RefreshLeftTime(float delta)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		if (TimerHandle != null)
		{
			TimerSystem.RealTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
		UUIText text = GetText(6);
		ProtoGachaInfo gachaInfo = Data.GachaInfo;
		int id = Data.PoolInfo.Id;
		double poolEndTimeByPoolId = gachaInfo.GetPoolEndTimeByPoolId(id);
		if (poolEndTimeByPoolId == 0.0)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = poolEndTimeByPoolId - serverTime;
		if (num <= 0.0)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat(num);
		text.SetText(remainTimeDataFormat.CountDownText, true);
		double remainingTime = remainTimeDataFormat.RemainingTime;
		if (remainingTime > 0.0)
		{
			double num2 = remainingTime;
			TimerHandle = TimerSystem.RealTimeInstance.Delay((TTimerAction)RefreshLeftTime, (float)(num2 * 1000.0), (Stat)null, (string)null, false, 1f);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerHandle != null)
		{
			TimerSystem.RealTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}
}

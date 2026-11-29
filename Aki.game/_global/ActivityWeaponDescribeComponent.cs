using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityWeaponDescribeComponent : UiPanelBase
{
	private class EComponent
	{
		public const int NameText = 0;

		public const int UpItem = 1;

		public const int StarLayout = 2;

		public const int WeaponIconTexture = 3;

		public const int WeaponBgSprite = 4;

		public const int WeaponIconSprite = 5;

		public const int LookButton = 6;
	}

	private Action? ButtonFunction;

	private SimpleGenericLayout? StarLayout;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(LookButtonClicked));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)GetHorizontalLayout(2));
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		SetLookButtonVisible(bVisible: false);
	}

	public void Refresh(int weaponId, bool isUp = false)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(weaponId);
		if (weaponConfigByItemId.HasValue)
		{
			UUIText? text = GetText(0);
			WeaponConf value = weaponConfigByItemId.Value;
			text.ShowTextNew(value.WeaponName);
			GetItem(1).SetUIActive(isUp);
			value = weaponConfigByItemId.Value;
			UpdateWeaponIcon(value.WeaponType);
			value = weaponConfigByItemId.Value;
			UpdateQuality(value.QualityId);
		}
	}

	private void UpdateQuality(int quality)
	{
		StarLayout.RebuildLayout(quality);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath($"SP_WeaponAttributeQualityBg{quality}");
		if (!string.IsNullOrEmpty(resourcePath))
		{
			SetSpriteByPath(resourcePath, GetSprite(4), setSize: false);
		}
	}

	private void UpdateWeaponIcon(int weaponType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (Mapping weaponConf in MappingConfig.Instance.GetWeaponConfList())
		{
			Mapping current = weaponConf;
			if (weaponType == current.Value)
			{
				SetSpriteByPath(current.Icon, GetSprite(5), setSize: false);
				break;
			}
		}
	}

	private void LookButtonClicked()
	{
		ButtonFunction?.Invoke();
	}

	public void BindButtonFunction(Action func)
	{
		ButtonFunction = func;
	}

	public void SetLookButtonVisible(bool bVisible)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(bVisible);
		}
	}

	public void BindWeaponPreviewFunction(int[] previewWeaponIdList, int selectedIndex = 0)
	{
		Action func = () =>
		{
			if (previewWeaponIdList.Length != 0)
			{
				List<WeaponTrialData> list = new List<WeaponTrialData>();
				int[] array = previewWeaponIdList;
				foreach (int trialId in array)
				{
					WeaponTrialData weaponTrialData = new WeaponTrialData();
					weaponTrialData.SetTrialId(trialId);
					list.Add(weaponTrialData);
				}
				WeaponPreviewViewParam weaponPreviewViewParam = new WeaponPreviewViewParam();
				WeaponDataBase[] weaponDataList = list.ToArray();
				weaponPreviewViewParam.WeaponDataList = weaponDataList;
				weaponPreviewViewParam.SelectedIndex = selectedIndex;
				WeaponPreviewViewParam param = weaponPreviewViewParam;
				UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
			}
		};
		BindButtonFunction(func);
	}
}

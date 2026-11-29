using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews.EyeProtect;

public class EyeProtectItem : GridProxyAbstract<EyeProtectItemData>
{
	public class EComponent
	{
		public const int ItemSelf = 0;

		public const int RedPoint = 1;

		public const int Title = 2;

		public const int SliderLayout = 3;

		public const int Scroll = 4;

		public const int SliderItem = 5;

		public const int Mask = 6;

		public const int Toggle = 7;

		public const int GamePadKey = 8;
	}

	public EyeProtectItemData? Data;

	public Action<int>? SelectCallback;

	public Func<int, bool>? CanExecuteChange;

	public GenericScrollViewNew<EyeProtectSliderItem, EyeProtectSliderData>? ScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(TagToggle)) };
	}

	private void TagToggle(EToggleState toggleState)
	{
		SelectCallback?.Invoke(GridIndex);
	}

	public void SetSelected(bool selected)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(selected ? 1 : 0), false, false, false);
		GetItem(3).SetUIActive(selected);
	}

	public override void Refresh(EyeProtectItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		InitData();
		if (isSelected)
		{
			OnSelected(fireEvent: false);
		}
		else
		{
			OnDeselected(fireEvent: false);
		}
	}

	public void InitData()
	{
		if (Data != null)
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(2), Data.GetModeName());
			if (Data.IsCustom())
			{
				GetItem(6).SetUIActive(false);
				GetItem(8).SetUIActive(true);
			}
			else
			{
				GetItem(6).SetUIActive(true);
				GetItem(8).SetUIActive(false);
			}
			ScrollView = new GenericScrollViewNew<EyeProtectSliderItem, EyeProtectSliderData>(GetScrollViewWithScrollbar(4), CreateSliderItem);
			List<EyeProtectSliderData> sliderDataList = Data.GetViewModel().GetSliderDataList((EModeValue)Data.GetModeValue());
			if (sliderDataList != null)
			{
				ScrollView.RefreshByData(sliderDataList);
			}
			OnApply(GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.EyeProtectionMode));
		}
	}

	private EyeProtectSliderItem CreateSliderItem()
	{
		return new EyeProtectSliderItem();
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(selected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(selected: false);
	}

	public void OnApply(int value)
	{
		GetItem(7).SetUIActive(value == Data?.GetModeValue());
	}
}

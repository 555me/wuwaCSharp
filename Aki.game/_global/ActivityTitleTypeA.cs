using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityTitleTypeA : UiPanelBase
{
	private class EComponents
	{
		public const int Title = 0;

		public const int TextTime = 1;

		public const int BgTexture = 2;

		public const int SubTitle = 3;

		public const int SubTitleIcon = 4;

		public const int TogActPlayType = 5;

		public const int ItemActType = 6;

		public const int SprActType = 7;

		public const int TxtActType = 8;

		public const int ItemPlayType = 9;

		public const int SprPlayType = 10;

		public const int TxtPlayType = 11;

		public const int PnlLimitedTime = 12;
	}

	private ActivityBaseData? ActivityData;

	private int TagId_1;

	private int TagId_2;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SetSubTitleVisible(bVisible: false);
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
	}

	public void SetActivityBaseData(ActivityBaseData? data)
	{
		if (data != null)
		{
			ActivityData = data;
			SetPnlActTypeByConfig();
		}
	}

	private void SetPnlActTypeByConfig()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityData == null)
		{
			return;
		}
		Nullable localConfig = ActivityData.LocalConfig;
		if (!localConfig.HasValue)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(5);
			if (extendToggle != null)
			{
				UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
				if (val != null)
				{
					val.SetUIActive(false);
				}
			}
			return;
		}
		Activity value = localConfig.Value;
		bool flag = value.ShowActTypeIds().Length >= 1;
		value = localConfig.Value;
		bool flag2 = value.ShowActTypeIds().Length >= 2;
		if (!flag)
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(5);
			if (extendToggle2 != null)
			{
				UUIItem val2 = ((ULGUIBehaviour)extendToggle2).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(false);
				}
			}
			return;
		}
		UUIExtendToggle? extendToggle3 = GetExtendToggle(5);
		if (extendToggle3 != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)extendToggle3).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(true);
			}
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		if (flag)
		{
			value = localConfig.Value;
			if (value.ShowActTypeIds()[0] != 0)
			{
				value = localConfig.Value;
				TagId_1 = value.ShowActTypeIds()[0];
				SetActTypeTogByConfig(TagId_1);
			}
		}
		if (flag2)
		{
			value = localConfig.Value;
			if (value.ShowActTypeIds()[1] != 0)
			{
				value = localConfig.Value;
				TagId_2 = value.ShowActTypeIds()[1];
				SetPlayTypeTogBtnByConfig(TagId_2);
			}
		}
	}

	private void SetActTypeTogByConfig(int id)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityTitleTags = ActivityConfig.Instance.GetActivityTitleTags(id);
		if (activityTitleTags.HasValue)
		{
			ActivityTitleTags value = activityTitleTags.Value;
			string togIcon = value.TogIcon;
			SetSpriteByPath(togIcon, GetSprite(7), setSize: false);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(8);
			value = activityTitleTags.Value;
			instance.SetLocalTextNew(text, value.TagName);
		}
	}

	private void SetPlayTypeTogBtnByConfig(int id)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityTitleTags = ActivityConfig.Instance.GetActivityTitleTags(id);
		if (activityTitleTags.HasValue)
		{
			ActivityTitleTags value = activityTitleTags.Value;
			string togIcon = value.TogIcon;
			SetSpriteByPath(togIcon, GetSprite(10), setSize: false);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(11);
			value = activityTitleTags.Value;
			instance.SetLocalTextNew(text, value.TagName);
		}
	}

	private void OnClickToggle(EToggleState _)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityTagInfoHelpView, new int[2] { TagId_1, TagId_2 });
	}

	public void SetTitleByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}

	public void SetTitleByText(string text)
	{
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetTimeTextByText(string text)
	{
		UUIText text2 = GetText(1);
		if (text2 == null)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "[活动][DEBUG] SetTimeTextByText.Text不存在", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			text2.SetText(text, true);
		}
	}

	public void SetTimeTextVisible(bool bVisible)
	{
		if (GetText(1) == null)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "[活动][DEBUG] SetTimeTextVisible.Text不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	public void SetTimeTextByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetBgTextureByPath(string path, Action<bool>? callback = null)
	{
		SetTextureByPath(path, GetTexture(2), null, callback);
	}

	public void SetBgTextureVisible(bool bVisible)
	{
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(bVisible);
		}
	}

	public void SetSubTitleVisible(bool bVisible)
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	public void SetSubTitleByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textId, args);
	}

	public void SetSubTitleByText(string text)
	{
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetSubTitleIconVisible(bool bVisible)
	{
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(bVisible);
		}
	}

	public void SetSubTitleIconByPath(string path, Action<bool>? callback = null)
	{
		SetSpriteByPath(path, GetSprite(4), setSize: true, null, callback);
	}

	public void SetTogActPlayTypeVisible(bool bVisible)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(bVisible);
			}
		}
	}

	public void SetTogActPlayTypeInteractive(bool bInteractive)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(bInteractive);
			extendToggle.SetToggleState((EToggleState)((!bInteractive) ? 2 : 0), false, false, false);
		}
	}
}

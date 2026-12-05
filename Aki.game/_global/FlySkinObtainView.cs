using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FlySkinObtainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		BackBtn,
		TextureSpine,
		TitleText,
		TitleSubText,
		HorizontalLayout,
		RewardItem,
		ConfirmBtn,
		ShareBtn,
		FrameTexture1,
		FrameTexture2,
		TextureImage,
		ItemRewardPanel,
		TextObtainTip
	}

	private FlySkinData? ObtainFlySkinData;

	private List<TItem>? ExtraRewardData;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? ItemLayout;

	private readonly Func<CommonItemSmallItemGrid> InitGridItem = () => new CommonItemSmallItemGrid();

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBackBtn));
		num++;
		span2[num] = (6, new Action(OnClickConfirmBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(4), InitGridItem);
		FlySkinObtainViewData flySkinObtainViewData = OpenParam as FlySkinObtainViewData;
		foreach (RewardItemData obtainFlySkinDatum in flySkinObtainViewData.ObtainFlySkinData)
		{
			FlySkinData flySkinData = FlySkinModel.Instance.GetFlySkinData(obtainFlySkinDatum.ConfigId);
			if (flySkinData != null)
			{
				FlySkinConfig flySkinConfig = flySkinData.GetFlySkinConfig();
				if (flySkinConfig.SkinType == 1)
				{
					ObtainFlySkinData = flySkinData;
					break;
				}
			}
		}
		List<RewardItemData> otherRewardData = flySkinObtainViewData.OtherRewardData;
		if (otherRewardData == null)
		{
			return;
		}
		ExtraRewardData = new List<TItem>();
		foreach (RewardItemData item2 in otherRewardData)
		{
			InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(item2.ConfigId, 0);
			int count = 0;
			if (InventoryConfig.Instance.GetItemDataTypeByConfigId(item2.ConfigId) == InventoryDefine.EItemDataType.VirtualItem)
			{
				count = item2.Count;
			}
			TItem item = new TItem(itemData, count);
			ExtraRewardData.Add(item);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (ObtainFlySkinData != null)
		{
			((UActorComponent)GetSpine(1)).SetActive(false, false);
			UUIButtonComponent? button = GetButton(7);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(2), ObtainFlySkinData.GetTitleName());
			LguiUtil.Instance.SetLocalTextNew(GetText(3), ObtainFlySkinData.GetSubTitle());
			SetTextureByPath(ObtainFlySkinData.GetTextureInSkinObtainView(), GetTexture(10));
			string obtainFrameColor = ObtainFlySkinData.GetObtainFrameColor1();
			((UUIItem)GetTexture(8)).SetColor(FColor.FromHex(obtainFrameColor));
			obtainFrameColor = ObtainFlySkinData.GetObtainFrameColor2();
			((UUIItem)GetTexture(9)).SetColor(FColor.FromHex(obtainFrameColor));
			LguiUtil.Instance.SetLocalTextNew(GetText(12), "ObtainFlySkin");
			RefreshLayout();
		}
	}

	private void RefreshLayout()
	{
		if (ExtraRewardData == null)
		{
			UUIItem? item = GetItem(11);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		List<TItem> extraRewardData = ExtraRewardData;
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(extraRewardData.Count != 0);
		}
		ItemLayout?.RefreshByData(extraRewardData);
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnClickConfirmBtn()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		BlackScreenController.Instance.AddBlackScreenAsync("Start", "OpenRoleSkinView");
		CloseMe((bool _) =>
		{
			int roleId = RoleModel.Instance.GetRoleSystemRoleList()[0];
			SkinController.Instance.SkipToSkinView(roleId, EUiTabViewName.FlySkinTabView, needLoadRole: true, -1, (bool success, int viewId) =>
			{
				BlackScreenController.Instance.RemoveBlackScreen("Close", "OpenRoleSkinView");
			}, ObtainFlySkinData?.GetItemId());
		});
	}
}

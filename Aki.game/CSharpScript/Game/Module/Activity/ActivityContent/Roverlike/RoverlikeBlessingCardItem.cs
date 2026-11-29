using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBlessingCardItem : RoverlikeMultiUseGridProxyAbstract<IRoverlikeBlessingItemData>
{
	private class EComponents
	{
		public const int TexCardBg = 0;

		public const int TxtInfo = 1;

		public const int TexQualityBg = 2;

		public const int SpriteIcon = 3;

		public const int TxtName = 4;

		public const int TxtTips = 5;

		public const int TogItem = 6;

		public const int ItemRepresentative = 7;

		public const int PanelExchange = 8;

		public const int ItemRepresentativeChange = 9;

		public const int ItemUp = 10;

		public const int PanelQualityBlue = 11;

		public const int PanelQualityPurple = 12;

		public const int PanelQualityGold = 13;

		public const int PanelQualityRed = 14;

		public const int ItemHighQualityEffect = 15;

		public const int PanelAttribute = 16;

		public const int PanelRecommend = 17;

		public const int SvInfo = 18;

		public const int ItemArrowUp = 19;

		public const int ItemArrowDown = 20;
	}

	private IRoverlikeBlessingItemData? CurrentData;

	private Action<IRoverlikeBlessingItemData>? OnItemSelect;

	private RoverlikeBlessingRepresentativeItem? RepresentativeItem;

	private RoverlikeBlessingRepresentativeItem? RepresentativeChangeItem;

	private bool HasScrollFirstLateUpdate;

	public void BindOnItemSelect(Action<IRoverlikeBlessingItemData> callback)
	{
		OnItemSelect = callback;
	}

	public UUIItem? GetGuideUiItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action<EToggleState>(OnTogItemStateChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RepresentativeItem = new RoverlikeBlessingRepresentativeItem();
		RepresentativeItem.CreateThenShowByActor(((UActorComponent)GetItem(7)).GetOwner());
		RepresentativeChangeItem = new RoverlikeBlessingRepresentativeItem();
		RepresentativeChangeItem.CreateThenShowByActor(((UActorComponent)GetItem(9)).GetOwner());
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(18);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).OnScrollValueChange.Bind((Action<FVector2D>)((FVector2D _) =>
			{
				RefreshScrollArrow();
			}));
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(18);
		if (scrollViewWithScrollbar2 != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar2).OnLateUpdate.Bind((Action<float>)OnScrollLateUpdate);
		}
		ITermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(1),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.Roverlike
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnBeforeDestroy()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(18);
		if (scrollViewWithScrollbar != null)
		{
			((FScriptDelegate)((UUIScrollViewComponent)scrollViewWithScrollbar).OnScrollValueChange).Unbind();
		}
	}

	public override void Refresh(IRoverlikeBlessingItemData data, bool isSelected, int gridIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		HasScrollFirstLateUpdate = false;
		Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(data.BlessId);
		if (blessConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			RoverRogueBless value = blessConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			value = blessConfig.Value;
			SetSpriteByPath(value.Icon, GetSprite(3), setSize: false);
			RefreshDescMode();
			value = blessConfig.Value;
			bool flag = !StringUtils.IsEmpty(value.AdditionText);
			if (flag)
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(5);
				value = blessConfig.Value;
				string additionText = value.AdditionText;
				value = blessConfig.Value;
				instance2.SetLocalTextNew(text2, additionText, value.AdditionParams());
			}
			GetItem(16).SetUIActive(flag);
			value = blessConfig.Value;
			RefreshQuality(value.Quality);
			int num;
			if (!(data.ShowRecommend ?? true))
			{
				num = 0;
			}
			else
			{
				value = blessConfig.Value;
				num = (value.IsRecommend ? 1 : 0);
			}
			bool uIActive = (byte)num != 0;
			GetItem(17).SetUIActive(uIActive);
			GetItem(10).SetUIActive(data.IsUp == true);
			RoverlikeBlessingRepresentativeItem? representativeItem = RepresentativeItem;
			if (representativeItem != null)
			{
				value = blessConfig.Value;
				representativeItem.Refresh(value.BlessRoleId);
			}
			RefreshChangeSlot(data);
			GetExtendToggle(6).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
			bool flag2 = data.AllowToggleInteract ?? true;
			((UUISelectableComponent)GetExtendToggle(6)).SetSelfInteractive(flag2);
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(18);
			if (scrollViewWithScrollbar != null)
			{
				((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetBubbleUpToParent(flag2);
			}
			RefreshScrollArrow();
		}
	}

	public void RefreshDescMode()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentData != null)
		{
			Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(CurrentData.BlessId);
			if (blessConfig.HasValue)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(1);
				RoverRogueBless value = blessConfig.Value;
				string desc = value.Desc;
				value = blessConfig.Value;
				instance.SetLocalTextNew(text, desc, value.Params());
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(6).SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(6).SetToggleState((EToggleState)0, fireEvent, false, false);
	}

	private void RefreshQuality(int quality)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Nullable qualityConfig = RoverlikeConfig.Instance.GetQualityConfig(quality);
		if (qualityConfig.HasValue)
		{
			UUITexture? texture = GetTexture(0);
			RoverRogueQuality value = qualityConfig.Value;
			((UUIItem)texture).SetColor(FColor.FromHex(value.BlessCardTop));
			UUITexture? texture2 = GetTexture(2);
			value = qualityConfig.Value;
			((UUIItem)texture2).SetColor(FColor.FromHex(value.BlessCardTheme));
		}
		GetItem(11).SetUIActive(quality <= 3);
		GetItem(12).SetUIActive(quality == 4);
		GetItem(13).SetUIActive(quality == 5);
		GetItem(14).SetUIActive(quality == 6);
		GetItem(15).SetUIActive(quality == 6);
	}

	private void RefreshChangeSlot(IRoverlikeBlessingItemData data)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = false;
		if (data.CheckSameSlot == true)
		{
			RoverlikeGainEntry roverlikeGainEntry = RoverlikeModel.Instance.InstanceData?.GetSameSlotIdBless(data.BlessId);
			if (roverlikeGainEntry != null)
			{
				Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(roverlikeGainEntry.ConfigId);
				if (blessConfig.HasValue)
				{
					RoverlikeBlessingRepresentativeItem? representativeChangeItem = RepresentativeChangeItem;
					if (representativeChangeItem != null)
					{
						RoverRogueBless value = blessConfig.Value;
						representativeChangeItem.Refresh(value.BlessRoleId);
					}
					uIActive = true;
				}
			}
		}
		GetItem(8).SetUIActive(uIActive);
	}

	private void OnScrollLateUpdate(float _)
	{
		if (!HasScrollFirstLateUpdate)
		{
			RefreshScrollArrow();
			HasScrollFirstLateUpdate = true;
		}
	}

	private void RefreshScrollArrow()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(18);
		UUIText text = GetText(1);
		if (scrollViewWithScrollbar == null || text == null)
		{
			GetItem(19).SetUIActive(false);
			GetItem(20).SetUIActive(false);
			return;
		}
		EOutOfBoundsType val = (EOutOfBoundsType)3;
		EOutOfBoundsType val2 = (EOutOfBoundsType)3;
		scrollViewWithScrollbar.GetOutOfBottomBoundsType((UUIItem)(object)text, ref val, ref val2, 0f);
		EOutOfBoundsType val3 = val;
		GetItem(19).SetUIActive((int)val3 == 1);
		GetItem(20).SetUIActive((int)val3 == 2);
	}

	private void OnTogItemStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && CurrentData != null)
		{
			OnItemSelect?.Invoke(CurrentData);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeReinforcementCardItem : RoverlikeMultiUseGridProxyAbstract<IRoverlikeReinforcementItemData>
{
	private class EComponents
	{
		public const int TogItem = 0;

		public const int TxtName = 1;

		public const int TxtInfo = 2;

		public const int SpriteIcon = 3;

		public const int TxtTips = 4;

		public const int PnlRecommend = 5;

		public const int SvInfo = 6;

		public const int SprArrowUp = 7;

		public const int SprArrowDown = 8;
	}

	private IRoverlikeReinforcementItemData? CurrentData;

	private Action<IRoverlikeReinforcementItemData>? OnItemSelect;

	private bool HasScrollFirstLateUpdate;

	public void BindOnItemSelect(Action<IRoverlikeReinforcementItemData> callback)
	{
		OnItemSelect = callback;
	}

	public UUIItem? GetGuideUiItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnTogItemStateChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(6);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).OnScrollValueChange.Bind((Action<FVector2D>)((FVector2D _) =>
			{
				RefreshScrollArrow();
			}));
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(6);
		if (scrollViewWithScrollbar2 != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar2).OnLateUpdate.Bind((Action<float>)OnScrollLateUpdate);
		}
		ITermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(2),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.Roverlike
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnBeforeCreate()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(6);
		if (scrollViewWithScrollbar != null)
		{
			((FScriptDelegate)((UUIScrollViewComponent)scrollViewWithScrollbar).OnScrollValueChange).Unbind();
		}
	}

	public override void Refresh(IRoverlikeReinforcementItemData data, bool isSelected, int gridIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		HasScrollFirstLateUpdate = false;
		Nullable roleEnhanceConfig = RoverlikeConfig.Instance.GetRoleEnhanceConfig(data.ConfigId);
		if (roleEnhanceConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			RoverRogueRoleEnhance value = roleEnhanceConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			value = roleEnhanceConfig.Value;
			SetSpriteByPath(value.Icon, GetSprite(3), setSize: false);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(2);
			value = roleEnhanceConfig.Value;
			string desc = value.Desc;
			value = roleEnhanceConfig.Value;
			instance2.SetLocalTextNew(text2, desc, value.DescParams());
			value = roleEnhanceConfig.Value;
			bool flag = !StringUtils.IsEmpty(value.AdditionText);
			if (flag)
			{
				LguiUtil instance3 = LguiUtil.Instance;
				UUIText? text3 = GetText(4);
				value = roleEnhanceConfig.Value;
				string additionText = value.AdditionText;
				value = roleEnhanceConfig.Value;
				instance3.SetLocalTextNew(text3, additionText, value.AdditionParams());
			}
			((UUIItem)GetText(4)).SetUIActive(flag);
			UUIItem? item = GetItem(5);
			value = roleEnhanceConfig.Value;
			item.SetUIActive(value.IsRecommend);
			GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
			((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(data.AllowToggleInteract ?? true);
			RefreshScrollArrow();
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(6);
		UUIText text = GetText(2);
		if (scrollViewWithScrollbar == null || text == null)
		{
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(false);
			return;
		}
		EOutOfBoundsType val = (EOutOfBoundsType)3;
		EOutOfBoundsType val2 = (EOutOfBoundsType)3;
		scrollViewWithScrollbar.GetOutOfBottomBoundsType((UUIItem)(object)text, ref val, ref val2, 0f);
		EOutOfBoundsType val3 = val;
		GetItem(7).SetUIActive((int)val3 == 1);
		GetItem(8).SetUIActive((int)val3 == 2);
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

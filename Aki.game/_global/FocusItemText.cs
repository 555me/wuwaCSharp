using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FocusItemText : UiPanelBase
{
	private enum EFocusItemText
	{
		Vertical,
		Up,
		Down,
		Horizontal,
		Left,
		Right,
		TextBg,
		Text,
		CountDown,
		Toggle,
		PanelRoleIcon,
		RoleHead
	}

	private const float HorizontalScreenSpace = 80f;

	private const float VerticalScreenSpace = 10f;

	private const float MaxTextWidth = 1120f;

	private int ClampDelay;

	private bool ClampTxtInScreen = true;

	private GuideCountDownItem? CountDownItem;

	private readonly GuideFocusView? View;

	private readonly GuideFocusItem? Owner;

	public FocusItemText(GuideFocusItem owner)
	{
		Owner = owner;
		View = owner.Owner;
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		float totalDuration = View.TotalDuration;
		UUIItem item = GetItem(8);
		if (totalDuration > 0f)
		{
			CountDownItem = new GuideCountDownItem(totalDuration);
			CountDownItem.Init(item);
			item.SetUIActive(true);
		}
		else
		{
			item.SetUIActive(false);
		}
		RootItem.SetAnchorOffset(FVector2D.ZeroVector);
	}

	private void ReClampTextPosition(UUILayoutBase? _)
	{
		ClampDelay = 1;
	}

	public void ShowText()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(7);
		((UUILayoutBase)GetHorizontalLayout(3)).OnRebuildLayoutDelegate.Bind((Action<UUILayoutBase>)ReClampTextPosition);
		GuideDescribeNew guideDescribeNew = new GuideDescribeNew(text);
		GuideFocusNew value = View.GetFocusViewConf().Value;
		ClampTxtInScreen = value.TextInScreen;
		guideDescribeNew.SetUpText(value.Content, value.Button());
		UUIItem item = GetItem(1);
		UUIItem item2 = GetItem(2);
		UUIItem item3 = GetItem(4);
		UUIItem item4 = GetItem(5);
		item.SetUIActive(false);
		item2.SetUIActive(false);
		item3.SetUIActive(false);
		item4.SetUIActive(false);
		if (value.ShowArrow)
		{
			if ((string)(EGuideFocusTextDir)value.ContentDirection == (string)EGuideFocusTextDir.Down)
			{
				item.SetUIActive(true);
			}
			else if ((string)(EGuideFocusTextDir)value.ContentDirection == (string)EGuideFocusTextDir.Up)
			{
				item2.SetUIActive(true);
			}
			else if ((string)(EGuideFocusTextDir)value.ContentDirection == (string)EGuideFocusTextDir.Left)
			{
				item4.SetUIActive(true);
			}
			else if ((string)(EGuideFocusTextDir)value.ContentDirection == (string)EGuideFocusTextDir.Right)
			{
				item3.SetUIActive(true);
			}
		}
		int roleHeadId = value.RoleHeadId;
		string headImgPath = value.HeadImgPath;
		if (headImgPath.Length > 0)
		{
			SetTextureByPath(headImgPath, GetTexture(11));
			GetItem(10).SetUIActive(true);
		}
		else if (roleHeadId != 0)
		{
			RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(roleHeadId).Value;
			SetTextureByPath(value2.RoleHeadIconBig, GetTexture(11));
			GetItem(10).SetUIActive(true);
		}
		else
		{
			GetItem(10).SetUIActive(false);
		}
	}

	public void OnTick(float delta)
	{
		SetUpTextPosition();
		ClampTextPosition();
	}

	private void SetUpTextPosition()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected Obj, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		if (GuideController.Instance.GmEnableFocusTextPosTick)
		{
			UUIItem rectItem = Owner.RectItem;
			UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(3);
			GuideFocusNew value = View.GetFocusViewConf().Value;
			double x = ((USceneComponent)((ULGUIBehaviour)horizontalLayout).RootUIComp.Get()).D_K2_GetComponentScale().X;
			float num = 0f;
			UUIItem rootItem = RootItem;
			float anchorOffsetX = value.TextOffset()[0];
			float anchorOffsetY = value.TextOffset()[1];
			if ((string)(EGuideFocusTextDir)value.ContentDirection == (string)EGuideFocusTextDir.Up)
			{
				num = rectItem.Height + rootItem.Height;
				num *= 0.5f;
				rootItem.SetAnchorOffsetY(num);
			}
			else if ((string)(EGuideFocusTextDir)value.ContentDirection == (string)EGuideFocusTextDir.Down)
			{
				num = rectItem.Height + rootItem.Height;
				num *= 0.5f;
				rootItem.SetAnchorOffsetY(0f - num);
			}
			else if ((string)(EGuideFocusTextDir)value.ContentDirection == (string)EGuideFocusTextDir.Left)
			{
				num = (float)((double)rectItem.Width + (double)((ULGUIBehaviour)horizontalLayout).RootUIComp.Get().Width * x);
				num *= 0.5f;
				rootItem.SetAnchorOffsetX(0f - num);
			}
			else if ((string)(EGuideFocusTextDir)value.ContentDirection == (string)EGuideFocusTextDir.Right)
			{
				num = (float)((double)rectItem.Width + (double)((ULGUIBehaviour)horizontalLayout).RootUIComp.Get().Width * x);
				num *= 0.5f;
				rootItem.SetAnchorOffsetX(num);
			}
			else if ((string)(EGuideFocusTextDir)value.ContentDirection == (string)EGuideFocusTextDir.CenterTop)
			{
				FVectorDouble guideFocusCenterTextPos = GuideConfig.Instance.GetGuideFocusCenterTextPos();
				FHitResult val = new FHitResult();
				((USceneComponent)rootItem).D_K2_SetWorldLocation(guideFocusCenterTextPos, false, ref val, false);
			}
			else if ((string)(EGuideFocusTextDir)value.ContentDirection == (string)EGuideFocusTextDir.Float)
			{
				rootItem.SetAnchorOffsetX(anchorOffsetX);
				rootItem.SetAnchorOffsetY(anchorOffsetY);
			}
			UUIText text = GetText(7);
			if (((UUIItem)text).GetWidth() > 1120f)
			{
				((UUIItem)text).SetWidth(1120f);
				text.SetOverflowType((UITextOverflowType)1);
			}
		}
	}

	private void ClampTextPosition()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		if (ClampTxtInScreen && ClampDelay > 0 && --ClampDelay <= 0)
		{
			TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)GetHorizontalLayout(3)).RootUIComp;
			FVectorDouble val = ((USceneComponent)rootUIComp.Get()).D_K2_GetComponentLocation();
			FVectorDouble val2 = ((USceneComponent)RootItem).D_K2_GetComponentLocation();
			FVectorDouble val3 = ((USceneComponent)rootUIComp.Get()).D_K2_GetComponentScale();
			double x = val3.X;
			double y = val3.Y;
			UUIItem? uiRootItem = UiLayer.Instance.UiRootItem;
			float width = uiRootItem.Width;
			float height = uiRootItem.Height;
			FVectorDouble val4 = ((USceneComponent)uiRootItem).D_K2_GetComponentLocation();
			float num = width / 2f;
			float num2 = height / 2f;
			float width2 = rootUIComp.Get().Width;
			float height2 = rootUIComp.Get().Height;
			double num3 = val4.X - (double)num + (double)(rootUIComp.Get().GetPivot().X * width2 + 80f) * x;
			double num4 = val4.X + (double)num - (double)((1f - rootUIComp.Get().GetPivot().X) * width2 + 80f) * x;
			double num5 = val4.Y - (double)num2 + (double)(rootUIComp.Get().GetPivot().Y * height2 + 10f) * y;
			double num6 = val4.Y + (double)num2 - (double)((1f - rootUIComp.Get().GetPivot().Y) * height2 + 10f) * y;
			if (num3 > num4)
			{
				num3 += num4;
				num4 = num3 - num4;
				num3 -= num4;
			}
			if (num5 > num6)
			{
				num5 += num6;
				num6 = num5 - num6;
				num5 -= num6;
			}
			val.X = MathUtils.Instance.Clamp(val2.X, num3, num4);
			val.Y = MathUtils.Instance.Clamp(val.Y, num5, num6);
			FHitResult val5 = new FHitResult();
			((USceneComponent)rootUIComp.Get()).D_K2_SetWorldLocation(val, false, ref val5, false);
			((ULGUIBehaviour)GetVerticalLayout(0)).SetEnable(false);
		}
	}

	public void OnDurationChange(float remainDuration)
	{
		if (CountDownItem != null)
		{
			CountDownItem.OnDurationChange(remainDuration);
		}
	}

	public void OnBaseViewCloseWhenFinish()
	{
		CountDownItem?.SetActive(visibility: false);
		GetItem(9).SetUIActive(true);
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlSmallTips : UiPanelBase
{
	private enum EComponents
	{
		TxtTitle,
		TxtDesc
	}

	private UiBehaviorLevelSequence? TipsSequence;

	private bool TipsWantVisible;

	private UUIItem? KeepOpenItem;

	private UUIButtonComponent? MaskButton;

	private bool MaskHeld;

	public Action? OnTipsClosed;

	private bool UseMaskClose => MaskButton != null;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreateImplement()
	{
		TipsSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(TipsSequence);
		TipsSequence.AddSequenceStartEvent("Start", OnTipsStartSequenceStart);
		TipsSequence.AddSequenceFinishEvent("Close", OnTipsCloseSequenceFinish);
	}

	protected override void OnBeforeDestroy()
	{
		UnbindGlobalInput();
		ReleaseMask();
		OnTipsClosed = null;
	}

	public void SetKeepOpenItem(UUIItem? item)
	{
		KeepOpenItem = item;
	}

	public void SetMaskAttach(UUIButtonComponent? maskButton)
	{
		MaskButton = maskButton;
	}

	public void Show(bool locked)
	{
		if (!TipsWantVisible)
		{
			TipsWantVisible = true;
			TipsSequence?.StopSequenceByKey("Close");
			TipsSequence?.PlaySequence("Start");
		}
		if (locked)
		{
			if (UseMaskClose)
			{
				UnbindGlobalInput();
				HoldMask();
			}
			else
			{
				ReleaseMask();
				BindGlobalInput();
			}
		}
		else
		{
			UnbindGlobalInput();
			ReleaseMask();
		}
	}

	public void Hide()
	{
		UnbindGlobalInput();
		ReleaseMask();
		if (!TipsWantVisible)
		{
			SetUiActive(visibility: false);
			return;
		}
		TipsWantVisible = false;
		TipsSequence?.PlaySequence("Close");
		OnTipsClosed?.Invoke();
	}

	public void Refresh(string title, string desc)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), title);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), desc);
	}

	private void OnTipsStartSequenceStart(string _)
	{
		SetUiActive(visibility: true);
	}

	private void OnTipsCloseSequenceFinish(string _)
	{
		if (!TipsWantVisible)
		{
			SetUiActive(visibility: false);
		}
	}

	private void HoldMask()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		MaskHeld = true;
		UUIButtonComponent? maskButton = MaskButton;
		if (maskButton != null)
		{
			UUIItem val = ((ULGUIBehaviour)maskButton).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}
	}

	private void ReleaseMask()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (!MaskHeld)
		{
			return;
		}
		MaskHeld = false;
		UUIButtonComponent? maskButton = MaskButton;
		if (maskButton != null)
		{
			UUIItem val = ((ULGUIBehaviour)maskButton).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
	}

	private void BindGlobalInput()
	{
		InputDistributeController.Instance.BindActionIgnoreLimit("UI左键点击", OnGlobalClickAction);
	}

	private void UnbindGlobalInput()
	{
		InputDistributeController.Instance.UnBindActionIgnoreLimit("UI左键点击", OnGlobalClickAction);
	}

	private void OnGlobalClickAction(string _, InputDistributeDefine.EActionType actionType, InputIdentification __)
	{
		if (actionType == InputDistributeDefine.EActionType.Press)
		{
			UUIItem nowHitComponent = LguiEventSystemManager.Instance.GetNowHitComponent();
			if (!IsHitOnSelfOrKeepOpen(nowHitComponent))
			{
				Hide();
			}
		}
	}

	private bool IsHitOnSelfOrKeepOpen(UUIItem? hit)
	{
		if (hit == null)
		{
			return false;
		}
		UUIItem val = hit;
		int num = 0;
		while (val != null && num < 32)
		{
			if (val == RootItem || val == KeepOpenItem)
			{
				return true;
			}
			val = val.GetParentAsUIItem();
			num++;
		}
		return false;
	}
}

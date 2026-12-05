using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;

public class PhantomArenaBattleSkillTips : UiPanelBase
{
	private class EComponentDefine
	{
		public const int SkillName = 0;

		public const int SkillDesc = 1;
	}

	protected UiSequencePlayer Sequence;

	protected bool IsInActive;

	protected TimerHandle TimerHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		Sequence = new UiSequencePlayer(RootItem);
		Sequence.BindOnEndSequenceEvent(SequenceEnd);
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
		RemoveTimeHandler();
	}

	private void SequenceEnd(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SetActive(visibility: false);
		}
	}

	private void SetPivotAndResetOffset(float pivotX, float pivotY, UIAnchorHorizontalAlign hAlign)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? originalItem = GetOriginalItem();
		if (originalItem != null)
		{
			originalItem.SetPivot(new FVector2D(pivotX, pivotY));
		}
		if (originalItem != null)
		{
			originalItem.SetAnchorHAlign(hAlign);
		}
		if (originalItem != null)
		{
			originalItem.SetAnchorOffset(new FVector2D(0f, 0f));
		}
	}

	private void AddTimeHandler()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RemoveTimeHandler();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			CheckMouseInTip();
		}), 100f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimeHandler()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void CheckMouseInTip()
	{
		if (RootItem == null)
		{
			RemoveTimeHandler();
			return;
		}
		ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0, createIfNotExist: true);
		if (pointerEventData == null || !pointerEventData.enterComponentStack.Contains((USceneComponent)(object)RootItem))
		{
			HideTips();
		}
	}

	private void ShowTips()
	{
		RemoveTimeHandler();
		SetActive(visibility: true);
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequence("Start");
	}

	private void HideTips()
	{
		RemoveTimeHandler();
		Sequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		Sequence.PlaySequence("Close");
	}

	public void Refresh(IPhantomArenaSkillData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.SkillName);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.SkillDesc, data.SkillDescParams);
	}

	public void SetTipsPosition(UUIItem attachItem, bool isOwn)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIParent(attachItem, false);
		}
		if (isOwn)
		{
			SetPivotAndResetOffset(1f, 0f, (UIAnchorHorizontalAlign)3);
		}
		else
		{
			SetPivotAndResetOffset(0f, 1f, (UIAnchorHorizontalAlign)1);
		}
	}

	public void SetTipsActive(bool isActive)
	{
		if (IsInActive != isActive)
		{
			IsInActive = isActive;
			if (isActive)
			{
				ShowTips();
			}
			else
			{
				AddTimeHandler();
			}
		}
	}
}

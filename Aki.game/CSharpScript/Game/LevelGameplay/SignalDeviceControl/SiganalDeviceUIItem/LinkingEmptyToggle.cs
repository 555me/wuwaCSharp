using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SignalDeviceControl.SiganalDeviceUIItem;

public class LinkingEmptyToggle : UiPanelBase
{
	public enum EComponents
	{
		UiItem_LinkEmpty
	}

	private int Index = -1;

	public int FromIndex = -1;

	public bool IsFromDot;

	private EPieceColorType Color;

	private LongPressButtonItem? LongPress;

	private LinkingDotItem? LinkingDotItem;

	private LinkingLineItem? LinkingLineItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIExtendToggle)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<bool, IReadOnlyList<int>>(EEventName.OnSignalDeviceLinkingCheck, OnSignalDeviceLinkingCheck);
		EventSystem.Instance.Add(EEventName.OnSignalDeviceReset, (Action)OnSignalDeviceReset);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnSignalDeviceLinkingCheck, (Delegate)new Action<bool, IReadOnlyList<int>>(OnSignalDeviceLinkingCheck));
		EventSystem.Instance.Remove(EEventName.OnSignalDeviceReset, (Action)OnSignalDeviceReset);
	}

	public void InitData(int index)
	{
		Index = index;
		GetExtendToggle(0).OnHover.Add((Action)OnToggleHover);
	}

	public void SetDotData(UUIItem item, EPieceColorType color)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		LinkingDotItem = new LinkingDotItem();
		LinkingDotItem.CreateThenShowByActor(((UActorComponent)item).GetOwner());
		LinkingDotItem.InitIcon(color);
		Color = color;
		LongPress = new LongPressButtonItem(null, LongPressButtonItem.ELongPressConfigId.LongPressOne);
		LongPress.Initialize(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetExtendToggle(0)), null, OnTogglePress, OnToggleRelease, OnToggleCancel);
	}

	public void SetLineData(UUIItem item, LinkingLineItem itemClass, ENeighborType neighborType, int from, bool isFromDot)
	{
		LinkingLineItem = itemClass;
		LinkingLineItem.CreateThenShowByActor(((UActorComponent)item).GetOwner());
		LinkingLineItem.InitIcon(neighborType, isHalf: true);
		FromIndex = from;
		IsFromDot = isFromDot;
	}

	public void ResetStraightLineData(UUIItem item, LinkingLineItem itemClass, int to)
	{
		LinkingLineItem.Destroy();
		LinkingLineItem = itemClass;
		LinkingLineItem.CreateThenShowByActor(((UActorComponent)item).GetOwner());
		if (itemClass.LineType == ELineType.LinkingLineStraight)
		{
			LinkingLineItem.InitIcon((Math.Abs(FromIndex - to) == 2) ? ENeighborType.ToLeft : ENeighborType.ToDown);
		}
		else if (itemClass.LineType == ELineType.LinkingLineWithDotStraight)
		{
			if (FromIndex - to == -SignalDeviceModel.ROWNUM * 2)
			{
				LinkingLineItem.InitIcon(IsFromDot ? ENeighborType.ToDown : ENeighborType.ToUp);
			}
			else if (FromIndex - to == SignalDeviceModel.ROWNUM * 2)
			{
				LinkingLineItem.InitIcon(IsFromDot ? ENeighborType.ToUp : ENeighborType.ToDown);
			}
			else if (FromIndex - to == 2)
			{
				LinkingLineItem.InitIcon(IsFromDot ? ENeighborType.ToLeft : ENeighborType.ToRight);
			}
			else
			{
				LinkingLineItem.InitIcon((!IsFromDot) ? ENeighborType.ToLeft : ENeighborType.ToRight);
			}
		}
	}

	public void ClearLineData()
	{
		LinkingLineItem.Destroy();
		LinkingLineItem = null;
	}

	public void SetLineHalf()
	{
		ENeighborType lineHalf = SignalDeviceModel.Instance.NeighboringType(FromIndex, Index);
		LinkingLineItem.SetLineHalf(lineHalf);
	}

	public void ResetCornerLineData(UUIItem item, LinkingLineItem itemClass, int from, int to, bool isToDot)
	{
		LinkingLineItem.Destroy();
		LinkingLineItem = itemClass;
		LinkingLineItem.CreateThenShowByActor(((UActorComponent)item).GetOwner());
		int num = from - FromIndex;
		int num2 = to - from;
		if (itemClass.LineType == ELineType.LinkingLineCorner)
		{
			if (num * num2 == -SignalDeviceModel.ROWNUM)
			{
				LinkingLineItem.InitIcon((num < num2) ? ENeighborType.ToLeft : ENeighborType.ToRight);
			}
			else
			{
				LinkingLineItem.InitIcon((num < num2) ? ENeighborType.ToUp : ENeighborType.ToDown);
			}
		}
		else if (itemClass.LineType == ELineType.LinkingLineWithDotCornerLeft)
		{
			if (num * num2 == -SignalDeviceModel.ROWNUM)
			{
				LinkingLineItem.InitIcon((num < num2) ? ENeighborType.ToLeft : ENeighborType.ToRight);
			}
			else
			{
				LinkingLineItem.InitIcon((num < num2) ? ENeighborType.ToUp : ENeighborType.ToDown);
			}
		}
		else if (num * num2 == SignalDeviceModel.ROWNUM)
		{
			LinkingLineItem.InitIcon((num < num2) ? ENeighborType.ToLeft : ENeighborType.ToRight);
		}
		else
		{
			LinkingLineItem.InitIcon((num < num2) ? ENeighborType.ToDown : ENeighborType.ToUp);
		}
	}

	private void OnToggleHover()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)SignalDeviceModel.Instance.CurrentColor > 0)
		{
			AudioSystem.Instance.PostEvent("play_amb_interact_signal_ui_drag");
		}
		else
		{
			AudioSystem.Instance.PostEvent("play_amb_interact_signal_ui_move");
		}
		SignalDeviceController.Instance.OnHovering(Index);
	}

	private void OnTogglePress()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		LinkingDotItem.OnPressed(isDown: true);
		SignalDeviceController.Instance.OnDotPressed(Index, Color);
		if ((int)SignalDeviceModel.Instance.CurrentColor > 0)
		{
			AudioSystem.Instance.PostEvent("play_amb_interact_signal_ui_choose");
		}
	}

	private void OnToggleRelease()
	{
		SignalDeviceController.Instance.CheckLinking(Index);
	}

	private void OnToggleCancel()
	{
		SignalDeviceController.Instance.CheckLinking(Index);
	}

	private void OnSignalDeviceLinkingCheck(bool isSuccess, IReadOnlyList<int> indexArray)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		for (int i = 0; i < indexArray.Count; i++)
		{
			if (indexArray[i] == Index)
			{
				flag = true;
				break;
			}
		}
		if (isSuccess & flag)
		{
			LinkingDotItem?.OnLinked();
			LinkingDotItem?.SetFxBoost(isLight: true);
			((ULGUIBehaviour)GetExtendToggle(0)).SetEnable(false);
		}
		if (!isSuccess & flag)
		{
			LinkingDotItem?.OnPressed(isDown: false);
			LinkingDotItem?.RotateLine(isActive: false);
			LinkingLineItem?.Destroy();
		}
	}

	private void OnSignalDeviceReset()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetExtendToggle(0)).SetEnable(true);
		LinkingDotItem?.ResetIcon();
		LinkingDotItem?.RotateLine(isActive: false);
		LinkingLineItem?.Destroy();
	}

	public void SetDotRay(bool isActive, ENeighborType neighborType = ENeighborType.None)
	{
		LinkingDotItem?.RotateLine(isActive, neighborType);
	}
}

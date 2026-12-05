using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchDungeonItem : GridProxyAbstract<FloroRanchDungeonData>
{
	private class EComponents
	{
		public const int ToggleRoot = 0;

		public const int TextName = 1;

		public const int LayoutSubIns = 2;

		public const int ItemSubIns = 3;

		public const int TextLock = 4;

		public const int SpriteDifficultyIcon = 5;

		public const int SpriteRomeNum = 6;

		public const int SpriteLock = 7;

		public const int SpriteDifficultyLock = 8;

		public const int ItemRedDot = 9;

		public const int SpriteTranRomeNum = 10;
	}

	private FloroRanchDungeonData Data;

	private GenericLayout<FloroRanchSubDungeonItem, FloroRanchSubDungeonData> SubDungeonLayout;

	private TimerHandle? TimerHandle;

	protected Action<FloroRanchDungeonData, FloroRanchSubDungeonData>? OnToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIExtendToggleSpriteTransition));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SubDungeonLayout = new GenericLayout<FloroRanchSubDungeonItem, FloroRanchSubDungeonData>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateSubDungeonItem);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
	}

	public override void Refresh(FloroRanchDungeonData data, bool isSelected, int gridIndex)
	{
		RefreshItem(data);
	}

	private void RefreshItem(FloroRanchDungeonData data)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.GetDungeonName());
		List<FloroRanchSubDungeonData> subDungeonData = data.GetSubDungeonData();
		SubDungeonLayout.RefreshByData(subDungeonData);
		if (!Data.IsUnLock)
		{
			AddTimer();
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!data.IsUnLock);
		}
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(2);
		if (horizontalLayout != null)
		{
			((ULGUIBehaviour)horizontalLayout).RootUIComp.Get().SetUIActive(data.IsUnLock);
		}
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!data.IsUnLock && !data.IsDifficulty);
		}
		UUISprite? sprite2 = GetSprite(8);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(!data.IsUnLock && data.IsDifficulty);
		}
		UUISprite? sprite3 = GetSprite(5);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(data.IsDifficulty);
		}
		UUISprite numSprite = GetSprite(6);
		SetSpriteByPath(data.RomeNumIcon, numSprite, setSize: false, null, (bool _) =>
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(10);
			if (data.IsDifficulty)
			{
				FColor color = FColor.FromHex("C8564BFF");
				FExtendToggleSpriteTransitionState transitionState = uiExtendToggleSpriteTransition.TransitionState;
				transitionState.UnCheckedHoverState.Color = color;
				transitionState.UnCheckedPressedState.Color = color;
				transitionState.UnCheckedUnHoverState.Color = color;
			}
			uiExtendToggleSpriteTransition.SetAllStateSprite(((UUISpriteBase)numSprite).GetSprite());
		});
		UUISprite val = numSprite;
		if (val != null)
		{
			((UUIItem)val).SetUIActive(data.IsUnLock);
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(data.HasRedDot);
		}
	}

	private void UpdateUnlock()
	{
		if (Data.IsUnLock)
		{
			RefreshItem(Data);
		}
	}

	private void AddTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RemoveTimer();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			UpdateUnlock();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshRedDot));
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTimer();
	}

	private void OnRefreshRedDot(int activityId)
	{
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData();
		if (activityData != null && activityData.Id == activityId)
		{
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(Data.HasRedDot);
			}
		}
	}

	private void OnClickToggle(EToggleState _)
	{
		if (OnToggleCallBack != null)
		{
			OnToggleCallBack(Data, Data.GetLatestSubDungeonData());
		}
	}

	public void SetToggleCallBack(Action<FloroRanchDungeonData> callBack)
	{
		OnToggleCallBack = (FloroRanchDungeonData dungeonData, FloroRanchSubDungeonData subDungeonData) =>
		{
			callBack(dungeonData);
		};
	}

	private FloroRanchSubDungeonItem CreateSubDungeonItem()
	{
		return new FloroRanchSubDungeonItem();
	}

	public override object GetKey(FloroRanchDungeonData data, int displayIndex)
	{
		return data.Id;
	}

	public override void OnSelected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

public class ActivityFunPlayTabItem : UiPanelBase, IGridProxy<ActivityFunPlayChallengeData>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int Title = 1;

		public const int SprRome = 2;

		public const int SprDone = 3;

		public const int LockItemSelected = 4;

		public const int LockMask = 5;

		public const int RedPointSelected = 6;

		public const int SprRomeIcon = 7;

		public const int SprDoneSelected = 8;

		public const int LockItem = 9;

		public const int RedPoint = 10;

		public const int TexBg = 11;
	}

	private const string ROME_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Atlas/SP_ComRomeText_0{0}.SP_ComRomeText_0{1}";

	private ActivityFunPlayChallengeData? ChallengeData;

	private bool IsRedDotBind;

	public IScrollViewDelegate<IGridProxy<ActivityFunPlayChallengeData>, ActivityFunPlayChallengeData> ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickItem));
		BtnBindInfo = list2;
	}

	public void TryBindRedDot()
	{
		if (!IsRedDotBind && ChallengeData != null)
		{
			IsRedDotBind = true;
			RedDotController.Instance.BindRedDot(ERedDotName.ActivityFunPlay, GetItem(10), null, ChallengeData.GetChallengeId());
			RedDotController.Instance.BindRedDot(ERedDotName.ActivityFunPlay, GetItem(6), null, ChallengeData.GetChallengeId());
		}
	}

	private void OnClickItem(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: true);
		}
	}

	protected override void OnStart()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (ChallengeData != null)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityFunPlay, GetItem(10), ChallengeData.GetChallengeId());
			RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityFunPlay, GetItem(6), ChallengeData.GetChallengeId());
		}
	}

	private void RefreshView()
	{
		RefreshBg();
		RefreshTitle();
		RefreshFinishedItem();
		RefreshLockItem();
	}

	private void RefreshBg()
	{
		if (ChallengeData != null)
		{
			SetTextureByPath(ChallengeData.GetBackgroundTexturePath(), GetTexture(11));
		}
	}

	private void RefreshTitle()
	{
		if (ChallengeData != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), ChallengeData.GetTabTitle());
		}
	}

	private void RefreshFinishedItem()
	{
		if (ChallengeData != null)
		{
			bool uIActive = ChallengeData.CheckRewardStatus((FunPlayChallengeRewardStatus)2);
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(uIActive);
			}
			UUISprite? sprite2 = GetSprite(8);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(uIActive);
			}
			UUISprite? sprite3 = GetSprite(2);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetUIActive(false);
			}
			string text = (GridIndex + 1).ToString();
			SetSpriteByPath(StringUtils.Format("/Game/Aki/UI/UIResources/Common/Atlas/SP_ComRomeText_0{0}.SP_ComRomeText_0{1}", new string[2] { text, text }), GetSprite(7), setSize: false);
		}
	}

	private void RefreshLockItem()
	{
		if (ChallengeData != null)
		{
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(!ChallengeData.GetIsUnlock());
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(!ChallengeData.GetIsUnlock());
			}
			UUIItem? item3 = GetItem(4);
			if (item3 != null)
			{
				item3.SetUIActive(!ChallengeData.GetIsUnlock());
			}
		}
	}

	public void Refresh(ActivityFunPlayChallengeData data, bool isSelected, int gridIndex)
	{
		ChallengeData = data;
		TryBindRedDot();
		RefreshView();
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ChallengeData != null)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
			}
			ActivityFunPlayModel.Instance.SetCurrentChallengeData(ChallengeData.GetChallengeId());
			EventSystem.Instance.Emit(EEventName.OnSelectActivityFunPlayChallengeItem);
			ChallengeData.RefreshUnlockRedDot();
		}
	}

	public void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, fireEvent, false, false);
		}
	}

	public object GetKey(ActivityFunPlayChallengeData data, int gridIndex)
	{
		return GridIndex;
	}
}

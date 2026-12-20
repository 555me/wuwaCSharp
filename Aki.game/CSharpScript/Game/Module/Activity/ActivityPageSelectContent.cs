using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity;

public class ActivityPageSelectContent : GridProxyAbstract<ActivityBaseData>
{
	private class EChildType
	{
		public const int Toggle = 0;

		public const int NameText = 1;

		public const int RedDot = 2;

		public const int TimeText = 3;

		public const int SpriteTime = 4;

		public const int TextureIcon = 5;

		public const int PanelFinish = 6;

		public const int TagIcon = 7;

		public const int SpriteTypeIcon = 8;

		public const int SpriteRecommend = 9;

		public const int ItemBubble = 10;

		public const int SpriteBubble = 11;

		public const int TxtRemainTime = 12;
	}

	private ActivityBaseData? Data;

	private Func<int, bool, bool>? CanToggleExecuteChangeInternal;

	private Action<ActivityBaseData, bool>? ToggleClickInternal;

	private bool IsBindRed;

	private ActivityBubbleComponent? ActivityBubbleComponent;

	private bool IsTimerEnable;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickItem));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		ActivityBubbleComponent = new ActivityBubbleComponent(GetItem(10), GetSprite(11), GetText(12), (string path, UUISprite uiSprite, bool setSize) =>
		{
			SetSpriteByPath(path, uiSprite, setSize);
		});
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshActivityTab, (Delegate)new Action<int>(OnRefreshActivityTab));
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshActivityTab, (Delegate)new Action<int>(OnRefreshActivityTab));
	}

	protected override void OnBeforeShow()
	{
		AddEventListener();
	}

	protected override void OnBeforeHide()
	{
		RemoveEventListener();
	}

	private void AddTimer()
	{
		ActivityController.Instance.RegisterRefreshTimerDelegate(OnTimerRefresh);
		IsTimerEnable = true;
	}

	private void RemoveTimer()
	{
		ActivityController.Instance.UnregisterRefreshTimerDelegate(OnTimerRefresh);
		IsTimerEnable = false;
	}

	private bool TryAddTimer()
	{
		if (IsTimerEnable)
		{
			return false;
		}
		AddTimer();
		return true;
	}

	private bool TryRemoveTimer()
	{
		if (!IsTimerEnable)
		{
			return false;
		}
		RemoveTimer();
		return true;
	}

	private void OnTimerRefresh(float delta)
	{
		if (!ActivityBubbleComponent.RefreshTimer())
		{
			TryRemoveTimer();
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
		TryRemoveTimer();
	}

	private void OnRefreshActivityTab(int activityId)
	{
		ActivityBaseData? data = Data;
		if (data != null)
		{
			_ = data.Id;
			if (true && Data.Id == activityId)
			{
				RefreshName();
				RefreshTime();
				RefreshIcon();
				RefreshTagIcon();
				RefreshRecommendIcon();
				RefreshTypeIcon();
				RefreshBubbleAndCheckTimer();
			}
		}
	}

	private void RefreshToggleState(bool selectOn, bool bFireEvent = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(selectOn ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, bFireEvent, false, false);
		if (!bFireEvent & selectOn)
		{
			UpdateBubbleClickStateAndRefresh();
		}
	}

	private void OnClickItem(EToggleState toggleState)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		ToggleClickInternal?.Invoke(Data, (int)toggleState == 1);
		if ((int)toggleState == 1)
		{
			UpdateBubbleClickStateAndRefresh();
		}
	}

	public void SetToggleState(bool bSelectOn, bool bFireEvent = true)
	{
		RefreshToggleState(bSelectOn, bFireEvent);
	}

	public void BindToggleClick(Action<ActivityBaseData, bool> func)
	{
		ToggleClickInternal = func;
	}

	public void BindCanToggleExecuteChange(Func<int, bool, bool> func)
	{
		CanToggleExecuteChangeInternal = func;
	}

	public override void Refresh(ActivityBaseData data, bool isSelected, int gridIndex)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (Data != null)
			{
				UnBindRedDot();
			}
			Data = data;
			BindRedDot(data);
			RefreshToggleState(isSelected);
			RefreshName();
			RefreshTime();
			RefreshIcon();
			RefreshTagIcon();
			RefreshRecommendIcon();
			RefreshTypeIcon();
			RefreshBubbleAndCheckTimer();
		}
		catch (Exception ex)
		{
			ActivityModel instance = ActivityModel.Instance;
			int activityId = Data?.Id ?? 0;
			ActivityBaseData? data2 = Data;
			int type;
			if (data2 != null)
			{
				_ = data2.Type;
				if (true)
				{
					type = (int)Data.Type;
					goto IL_008f;
				}
			}
			type = 0;
			goto IL_008f;
			IL_008f:
			instance.OpenActivityErrorConfirmBox(activityId, type);
			if (ex != null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("id", Data?.Id ?? 0);
				buffer[1] = ("error", ex.Message);
				instance2.ErrorWithStack((ELogModule)202, (ELogAuthor)38, "[Activity] 活动页签状态异常", ex, (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				Log instance3 = Log.Instance;
				(string, object) reference = ("id", Data?.Id ?? 0);
				instance3.Error((ELogModule)202, (ELogAuthor)38, "[Activity] 活动页签状态异常", new ReadOnlySpan<(string, object)>(in reference));
			}
		}
	}

	public override void Clear()
	{
		TryRemoveTimer();
	}

	private bool CanToggleExecuteChange()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		return CanToggleExecuteChangeInternal?.Invoke(Data.Id, (int)GetExtendToggle(0).GetToggleState() == 1) ?? true;
	}

	private void RefreshName()
	{
		Regex regex = new Regex("<.*?>");
		string title = Data.GetTitle();
		GetText(1).SetText(regex.Replace(title, ""), true);
	}

	private void RefreshTime()
	{
		bool forceHideActivityTimeTextFlag = ActivityModel.Instance.GetForceHideActivityTimeTextFlag();
		bool flag = false;
		if (forceHideActivityTimeTextFlag || !flag)
		{
			((UUIItem)GetText(3)).SetUIActive(false);
			GetItem(4).SetUIActive(false);
			return;
		}
		DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp(Data.BeginOpenTime);
		DateTime dataFromTimeStamp2 = TimeUtil.Instance.GetDataFromTimeStamp(Data.EndOpenTime);
		string text = StringUtils.Format("{0}/{1}-{2}/{3}", new string[4]
		{
			dataFromTimeStamp.Month.ToString(),
			dataFromTimeStamp.Day.ToString(),
			dataFromTimeStamp2.Month.ToString(),
			dataFromTimeStamp2.Day.ToString()
		});
		GetText(3).SetText(text, true);
		((UUIItem)GetText(3)).SetUIActive(true);
		GetItem(4).SetUIActive(false);
	}

	private void RefreshIcon()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Activity value = Data.LocalConfig.Value;
		string[] array = value.TabTexture();
		UUITexture texture = GetTexture(5);
		((UUIItem)texture).SetUIActive(false);
		if (array != null && array.Length != 0)
		{
			int num = 0;
			if (array.Length >= 2)
			{
				num = ((PlayerInfoModel.Instance.GetPlayerGender() != EPlayerGender.Female) ? 1 : 0);
			}
			SetTextureByPath(array[num], texture, null, (bool _) =>
			{
				((UUIItem)texture).SetUIActive(true);
			});
			bool finishShowState = Data.FinishShowState;
			GetItem(6).SetUIActive(finishShowState);
		}
	}

	private void RefreshTagIcon()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Activity value = Data.LocalConfig.Value;
		string tabTagIcon = value.TabTagIcon;
		UUISprite tagIcon = GetSprite(7);
		bool flag = !string.IsNullOrEmpty(tabTagIcon);
		((UUIItem)tagIcon).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(tabTagIcon, tagIcon, setSize: true, null, (bool _) =>
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				UActorComponent componentByClass = ((UActorComponent)tagIcon).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleSpriteTransition.StaticClass()));
				((UUIExtendToggleSpriteTransition)((componentByClass is UUIExtendToggleSpriteTransition) ? componentByClass : null)).SetAllStateSprite(((UUISpriteBase)tagIcon).GetSprite());
			});
		}
	}

	private void RefreshRecommendIcon()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		bool finishShowState = Data.FinishShowState;
		bool flag = Data.TimeType == EActivityTimeType.TimeLimit;
		UUISprite? sprite = GetSprite(9);
		Activity value = Data.LocalConfig.Value;
		((UUIItem)sprite).SetUIActive((value.IsTabEffectNotice && !finishShowState) & flag);
	}

	private void RefreshTypeIcon()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Activity value = Data.LocalConfig.Value;
		int showTabTypeId = value.ShowTabTypeId;
		Nullable activityTitleTags = ActivityConfig.Instance.GetActivityTitleTags(showTabTypeId);
		if (activityTitleTags.HasValue)
		{
			ActivityTitleTags value2 = activityTitleTags.Value;
			string tagIcon = value2.TagIcon;
			UUISprite sprite = GetSprite(8);
			bool flag = !string.IsNullOrEmpty(tagIcon);
			((UUIItem)sprite).SetUIActive(flag);
			if (flag)
			{
				SetSpriteByPath(tagIcon, sprite, setSize: true);
			}
		}
	}

	private void BindRedDot(ActivityBaseData data)
	{
		RedDotController.Instance.BindRedDot(ERedDotName.CommonActivityPage, GetItem(2), null, data.Id);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, data.Id);
		IsBindRed = true;
	}

	private void UnBindRedDot()
	{
		if (IsBindRed)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.CommonActivityPage, GetItem(2), Data.Id);
			IsBindRed = false;
		}
	}

	public void RefreshBubbleAndCheckTimer()
	{
		if (ActivityBubbleComponent.RefreshBubble(Data))
		{
			TryAddTimer();
		}
		else
		{
			TryRemoveTimer();
		}
	}

	public void RemoveBubbleTimer()
	{
		TryRemoveTimer();
	}

	private void UpdateBubbleClickStateAndRefresh()
	{
		if (ActivityBubbleComponent.CheckToUpdateBubbleClickState())
		{
			RefreshBubbleAndCheckTimer();
		}
	}

	public override object GetKey(ActivityBaseData data, int displayIndex)
	{
		return data.Id;
	}
}

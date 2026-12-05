using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BlackCoastActivityMainView : UiViewBase
{
	private class EComponents
	{
		public const int Caption = 0;

		public const int ButtonWeapon = 1;

		public const int DataIcon = 2;

		public const int DataCount = 3;

		public const int DataTotal = 4;

		public const int ProgressBar = 5;

		public const int ButtonQuest = 6;

		public const int StageLayout = 7;

		public const int StageCard = 8;

		public const int ButtonIcon = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BlackCoastActivityMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BlackCoastActivityMainView blackCoastActivityMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0150;
				}
				blackCoastActivityMainView.ActivityBaseData = blackCoastActivityMainView.OpenParam as ActivityBlackCoastData;
				if (blackCoastActivityMainView.ActivityBaseData != null)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = blackCoastActivityMainView.GetItem(5);
					blackCoastActivityMainView.RewardPanel = new BlackCoastRewardPanel(blackCoastActivityMainView.ActivityBaseData);
					list.Add(blackCoastActivityMainView.RewardPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					blackCoastActivityMainView.CaptionItem = new PopupCaptionItem(blackCoastActivityMainView.GetItem(0));
					blackCoastActivityMainView.CaptionItem.SetCloseCallBack(blackCoastActivityMainView.OnCloseBtnClick);
					blackCoastActivityMainView.CaptionItem.SetTitle(blackCoastActivityMainView.ActivityBaseData.GetTitle());
					blackCoastActivityMainView.RewardPopup = new CommonRewardPopup(blackCoastActivityMainView.GetRootItem());
					blackCoastActivityMainView.StageLayout = new GenericLayout<BlackCoastStageItem, BlackCoastStageInfo>((UUILayoutBase)(object)blackCoastActivityMainView.GetHorizontalLayout(7), blackCoastActivityMainView.OnCreateStageItem);
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0150;
				}
				Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "[BlackCoastActivity] 活动主页无数据", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0150:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	protected ActivityBlackCoastData ActivityBaseData;

	private PopupCaptionItem CaptionItem;

	private BlackCoastRewardPanel RewardPanel;

	private CommonRewardPopup RewardPopup;

	private GenericLayout<BlackCoastStageItem, BlackCoastStageInfo> StageLayout;

	public BlackCoastActivityMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(ButtonWeaponFunction));
		num++;
		span2[num] = (6, new Action(ButtonQuestFunction));
		num++;
		span2[num] = (9, new Action(ButtonIconFunction));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUITexture textureIcon = GetTexture(2);
		((UUIItem)textureIcon).SetUIActive(false);
		SetItemIcon(textureIcon, ActivityBaseData.GetProgressItemId, null, (bool _) =>
		{
			((UUIItem)textureIcon).SetUIActive(true);
		});
	}

	protected override void OnBeforeShow()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ActivityController.Instance.CheckIsActivityClose(null, ActivityBaseData.Id);
		RefreshDataProgress();
		RefreshStageLayout();
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(ActivityBaseData.GetCurrentLockQuestId().HasValue);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<RewardPopupData>(EEventName.RefreshRewardPopUp, OnRefreshRewardPopUp);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRewardLayout);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshRewardPopUp, (Delegate)new Action<RewardPopupData>(OnRefreshRewardPopUp));
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshRewardLayout));
	}

	private void RefreshDataProgress()
	{
		GetText(3).SetText(ActivityBaseData.GetProgressItemCount() + "/", true);
		GetText(4).SetText(ActivityBaseData.GetProgressItemTotal().ToString(), true);
		RewardPanel.Refresh();
	}

	private void RefreshStageLayout()
	{
		StageLayout.RefreshByData(ActivityBaseData.GetAllStages());
	}

	private BlackCoastStageItem OnCreateStageItem()
	{
		return new BlackCoastStageItem
		{
			OpenTaskView = OnOpenTaskView,
			NewFlagRedDot = (int stageId) => ActivityBaseData.HasNewStageFlag(stageId)
		};
	}

	private void OnRefreshRewardLayout(int activityId)
	{
		if (ActivityBaseData != null && ActivityBaseData.Id == activityId)
		{
			RewardPanel.RefreshLayout();
		}
	}

	private void OnRefreshRewardPopUp(RewardPopupData data)
	{
		RewardPopup.Refresh(data);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnOpenTaskView(int stageId)
	{
		UiManager.Instance.OpenView(EUiViewName.BlackCoastActivityTaskView, new object[2] { ActivityBaseData, stageId });
	}

	private void ButtonWeaponFunction()
	{
		WeaponPreviewViewParam weaponPreviewViewParam = new WeaponPreviewViewParam();
		WeaponDataBase[] previewWeaponDataList = ActivityBaseData.GetPreviewWeaponDataList();
		weaponPreviewViewParam.WeaponDataList = previewWeaponDataList;
		weaponPreviewViewParam.SelectedIndex = 0;
		WeaponPreviewViewParam param = weaponPreviewViewParam;
		UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
	}

	private void ButtonQuestFunction()
	{
		UiManager.Instance.OpenView(EUiViewName.QuestView, ActivityBaseData.GetCurrentLockQuestId());
	}

	private void ButtonIconFunction()
	{
		ItemController.Instance.OpenItemTipsByItemId(ActivityBaseData.GetProgressItemId);
	}
}

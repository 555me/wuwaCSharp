using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlMainView : UiViewBase
{
	private enum EComponents
	{
		ItemCaption,
		StoryModeBtn,
		StoryProgressNum,
		SprStoryFinish,
		AdventureModeBtn,
		AdventureProgressNum,
		SprAdventureFinish,
		AdventureUnlockItem,
		ShopBtn,
		TaskRewardBtn,
		HandBookBtn,
		RoleBtn,
		AdventureRedItem,
		NormalRedItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlMainView dangoBrawlMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlMainView.CaptionItem = new PopupCaptionItem(dangoBrawlMainView.GetItem(0));
					dangoBrawlMainView.CaptionItem.SetCloseCallBack(dangoBrawlMainView.OnCloseBtnClick);
					dangoBrawlMainView.ShopButton = new DangoBrawlMainButtonItem();
					dangoBrawlMainView.TaskRewardButton = new DangoBrawlMainButtonItem();
					dangoBrawlMainView.HandBookButton = new DangoBrawlFuncButtonItem();
					dangoBrawlMainView.RoleButton = new DangoBrawlFuncButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						dangoBrawlMainView.CaptionItem.CreateCaptionStateItem(dangoBrawlMainView.OnArchiveBtnClick),
						dangoBrawlMainView.ShopButton.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlMainView.GetButton(8)).GetOwner()),
						dangoBrawlMainView.TaskRewardButton.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlMainView.GetButton(9)).GetOwner()),
						dangoBrawlMainView.RoleButton.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlMainView.GetButton(11)).GetOwner()),
						dangoBrawlMainView.HandBookButton.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlMainView.GetButton(10)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				dangoBrawlMainView.CaptionItem.SetHelpCallBack(dangoBrawlMainView.OnHelpBtnClick);
				dangoBrawlMainView.ShopButton.SetOnClick(dangoBrawlMainView.OnShopBtnClick);
				dangoBrawlMainView.TaskRewardButton.SetOnClick(dangoBrawlMainView.OnTaskRewardBtnClick);
				dangoBrawlMainView.RoleButton.SetOnClick(dangoBrawlMainView.OnRoleBtnClick);
				dangoBrawlMainView.HandBookButton.SetOnClick(dangoBrawlMainView.OnHandBookBtnClick);
				UUIText? text = dangoBrawlMainView.GetText(2);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(true);
				}
				UUISprite? sprite = dangoBrawlMainView.GetSprite(3);
				if (sprite != null)
				{
					((UUIItem)sprite).SetUIActive(false);
				}
				UUIText? text2 = dangoBrawlMainView.GetText(5);
				if (text2 != null)
				{
					((UUIItem)text2).SetUIActive(true);
				}
				UUISprite? sprite2 = dangoBrawlMainView.GetSprite(6);
				if (sprite2 != null)
				{
					((UUIItem)sprite2).SetUIActive(false);
				}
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

	private PopupCaptionItem? CaptionItem;

	private DangoBrawlMainButtonItem? ShopButton;

	private DangoBrawlMainButtonItem? TaskRewardButton;

	private DangoBrawlFuncButtonItem? HandBookButton;

	private DangoBrawlFuncButtonItem? RoleButton;

	private ActivityDangoBrawlData ActivityData => ActivityDangoBrawlController.Instance.MyActivityData;

	private DangoBrawlOutGameData OutGameData => ActivityData.GetOutGameData();

	public DangoBrawlMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnStoryModeBtnClick));
		num++;
		span2[num] = (4, new Action(OnAdventureModeBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	protected override void OnBeforeShow()
	{
		if (ActivityData.HasFirstOpenPageRedDot())
		{
			ActivityData.SetFirstOpenPageRedDot(hasRedDot: false);
		}
		RefreshModeBtn();
		RefreshBottomBtn();
		RefreshArchiveItem();
		RefreshRedDot();
	}

	private void RefreshModeBtn()
	{
		if (ActivityData != null)
		{
			(int, int) levelProgress = OutGameData.GetLevelProgress(isNormalMode: true);
			bool flag = levelProgress.Item1 >= levelProgress.Item2;
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText($"{levelProgress.Item1}/{levelProgress.Item2}", true);
			}
			(int, int) levelProgress2 = OutGameData.GetLevelProgress(isNormalMode: false);
			UUIButtonComponent? button = GetButton(4);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(flag);
			}
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.SetText($"{levelProgress2.Item1}/{levelProgress2.Item2}", true);
			}
			if (!flag)
			{
				UiViewSequence?.PlaySequence("Lock");
			}
		}
	}

	private void RefreshBottomBtn()
	{
		if (ActivityData != null)
		{
			(int, int) taskProgress = OutGameData.GetTaskProgress();
			ShopButton?.SetProgressText("DangoBrawlGeneral_Shop", OutGameData.GetShopCoinCost());
			TaskRewardButton?.SetProgressText($"{taskProgress.Item1}/{taskProgress.Item2}");
			HandBookButton?.SetButtonState();
			RoleButton?.SetButtonState();
		}
	}

	private void RefreshArchiveItem()
	{
		bool flag = OutGameData.HasSaveData();
		CaptionItem?.SetCaptionStateActive(active: true);
		CaptionItem?.SetCaptionStateTip(flag ? "Kurotato_Has_Archive" : "Kurotato_Can_Archive");
		CaptionItem?.SetCaptionChangeColor(flag);
	}

	private void RefreshRedDot()
	{
		ShopButton?.SetRedDotVisible(ActivityData.HasShopRedDot());
		TaskRewardButton?.SetRedDotVisible(ActivityData.HasLimitRewardRedDot());
		HandBookButton?.SetRedDotVisible(ActivityData.HasNewItemRedDot());
		RoleButton?.SetRedDotVisible(ActivityData.HasNewRoleRedDot());
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(ActivityData.HasNewLevelRedDot(false));
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(ActivityData.HasNewLevelRedDot(true));
		}
	}

	private void CheckReadSave(Action enterLevelFunc)
	{
		DangoBrawlSaveData saveData = OutGameData.GetSaveData();
		if (saveData != null && saveData.LevelId > 0)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DangoBrawlEnterSaveConfirm);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				OutGameData.SetIsEnterSave(isEnterSave: false);
				enterLevelFunc();
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				OutGameData.SetIsEnterSave(isEnterSave: true);
				UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestEnterInstanceDungeon(saveData.LevelId, isSave: true, saveData.RoleId));
			};
			var (text, num) = OutGameData.GetLevelModeInfo(saveData.LevelId);
			confirmBoxDataNew.SetTextArgs(text, num.ToString(), saveData.RoundNum.ToString());
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			enterLevelFunc();
		}
	}

	private void OnRedDotRefresh(int activityId)
	{
		if (ActivityData != null && activityId == ActivityData.Id)
		{
			RefreshBottomBtn();
			RefreshRedDot();
		}
	}

	private void OnHelpBtnClick()
	{
		HelpController.Instance.OpenHelpById(652);
	}

	private void OnArchiveBtnClick()
	{
		HelpController.Instance.OpenHelpById(678);
	}

	private void OnShopBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlShopView);
	}

	private void OnTaskRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlRewardsView);
	}

	private void OnRoleBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlRoleHandBookView);
	}

	private void OnHandBookBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlHandBookView);
	}

	private void OnStoryModeBtnClick()
	{
		CheckReadSave(() =>
		{
			UiManager.Instance.OpenView(EUiViewName.DangoBrawlLevelView, new DangoBrawlLevelViewOpenData
			{
				IsNormalMode = true
			});
		});
	}

	private void OnAdventureModeBtnClick()
	{
		if (!OutGameData.IsAllNormalLevelPassed())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlGeneral_1001");
			return;
		}
		CheckReadSave(() =>
		{
			UiManager.Instance.OpenView(EUiViewName.DangoBrawlLevelView, new DangoBrawlLevelViewOpenData
			{
				IsNormalMode = false
			});
		});
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class ActivitySubViewPermanentRogue : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewPermanentRogue _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewPermanentRogue activitySubViewPermanentRogue = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					activitySubViewPermanentRogue.ActivityInfoComp = new RogueResActivitySubViewGeneralInfo();
					activitySubViewPermanentRogue.ActivityInfoComp.SetData(activitySubViewPermanentRogue.ActivityBaseData);
					val2 = activitySubViewPermanentRogue.ActivityInfoComp.CreateThenShowByActorAsync(((UActorComponent)activitySubViewPermanentRogue.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_00a6;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0156:
					val.GetResult();
					activitySubViewPermanentRogue.BtnRogueB = new RogueButtonItemA();
					activitySubViewPermanentRogue.BtnRogueB.SetOnClickCall(activitySubViewPermanentRogue.OnClickShop);
					val2 = activitySubViewPermanentRogue.BtnRogueB.CreateThenShowByActorAsync(((UActorComponent)activitySubViewPermanentRogue.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					break;
					IL_00a6:
					val.GetResult();
					activitySubViewPermanentRogue.ActivityInfoComp?.SetClickFunc(activitySubViewPermanentRogue.OnClickEnterFunc);
					activitySubViewPermanentRogue.BtnRogueA = new RogueButtonItemA();
					activitySubViewPermanentRogue.BtnRogueA.SetOnClickCall(activitySubViewPermanentRogue.OnClickTask);
					val2 = activitySubViewPermanentRogue.BtnRogueA.CreateThenShowByActorAsync(((UActorComponent)activitySubViewPermanentRogue.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0156;
				}
				val.GetResult();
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

	private RogueResActivitySubViewGeneralInfo? ActivityInfoComp;

	private RogueButtonItemA? BtnRogueA;

	private RogueButtonItemA? BtnRogueB;

	private int NewSeasonId;

	protected new ActivityPermanentRogueData? ActivityBaseData => base.ActivityBaseData as ActivityPermanentRogueData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUITexture)),
			(8, typeof(USpineSkeletonAnimationComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickedHelp)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ActivityInfoComp.SetBtnText("PrefabTextItem_632974650_Text");
	}

	protected override void OnRefreshView()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		NewSeasonId = ActivityPermanentRogueModel.Instance.GetNewSeasonId();
		bool functionRedDotVisible = ActivityPermanentRogueModel.Instance.GetActivityData().CheckAllRightSideRedDot();
		ActivityInfoComp?.SetFunctionRedDotVisible(functionRedDotVisible);
		RefreshBtn();
		BindRedDot();
		RefreshChallenge();
		RogueResTheme value = ConfigRogueResThemeById.GetConfig(NewSeasonId, true).Value;
		ActivityInfoComp?.SetSubTitleTextById(value.Name);
		RogueResTheme value2 = ConfigRogueResThemeById.GetConfig(NewSeasonId, true).Value;
		string path = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? value2.CoverF : value2.CoverM);
		SetTextureByPath(path, GetTexture(7));
		GetSpine(8).SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
		if (!ActivityBaseData.SaveFirstCheckRedDotState(EPermanentRogueSaveFlag.FirstOpen))
		{
			OnClickedHelp();
		}
	}

	protected override void OnBeforeHide()
	{
		UnbindRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		ActivityInfoComp = null;
		BtnRogueA = null;
		BtnRogueB = null;
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	private void OnClickEnterFunc(ActivityBaseData? _)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!ActivityBaseData.GetPreGuideQuestFinishState())
		{
			int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
		}
		else
		{
			RogueResTheme value = ConfigRogueResThemeById.GetConfig(NewSeasonId, true).Value;
			UiManager.Instance.OpenView((EUiViewName)value.ViewName, NewSeasonId);
		}
	}

	private void OnClickTask()
	{
		long cacheTaskOpen = ActivityPermanentRogueModel.Instance.GetCacheTaskOpen();
		if (TimeUtil.Instance.GetServerTime() >= (double)cacheTaskOpen)
		{
			ActivityPermanentRogueModel.Instance.SetCacheTaskOpen();
			EventSystem.Instance.Emit(EEventName.PermanentRogueRewardUpdate);
		}
		UiManager.Instance.OpenView(EUiViewName.RogueTaskView);
	}

	private void OnClickShop()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityPermanentRogueModel.Instance.CheckShopRedDot(NewSeasonId))
		{
			ActivityPermanentRogueModel.Instance.RefreshShopRedDot(NewSeasonId);
		}
		RogueResTheme value = ConfigRogueResThemeById.GetConfig(NewSeasonId, true).Value;
		int shopId = value.ShopId;
		PayShopViewData payShopViewData = new PayShopViewData();
		payShopViewData.PayShopId = (PayShopDefine.EPayShopTabType)shopId;
		int num = 1;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = shopId;
		payShopViewData.ShowShopIdList = list;
		PayShopController.Instance.OpenPayShopView(payShopViewData, (bool _, int _) =>
		{
			int[] shopCount = ActivityPermanentRogueModel.Instance.GetShopCount(NewSeasonId);
			EventSystem.Instance.Emit(EEventName.RefreshShopAccumulateCurrency, "Item_Cumulative_Acquisition", (IReadOnlyList<string>)new _003C_003Ez__ReadOnlySingleElementList<string>($"{shopCount[0]}/{shopCount[1]}"));
		});
	}

	private void BindRedDot()
	{
		BtnRogueA?.BindRedDot(ERedDotName.RogueResTask);
		BtnRogueB?.BindRedDot(ERedDotName.RogueResShop, NewSeasonId);
	}

	private void UnbindRedDot()
	{
		BtnRogueA?.UnBindRedDot();
		BtnRogueB?.UnBindRedDot();
	}

	private void RefreshBtn()
	{
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		bool flag = ActivityBaseData.IsUnLock();
		bool preGuideQuestFinishState = ActivityBaseData.GetPreGuideQuestFinishState();
		if (flag & preGuideQuestFinishState)
		{
			int[] taskCount = instance.GetTaskCount();
			bool taskIsEnd = instance.GetTaskIsEnd();
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(!taskIsEnd);
			}
			BtnRogueA?.SetUiActive(!taskIsEnd);
			BtnRogueA?.SetNum($"{taskCount[0]}/{taskCount[1]}");
			BtnRogueB?.SetUiActive(visibility: true);
			int[] shopCount = instance.GetShopCount(NewSeasonId);
			BtnRogueB?.SetNum($"{shopCount[0]}/{shopCount[1]}");
		}
		else
		{
			BtnRogueA?.SetUiActive(visibility: false);
			BtnRogueB?.SetUiActive(visibility: false);
		}
		(ActivityInfoComp?.GetFunctional())?.FunctionButton?.SetUiActive(flag);
	}

	private void RefreshChallenge()
	{
		bool flag = ActivityBaseData.IsUnLock();
		bool preGuideQuestFinishState = ActivityBaseData.GetPreGuideQuestFinishState();
		if (!flag || !preGuideQuestFinishState)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		int latestDungeonIndex = ActivityPermanentRogueModel.Instance.GetLatestDungeonIndex(NewSeasonId);
		GetItem(6).SetUIActive(false);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "PrefabTextItem_2589264504_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(latestDungeonIndex + 1));
	}

	private void OnClickedHelp()
	{
		int? seasonHelpId = ActivityPermanentRogueModel.Instance.GetSeasonHelpId(NewSeasonId);
		if (seasonHelpId.HasValue && seasonHelpId.GetValueOrDefault() != 0)
		{
			HelpController.Instance.OpenHelpById(seasonHelpId.Value);
		}
	}

	protected void OnTimer(int gap)
	{
		if (!ActivityPermanentRogueModel.Instance.GetTaskIsEnd())
		{
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			BtnRogueA?.SetLimitTime(GetRemainTime());
		}
		else
		{
			UUIItem? item2 = GetItem(9);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	protected string GetRemainTime()
	{
		long taskEndTime = ActivityPermanentRogueModel.Instance.GetTaskEndTime();
		return ActivityModel.Instance.GetRemainTimeText(taskEndTime, "{0}");
	}
}

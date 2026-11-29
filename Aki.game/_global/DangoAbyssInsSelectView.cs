using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssInsSelectView : UiViewBase
{
	private enum EComponent
	{
		BackBtn,
		InsNameText,
		BtnBack,
		BtnNext,
		FriendRankBtnItem,
		LimitRewardBtnItem,
		ActivityRewardBtnItem,
		TitleText,
		SubTitleText,
		DescText,
		UnlockDangoLayout,
		DangoItem,
		RewardItemLayout,
		RewardItem,
		ConsumeItemTexture,
		ConsumeItemMask,
		ConsumeItemText,
		ConfirmBtn1,
		ConfirmBtn2,
		MatchingTextItem,
		InActiveItem,
		TopItem,
		CostItem,
		ConsumeItem,
		ConsumeCostItem,
		DownButtonItem,
		GoalScroller,
		GoalItem,
		DangoRootItem,
		MaxProgressItem,
		MaxProgressText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssInsSelectView _003C_003E4__this;

		private int? _003Cid_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssInsSelectView CS_0024_003C_003E8__locals53 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0324;
					}
					CS_0024_003C_003E8__locals53.ViewData = CS_0024_003C_003E8__locals53.OpenParam as DangoAbyssInsSelectViewData;
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals53.DangoRewardLayout = new GenericLayout<DangoScrollItem, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals53.GetHorizontalLayout(10), CS_0024_003C_003E8__locals53.InitItem);
					CS_0024_003C_003E8__locals53.ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)CS_0024_003C_003E8__locals53.GetHorizontalLayout(12), CS_0024_003C_003E8__locals53.InitCommonGridItem);
					CS_0024_003C_003E8__locals53.PanelLock = new FunctionalPanelConditionLock();
					list.Add(CS_0024_003C_003E8__locals53.PanelLock.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals53.GetItem(20)).GetOwner()));
					CS_0024_003C_003E8__locals53.FriendRankBtnItem = new AbyssButtonItem();
					list.Add(CS_0024_003C_003E8__locals53.FriendRankBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals53.GetItem(4)).GetOwner()));
					CS_0024_003C_003E8__locals53.FriendRankBtnItem.BindClickCallBack(() =>
					{
						//IL_001a: Unknown result type (might be due to invalid IL or missing references)
						//IL_001f: Unknown result type (might be due to invalid IL or missing references)
						AbyssInst value2 = CS_0024_003C_003E8__locals53.ViewData.AbyssDataList[CS_0024_003C_003E8__locals53.CurrentSelectedIndex].GetConfig().Value;
						int id = value2.Id;
						DangoAbyssController.Instance.OpenAbyssRankView(id);
					});
					CS_0024_003C_003E8__locals53.LimitRewardBtnItem = new AbyssButtonItem();
					list.Add(CS_0024_003C_003E8__locals53.LimitRewardBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals53.GetItem(5)).GetOwner()));
					CS_0024_003C_003E8__locals53.LimitRewardBtnItem.BindClickCallBack(() =>
					{
						DangoAbyssController.Instance.OpenAbyssLimitRewardView();
					});
					CS_0024_003C_003E8__locals53.ActivityRewardBtnItem = new AbyssButtonItem();
					list.Add(CS_0024_003C_003E8__locals53.ActivityRewardBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals53.GetItem(6)).GetOwner()));
					CS_0024_003C_003E8__locals53.ActivityRewardBtnItem.BindClickCallBack(() =>
					{
						DangoAbyssController.Instance.OpenAbyssRewardView();
					});
					CS_0024_003C_003E8__locals53.ConfirmBtn1 = new ButtonItem();
					CS_0024_003C_003E8__locals53.ConfirmBtn1.SetFunction(CS_0024_003C_003E8__locals53.OnConfirm1BtnClick);
					list.Add(CS_0024_003C_003E8__locals53.ConfirmBtn1.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals53.GetItem(17)).GetOwner()));
					CS_0024_003C_003E8__locals53.ConfirmBtn2 = new ButtonItem();
					CS_0024_003C_003E8__locals53.ConfirmBtn2.SetFunction(CS_0024_003C_003E8__locals53.OnConfirmB2tnClick);
					list.Add(CS_0024_003C_003E8__locals53.ConfirmBtn2.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals53.GetItem(18)).GetOwner()));
					CS_0024_003C_003E8__locals53.MatchingCountDownItem = new InstanceDungeonMatchingCountDown();
					list.Add(CS_0024_003C_003E8__locals53.MatchingCountDownItem.CreateByResourceIdAsync("UiItem_OnlineApplyUILayer_Prefab", CS_0024_003C_003E8__locals53.GetItem(21)));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				CS_0024_003C_003E8__locals53.CurrencyItem = new CommonCurrencyItem();
				_003Cid_003E5__2 = DangoAbyssConfig.Instance.GetAbyssKeyItemId();
				val2 = CS_0024_003C_003E8__locals53.CurrencyItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals53.GetItem(22)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_0324;
				IL_0324:
				val.GetResult();
				CS_0024_003C_003E8__locals53.CurrencyItem.RefreshTemp(_003Cid_003E5__2.Value);
				CS_0024_003C_003E8__locals53.CurrencyItem.SetUiActive(visibility: false);
				UUIItem? originalItem = CS_0024_003C_003E8__locals53.MatchingCountDownItem.GetOriginalItem();
				if (originalItem != null)
				{
					originalItem.SetAnchorOffsetY(-98f);
				}
				CS_0024_003C_003E8__locals53.MatchingCountDownItem.SetUiActive(visibility: false);
				CS_0024_003C_003E8__locals53.DangoWorldQuestItem = new DangoWorldQuestItem();
				CS_0024_003C_003E8__locals53.DangoWorldQuestItem.Init(CS_0024_003C_003E8__locals53.GetScrollViewWithScrollbar(26), CS_0024_003C_003E8__locals53.GetItem(27));
				int currentCanSelectChallengeId = CS_0024_003C_003E8__locals53.ViewData.ActivityData.GetCurrentCanSelectChallengeId();
				int num2 = -1;
				for (int num3 = 0; num3 < CS_0024_003C_003E8__locals53.ViewData.AbyssDataList.Length; num3++)
				{
					AbyssInst value = CS_0024_003C_003E8__locals53.ViewData.AbyssDataList[num3].GetConfig().Value;
					if (value.Id == currentCanSelectChallengeId)
					{
						num2 = num3;
						break;
					}
				}
				CS_0024_003C_003E8__locals53.CurrentSelectedIndex = ((num2 != -1) ? num2 : 0);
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

	private const string ENTRANCELOOP = "DangoAbyssLoop2";

	private const int MATCHING_ITEM_OFFSET = -98;

	private InstanceDungeonMatchingCountDown? MatchingCountDownItem;

	private CommonCurrencyItem? CurrencyItem;

	private DangoAbyssInsSelectViewData? ViewData;

	private int CurrentSelectedIndex;

	private FunctionalPanelConditionLock? PanelLock;

	private AbyssButtonItem? FriendRankBtnItem;

	private AbyssButtonItem? LimitRewardBtnItem;

	private AbyssButtonItem? ActivityRewardBtnItem;

	private ButtonItem? ConfirmBtn1;

	private ButtonItem? ConfirmBtn2;

	private GenericLayout<DangoScrollItem, int>? DangoRewardLayout;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? ItemLayout;

	private DangoWorldQuestItem? DangoWorldQuestItem;

	public DangoAbyssInsSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIHorizontalLayout)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIHorizontalLayout)),
			(13, typeof(UUIItem)),
			(14, typeof(UUITexture)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIScrollViewWithScrollbarComponent)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIItem)),
			(30, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnCloseBtnClick)),
			(2, new Action(OnBtnBackClick)),
			(3, new Action(OnBtnNextClick))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Add(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
		EventSystem.Instance.Add(EEventName.OnAbyssUnlockChallengeStateUpdate, (Action)OnAbyssUnlockChallengeStateUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnMatchingChange, (Action)OnMatchingChange);
		EventSystem.Instance.Remove(EEventName.OnMatchingBegin, (Action)OnMatchingBegin);
		EventSystem.Instance.Remove(EEventName.OnAbyssUnlockChallengeStateUpdate, (Action)OnAbyssUnlockChallengeStateUpdate);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnConfirmB2tnClick(int _)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Invalid comparison between Unknown and I4
		DangoAbyssModel instance = DangoAbyssModel.Instance;
		AbyssInst value = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
		if (!instance.GetAbyssUnLockState(value.Id))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.AbyssUnlockTip);
			value = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
			Dictionary<int, int> dictionary = value.ConsumeItem();
			if (dictionary.Count > 0)
			{
				int key = new List<int>(dictionary.Keys)[0];
				int num = dictionary[key];
				confirmBoxDataNew.SetTextArgs(num.ToString());
				confirmBoxDataNew.FunctionMap.Add(2, () =>
				{
					//IL_001f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0024: Unknown result type (might be due to invalid IL or missing references)
					DangoAbyssController instance2 = DangoAbyssController.Instance;
					AbyssInst value3 = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
					instance2.RequestChallengeUnlock(value3.Id);
				});
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
		}
		else
		{
			value = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
			int id = value.Id;
			value = ViewData.ActivityData.GetAbyssChallengeDataById(id).GetConfig().Value;
			int instId = value.InstId;
			InstanceDungeon value2 = InstanceDungeonConfig.Instance.GetConfig(instId).Value;
			InstOnlineType onlineType = value2.OnlineType;
			if (!GameModeModel.Instance.IsMulti || (int)onlineType == 1)
			{
				OnClickSingle();
			}
			else
			{
				OnClickMultiple();
			}
		}
	}

	private void OnConfirm1BtnClick(int _)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		DangoAbyssModel instance = DangoAbyssModel.Instance;
		AbyssInst value = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
		if (!instance.GetAbyssUnLockState(value.Id))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.AbyssUnlockTip);
			value = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
			Dictionary<int, int> dictionary = value.ConsumeItem();
			if (dictionary.Count > 0)
			{
				int key = new List<int>(dictionary.Keys)[0];
				int num = dictionary[key];
				confirmBoxDataNew.SetTextArgs(num.ToString());
				confirmBoxDataNew.FunctionMap.Add(2, () =>
				{
					//IL_001f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0024: Unknown result type (might be due to invalid IL or missing references)
					DangoAbyssController instance2 = DangoAbyssController.Instance;
					AbyssInst value2 = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
					instance2.RequestChallengeUnlock(value2.Id);
				});
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
		}
		else
		{
			OnClickMatch();
		}
	}

	private void OnClickMatch()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!OnlineController.Instance.ShowTipsWhenOnlineDisabled(new EDisableOnlineType[1] { EDisableOnlineType.TrialRole }))
		{
			return;
		}
		AbyssInst value = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
		int challengeId = value.InstId;
		int instEntranceId = value.InstEntranceId;
		InstanceDungeonEntranceModel.Instance.EntranceId = instEntranceId;
		BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
		MatchingCountDownItem.BindOnStopTimer(() => InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching);
		if (!FunctionModel.Instance.IsOpen(10021))
		{
			ScrollingTipsController.Instance.ShowTipsById("IsNotOpenOnline");
		}
		else if (InstanceDungeonController.Instance.IsForbidDungeon(challengeId))
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
		}
		else if (GameModeModel.Instance.IsMulti)
		{
			int currentTeamSize = OnlineModel.Instance.GetCurrentTeamSize();
			if (currentTeamSize <= 1)
			{
				InstanceDungeonEntranceController.Instance.StartMatchRequest(challengeId);
			}
			else if (currentTeamSize < OnlineModel.Instance.TeamMaxSize)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.InstanceDungeonMatchStart);
				Action value2 = () =>
				{
					InstanceDungeonEntranceController.Instance.StartMatchRequest(challengeId, inviteTeamWorld: true);
				};
				Action value3 = () =>
				{
					InstanceDungeonEntranceController.Instance.StartMatchRequest(challengeId);
				};
				confirmBoxDataNew.IsEscViewTriggerCallBack = false;
				confirmBoxDataNew.FunctionMap.Add(2, value2);
				confirmBoxDataNew.FunctionMap.Add(1, value3);
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsById("CanNotMatching");
			}
		}
		else
		{
			InstanceDungeonEntranceController.Instance.StartMatchRequest(challengeId);
		}
	}

	private void OnClickSingle()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel.Instance.Context.SetMultiEntry(value: false);
		AbyssInst value = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
		int id = value.Id;
		DangoAbyssModel instance = DangoAbyssModel.Instance;
		value = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
		instance.CurrentSelectEntranceId = value.InstEntranceId;
		DangoAbyssModel.Instance.CurrentSelectChallengeId = id;
		DangoAbyssController.Instance.StartAbyssChallenge(id);
	}

	private void OnClickMultiple()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		AbyssInst value = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
		int challengeId = value.InstId;
		int instEntranceId = value.InstEntranceId;
		InstanceDungeonEntranceModel.Instance.EntranceId = instEntranceId;
		if (!GameModeModel.Instance.IsMulti)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)28, "非联机下无法进行组队挑战，请联系程序查BUG", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
		InstanceDungeonEntranceModel.Instance.SetMatchingId(challengeId);
		if (OnlineModel.Instance.GetCurrentTeamSize() <= 1)
		{
			InstanceDungeonEntranceController.Instance.TeamChallengeRequest(challengeId, isInviteTeammate: false);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.InstanceDungeonMultiStart);
		Action value2 = () =>
		{
			InstanceDungeonEntranceController.Instance.TeamChallengeRequest(challengeId, isInviteTeammate: true);
		};
		Action value3 = () =>
		{
			InstanceDungeonEntranceController.Instance.TeamChallengeRequest(challengeId, isInviteTeammate: false);
		};
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap.Add(2, value2);
		confirmBoxDataNew.FunctionMap.Add(1, value3);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected override void OnAfterShow()
	{
		MatchingCountDownItem.BindOnClickBtnCancelMatching(() =>
		{
			InstanceDungeonEntranceController.Instance.CancelMatchRequest();
		});
		MatchingCountDownItem.BindOnAfterCloseAnimation((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				SetMatchingItemActive(state: false);
			}
		});
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Matching)
		{
			SetMatchingItemActive(state: true);
			MatchingCountDownItem?.PlayAnimation("Start");
			MatchingCountDownItem.StartTimer();
		}
	}

	public void RefreshRedDot()
	{
		LimitRewardBtnItem?.BindRedDot(ERedDotName.RedDotDangoLimitReward, ViewData?.ActivityData?.Id);
		ActivityRewardBtnItem?.BindRedDot(ERedDotName.RedDotDangoCommonReward, ViewData?.ActivityData?.Id);
		FriendRankBtnItem?.SetRedDotVisible(visible: false);
	}

	private void UnbindRedDot()
	{
		LimitRewardBtnItem?.UnBindRedDot();
		ActivityRewardBtnItem?.UnBindRedDot();
	}

	private DangoScrollItem InitItem()
	{
		return new DangoScrollItem();
	}

	public CommonItemSmallItemGrid InitCommonGridItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnBtnBackClick()
	{
		PlaySequence("PreLeft");
		CurrentSelectedIndex--;
		RefreshView();
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Default)
		{
			MatchingCountDownItem?.PlayAnimation("Close");
			MatchingCountDownItem?.SetUiActive(visibility: false);
		}
	}

	private void OnBtnNextClick()
	{
		PlaySequence("PreRight");
		CurrentSelectedIndex++;
		RefreshView();
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() == EInstanceMatchState.Default)
		{
			MatchingCountDownItem?.PlayAnimation("Close");
			MatchingCountDownItem?.SetUiActive(visibility: false);
		}
	}

	protected override void OnBeforeShow()
	{
		DangoWorldQuestItem?.Refresh();
		DangoAbyssModel.Instance.SetInAbyssFlow(value: false);
		UiCameraModel.Instance.PushCameraHandleByHandleName("DangoAbyssLoop2", blend: true, playSequence: true, "1001");
		DangoAbyssModel.Instance.SetInAbyssFlow(value: false);
		RefreshView();
		RefreshRedDot();
	}

	protected override void OnBeforeHide()
	{
		UnbindRedDot();
	}

	private void RefreshView()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		AbyssInst value = ViewData.AbyssDataList[CurrentSelectedIndex].GetConfig().Value;
		int id = value.Id;
		RefreshTitleByChallengeId(id);
		RefreshSubTitleByChallengeId(id);
		RefreshDescByChallengeId(id);
		RefreshDangoRewardByChallengeId(id);
		RefreshRewardItemLayout(id);
		RefreshConsumeInfoByChallengeId(id);
		RefreshButtonVisible(id);
		RefreshButtonRedDot(id);
		RefreshInActiveItemVisible(id);
		RefreshUnlockDescription(id);
		RefreshRankItemShowState(id);
		RefreshChangeIndexBtnVisible(ViewData);
		RefreshLimitItemShowState(ViewData);
		RefreshRewardProgressText(ViewData);
		RefreshGoalLayout();
		RefreshInsNameText(id);
		RefreshSceneNiagaraByCurrentChallenge(id);
		RefreshMaxProgressByChallengeId(id);
	}

	private void RefreshInsNameText(int challengeId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ViewData.ActivityData.GetAbyssChallengeDataById(challengeId).GetConfig();
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			AbyssInst value = config.Value;
			instance.SetLocalTextNew(text, value.Title);
		}
	}

	private void RefreshSceneNiagaraByCurrentChallenge(int challengeId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("shenyuan").Value, (ECollectActorType)1);
		if (actorWithTag == null || !((UnrealObject)actorWithTag).IsValid())
		{
			return;
		}
		if (challengeId != 0)
		{
			AbyssInst value = DangoAbyssConfig.Instance.GetDangoAbyssInstById(challengeId).Value;
			FColor val = FColor.FromHex(value.AbyssColor);
			FLinearColor val2 = FLinearColor.FromSRGBColor(ref val);
			UActorComponent componentByClass = actorWithTag.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UNiagaraComponent.StaticClass()));
			UActorComponent obj = ((componentByClass is UNiagaraComponent) ? componentByClass : null);
			if (obj != null)
			{
				((UNiagaraComponent)obj).SetNiagaraVariableLinearColor("Color", ref val2);
			}
		}
	}

	private void RefreshRankItemShowState(int challengeId)
	{
		bool rankOpen = DangoAbyssModel.Instance.GetRankOpen();
		FriendRankBtnItem?.SetActive(rankOpen);
	}

	private void RefreshLimitItemShowState(DangoAbyssInsSelectViewData data)
	{
		DangoAbyssActivityData activityData = data.ActivityData;
		bool flag = activityData.CheckInLimitTime();
		GetItem(5).SetUIActive(flag);
		if (flag)
		{
			string remainTimeText = activityData.GetRemainTimeText();
			LimitRewardBtnItem?.SetNumText(remainTimeText);
		}
	}

	private void RefreshRewardProgressText(DangoAbyssInsSelectViewData data)
	{
		string rewardFinishProgressText = data.ActivityData.GetRewardFinishProgressText();
		ActivityRewardBtnItem?.SetNumText(rewardFinishProgressText);
	}

	private void RefreshChangeIndexBtnVisible(DangoAbyssInsSelectViewData data)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = data.AbyssDataList.Length > 1;
		if (CurrentSelectedIndex == 0)
		{
			((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
		}
		else
		{
			((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(uIActive);
		}
		if (CurrentSelectedIndex == data.AbyssDataList.Length - 1)
		{
			((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
		}
		else
		{
			((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private void RefreshTitleByChallengeId(int challengeId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ViewData.ActivityData.GetAbyssChallengeDataById(challengeId).GetConfig();
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(7);
			AbyssInst value = config.Value;
			instance.SetLocalTextNew(text, value.Title);
		}
	}

	private void RefreshSubTitleByChallengeId(int challengeId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ViewData.ActivityData.GetAbyssChallengeDataById(challengeId).GetConfig();
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(8);
			AbyssInst value = config.Value;
			instance.SetLocalTextNew(text, value.SubTitle);
		}
	}

	private void RefreshDescByChallengeId(int challengeId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ViewData.ActivityData.GetAbyssChallengeDataById(challengeId).GetConfig();
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(9);
			AbyssInst value = config.Value;
			instance.SetLocalTextNew(text, value.Desc);
		}
	}

	private void RefreshDangoRewardByChallengeId(int challengeId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ViewData.ActivityData.GetAbyssChallengeDataById(challengeId).GetConfig();
		if (config.HasValue)
		{
			GenericLayout<DangoScrollItem, int>? dangoRewardLayout = DangoRewardLayout;
			AbyssInst value = config.Value;
			dangoRewardLayout.RefreshByData(value.UnlockLittleRole());
			UUIItem? item = GetItem(28);
			value = config.Value;
			item.SetUIActive(value.UnlockLittleRole().Length != 0);
		}
	}

	private void RefreshMaxProgressByChallengeId(int challengeId)
	{
		bool challengeButtonCanShow = GetChallengeButtonCanShow(challengeId);
		GetItem(29).SetUIActive(challengeButtonCanShow);
		if (challengeButtonCanShow)
		{
			int abyssMaxProgress = DangoAbyssModel.Instance.GetAbyssMaxProgress(challengeId);
			GetText(30).SetText(StringUtils.Format("{0}%", new string[1] { abyssMaxProgress.ToString("F0") }), true);
		}
	}

	private void RefreshRewardItemLayout(int challengeId)
	{
		TItem[] reward = ViewData.ActivityData.GetAbyssChallengeDataById(challengeId).GetReward();
		ItemLayout.RefreshByData(reward);
	}

	private void RefreshConsumeInfoByChallengeId(int challengeId)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !DangoAbyssModel.Instance.GetAbyssUnLockState(challengeId);
		GetItem(24).SetUIActive(flag);
		Nullable config = ViewData.ActivityData.GetAbyssChallengeDataById(challengeId).GetConfig();
		if (config.HasValue & flag)
		{
			AbyssInst value = config.Value;
			Dictionary<int, int> dictionary = value.ConsumeItem();
			if (dictionary.Count > 0)
			{
				int num = new List<int>(dictionary.Keys)[0];
				int num2 = dictionary[num];
				Nullable config2 = ItemConfig.Instance.GetConfig(num);
				ItemInfo value2 = config2.Value;
				SetTextureByPath(value2.Icon, GetTexture(14));
				GetText(16).SetText(num2.ToString(), true);
			}
		}
	}

	private bool GetChallengeButtonCanShow(int challengeId)
	{
		bool canChallenge = ViewData.ActivityData.GetAbyssChallengeDataById(challengeId).GetCanChallenge();
		bool abyssPreChallengeFinishState = DangoAbyssModel.Instance.GetAbyssPreChallengeFinishState(challengeId);
		bool abyssConditionFinishState = DangoAbyssModel.Instance.GetAbyssConditionFinishState(challengeId);
		bool abyssTimeLimitState = DangoAbyssModel.Instance.GetAbyssTimeLimitState(challengeId);
		return canChallenge & abyssPreChallengeFinishState & abyssConditionFinishState & abyssTimeLimitState;
	}

	private void RefreshButtonVisible(int challengeId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		bool challengeButtonCanShow = GetChallengeButtonCanShow(challengeId);
		AbyssInst value = ViewData.ActivityData.GetAbyssChallengeDataById(challengeId).GetConfig().Value;
		int instId = value.InstId;
		InstanceDungeon value2 = InstanceDungeonConfig.Instance.GetConfig(instId).Value;
		InstOnlineType onlineType = value2.OnlineType;
		if (GameModeModel.Instance.IsMulti && !OnlineModel.Instance.GetIsMyTeam())
		{
			ConfirmBtn1.SetActive(visibility: false);
			ConfirmBtn2.SetActive(visibility: false);
			return;
		}
		bool flag = false;
		flag = (int)onlineType != 1 && ((int)onlineType != 2 || true);
		ConfirmBtn1.SetActive(flag & challengeButtonCanShow);
		ConfirmBtn2.SetActive(challengeButtonCanShow);
		if ((int)onlineType == 0 && GameModeModel.Instance.IsMulti)
		{
			ConfirmBtn2?.SetLocalTextNew("AbyssMPChallenge");
		}
		else
		{
			ConfirmBtn2?.SetLocalTextNew("AbyssSoloChallenge");
		}
		bool p = flag & challengeButtonCanShow;
		EventSystem.Instance.Emit(EEventName.OnAbyssTeamBtnVisibleRefresh, p);
	}

	private void RefreshButtonRedDot(int challengeId)
	{
		ConfirmBtn1?.SetRedDotVisible(bVisible: false);
		ConfirmBtn2?.SetRedDotVisible(bVisible: false);
	}

	private void RefreshInActiveItemVisible(int challengeId)
	{
		bool canChallenge = ViewData.ActivityData.GetAbyssChallengeDataById(challengeId).GetCanChallenge();
		bool abyssPreChallengeFinishState = DangoAbyssModel.Instance.GetAbyssPreChallengeFinishState(challengeId);
		bool abyssConditionFinishState = DangoAbyssModel.Instance.GetAbyssConditionFinishState(challengeId);
		bool abyssTimeLimitState = DangoAbyssModel.Instance.GetAbyssTimeLimitState(challengeId);
		PanelLock?.SetActive(!canChallenge || !abyssTimeLimitState || !abyssPreChallengeFinishState || !abyssConditionFinishState);
	}

	private void RefreshUnlockDescription(int challengeId)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (!DangoAbyssModel.Instance.GetAbyssPreChallengeFinishState(challengeId))
		{
			PanelLock?.SetTextByTextId("AbyssNeedPreChallengeFinish");
			return;
		}
		if (!DangoAbyssModel.Instance.GetAbyssConditionFinishState(challengeId))
		{
			Nullable config = ViewData.ActivityData.GetAbyssChallengeDataById(challengeId).GetConfig();
			if (config.HasValue)
			{
				AbyssInst value = config.Value;
				string unLockDesc = value.UnLockDesc;
				if (unLockDesc != "")
				{
					PanelLock?.SetTextByTextId(unLockDesc);
					return;
				}
			}
		}
		if (!DangoAbyssModel.Instance.GetAbyssTimeLimitState(challengeId))
		{
			string abyssUnlockTimeText = DangoAbyssModel.Instance.GetAbyssUnlockTimeText(challengeId);
			string textByText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("AbyssUnlockTime", (string)null), new string[1] { abyssUnlockTimeText });
			PanelLock?.SetTextByText(textByText);
		}
	}

	private void OnMatchingChange()
	{
		switch (InstanceDungeonEntranceModel.Instance.GetMatchingState())
		{
		case EInstanceMatchState.MatchConfirm:
			MatchingCountDownItem?.PlayAnimation("Finish");
			UiManager.Instance.OpenView(EUiViewName.OnlineInstanceMatchTips);
			break;
		case EInstanceMatchState.Default:
			MatchingCountDownItem?.PlayAnimation("Close");
			break;
		case EInstanceMatchState.Matching:
			ScrollingTipsController.Instance.ShowTipsById("MatchingOtherCancel");
			MatchingCountDownItem?.PlayAnimation("Start");
			SetMatchingItemActive(state: true);
			BeginMatching();
			break;
		case EInstanceMatchState.ConfirmToReady:
			SetMatchingItemActive(state: false);
			BattleTeamModel.Instance.Context.SetMultiEntry(value: true);
			if (UiManager.Instance.IsViewOpen(EUiViewName.InstanceDungeonMonsterPreView))
			{
				UiManager.Instance.CloseView(EUiViewName.InstanceDungeonMonsterPreView);
			}
			FormationController.Instance.OpenBattleTeamView(InstanceDungeonEntranceModel.Instance.GetMatchingId(), isMulti: true);
			EventSystem.Instance.Emit(EEventName.OnEnterTeam);
			break;
		case EInstanceMatchState.Waiting:
			break;
		}
	}

	private void OnAbyssUnlockChallengeStateUpdate()
	{
		RefreshView();
	}

	private void OnMatchingBegin()
	{
		SetMatchingItemActive(state: true);
		MatchingCountDownItem?.PlayAnimation("Start");
		MatchingCountDownItem?.BindOnStopTimer(() => InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Matching);
		BeginMatching();
	}

	private void SetMatchingItemActive(bool state)
	{
		GetItem(19).SetUIActive(state);
		GetItem(25).SetUIActive(!state);
	}

	private void BeginMatching()
	{
		MatchingCountDownItem.SetMatchingTime(0);
		MatchingCountDownItem.StartTimer();
	}

	private void RefreshGoalLayout()
	{
		List<Quest> questsByTypeAndSubType = QuestNewModel.Instance.GetQuestsByTypeAndSubType(10, 1);
		List<GoalPanelData> list = new List<GoalPanelData>();
		foreach (Quest item in questsByTypeAndSubType)
		{
			GoalPanelData goalPanelData = new GoalPanelData();
			string questName = QuestNewModel.Instance.GetQuestName(item.Id);
			goalPanelData.Title = questName;
			list.Add(goalPanelData);
		}
	}

	protected override void OnBeforeDestroy()
	{
		CurrencyItem?.Destroy();
		DangoWorldQuestItem?.Clear();
	}
}

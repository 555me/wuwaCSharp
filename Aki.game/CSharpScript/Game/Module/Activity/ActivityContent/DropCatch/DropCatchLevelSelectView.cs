using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class DropCatchLevelSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchLevelSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchLevelSelectView dropCatchLevelSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dropCatchLevelSelectView.RoleView = new DropCatchGameplayRoleView();
					UniTask val = dropCatchLevelSelectView.RoleView.CreateThenShowByActorAsync(((UActorComponent)dropCatchLevelSelectView.GetItem(19)).GetOwner());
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateRoleInfo_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchLevelSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchLevelSelectView dropCatchLevelSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c5;
				}
				if (dropCatchLevelSelectView.RoleView != null)
				{
					Nullable dropCatchGameplayById = DropCatchConfig.Instance.GetDropCatchGameplayById(dropCatchLevelSelectView.CurLevelCfgId);
					if (dropCatchGameplayById.HasValue)
					{
						IDropCatchGameplayRoleViewParams dropCatchGameplayRoleViewParams = new IDropCatchGameplayRoleViewParams();
						DropCatchGameplay value = dropCatchGameplayById.Value;
						dropCatchGameplayRoleViewParams.RoleId = value.RoleId;
						IDropCatchGameplayRoleViewParams openParam = dropCatchGameplayRoleViewParams;
						dropCatchLevelSelectView.RoleView.OpenParam = openParam;
						UniTask val2 = dropCatchLevelSelectView.RoleView.RefreshSpine();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateRoleInfo_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_00c5;
					}
				}
				goto end_IL_000e;
				IL_00c5:
				val.GetResult();
				dropCatchLevelSelectView.RoleView.PlayAnimation(EDropCatchRoleAnimState.IdleBowlLeft);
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

	protected DropCatchActivityData? Data;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<DropCatchLevelItem, IDropCatchLevelItemData>? LevelScrollView;

	private GenericLayout<DropCatchRewardPreviewItem, IDropCatchRewardPreviewData>? PreviewLayout;

	private int CurLevelCfgId;

	private int CurLevelIndex;

	private readonly List<IDropCatchLevelItemData> LevelDataList = new List<IDropCatchLevelItemData>();

	private TimerHandle? CountdownTimerHandle;

	private LevelSequencePlayer? SequencePlayer;

	private DropCatchGameplayRoleView? RoleView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIArtText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUITexture)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIScrollViewWithScrollbarComponent)),
			(18, typeof(USpineSkeletonAnimationComponent)),
			(19, typeof(UUIItem)),
			(20, typeof(UUITexture)),
			(21, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnClickChallenge)),
			(9, new Action(OnClickCustom))
		};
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

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		InitCaption();
		LevelScrollView = new GenericScrollViewNew<DropCatchLevelItem, IDropCatchLevelItemData>(GetScrollViewWithScrollbar(17), InitLevelItem);
		PreviewLayout = new GenericLayout<DropCatchRewardPreviewItem, IDropCatchRewardPreviewData>((UUILayoutBase)(object)GetVerticalLayout(3), InitPreviewItem);
		GetSpine(18).SetAnimation(0, EDropCatchRobotAnimState.IdleRight.ToEnumString(), true);
	}

	protected override void OnBeforeShow()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Data = ActivityModel.Instance.GetActivityById(DropCatchActivityController.Instance.ActivityId) as DropCatchActivityData;
		CaptionItem?.SetTitle(Data?.GetTitle());
		CurLevelCfgId = Data?.GetDefaultOpenCfgId() ?? 0;
		RefreshLevelItems();
		UpdateCurLevelContent();
		UniTaskExtensions.Forget(UpdateRoleInfo());
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.DropCatchActivityRewardUpdate, (Action)UpdateCurLevelContent);
		EventSystem.Instance.Add(EEventName.ActivityCrossDayRefresh, (Action)UpdateCurLevelContent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DropCatchActivityRewardUpdate, (Action)UpdateCurLevelContent);
		EventSystem.Instance.Remove(EEventName.ActivityCrossDayRefresh, (Action)UpdateCurLevelContent);
	}

	protected override void OnBeforeHide()
	{
		ClearCountdownTimer();
	}

	[AsyncStateMachine(typeof(_003CUpdateRoleInfo_003Ed__18))]
	private UniTask UpdateRoleInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateRoleInfo_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateRoleInfo_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickChallenge()
	{
		DropCatchActivityData? data = Data;
		if (data != null && data.CheckIfClose())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_ErrCoinCatchNotOpen");
		}
		else if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Trapdefence_NoOlineTpye");
		}
		else
		{
			DropCatchGameplayController.Instance.StartGameplay(CurLevelCfgId);
		}
	}

	private void OnClickCustom()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropCatchGameplayById = DropCatchConfig.Instance.GetDropCatchGameplayById(CurLevelCfgId);
		if (dropCatchGameplayById.HasValue)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			DropCatchGameplay value = dropCatchGameplayById.Value;
			dictionary.Add("OpenRoleConfigId", value.RoleId);
			Dictionary<string, object> param = dictionary;
			UiManager.Instance.OpenView(EUiViewName.DropCatchRoleDetailView, param);
		}
	}

	private void UpdateCurLevelContent()
	{
		RefreshLevelItems();
		SwitchContent(CurLevelCfgId);
	}

	private void InitCaption()
	{
		UUIItem item = GetItem(0);
		if (item != null)
		{
			CaptionItem = new PopupCaptionItem(item);
			CaptionItem.SetCloseCallBack(() =>
			{
				CloseMe();
			});
			CaptionItem?.SetHelpCallBack(OnClickMoreButton);
		}
	}

	private DropCatchLevelItem InitLevelItem()
	{
		DropCatchLevelItem dropCatchLevelItem = new DropCatchLevelItem();
		dropCatchLevelItem.SetClickCallback(OnLevelItemClick);
		return dropCatchLevelItem;
	}

	private DropCatchRewardPreviewItem InitPreviewItem()
	{
		DropCatchRewardPreviewItem dropCatchRewardPreviewItem = new DropCatchRewardPreviewItem();
		dropCatchRewardPreviewItem.SetClickCallback(OnPreviewItemClick);
		return dropCatchRewardPreviewItem;
	}

	private void OnClickMoreButton()
	{
		int? num = Data?.GetHelpId();
		HelpController.Instance.OpenHelpById(num.GetValueOrDefault());
	}

	private void OnPreviewItemClick(int _)
	{
		DropCatchActivityData? data = Data;
		if (data != null && data.CheckIfClose())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_ErrCoinCatchNotOpen");
		}
		else
		{
			DropCatchActivityController.Instance.RequestLevelReward(CurLevelCfgId);
		}
	}

	private void OnLevelItemClick(int cfgId, int index)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		CurLevelCfgId = cfgId;
		CurLevelIndex = index;
		LevelScrollView?.SelectGridProxy(CurLevelIndex);
		UUIItem val = LevelScrollView?.GetItemByIndex(CurLevelIndex);
		if (val != null)
		{
			LevelScrollView?.LateScrollTo(val);
		}
		SwitchContent(CurLevelCfgId);
		SequencePlayer.PlayOrReplaySequenceByName("Switch");
		UniTaskExtensions.Forget(UpdateRoleInfo());
	}

	private void RefreshLevelItems()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DropCatchGameplay> dropCatchGameplayByActivityId = DropCatchConfig.Instance.GetDropCatchGameplayByActivityId(Data.Id);
		if (dropCatchGameplayByActivityId == null || dropCatchGameplayByActivityId.Count == 0)
		{
			return;
		}
		LevelDataList.Clear();
		CurLevelIndex = 0;
		for (int i = 0; i < dropCatchGameplayByActivityId.Count; i++)
		{
			DropCatchGameplay val = dropCatchGameplayByActivityId[i];
			DropCatchLevelData dropCatchLevelData = Data?.GetLevelData(val.Id);
			if (dropCatchLevelData == null)
			{
				continue;
			}
			EDropCatchLevelState value = EDropCatchLevelState.Lock;
			if (dropCatchLevelData.IsAllRewarded)
			{
				value = EDropCatchLevelState.Rewarded;
			}
			else if (dropCatchLevelData.IsUnlock)
			{
				if (i > 0)
				{
					DropCatchLevelData lastLevelData = Data.GetLastLevelData(val.Id);
					if (lastLevelData != null && lastLevelData.HasAnyStar)
					{
						value = EDropCatchLevelState.Unlock;
					}
				}
				else
				{
					value = EDropCatchLevelState.Unlock;
				}
			}
			DropCatchLevelItemData item = new DropCatchLevelItemData
			{
				CfgId = val.Id,
				HasRedPoint = dropCatchLevelData.CanReceiveReward,
				State = value
			};
			if (CurLevelCfgId == val.Id)
			{
				CurLevelIndex = i;
			}
			LevelDataList.Add(item);
		}
		LevelScrollView?.RefreshByData(LevelDataList, () =>
		{
			LevelScrollView?.SelectGridProxy(CurLevelIndex);
			UUIItem val2 = LevelScrollView?.GetItemByIndex(CurLevelIndex);
			if (val2 != null)
			{
				LevelScrollView?.LateScrollTo(val2);
			}
		});
	}

	private void SwitchContent(int cfgId)
	{
		RefreshCenterContent();
		RefreshPreviewContent(cfgId);
	}

	private IDropCatchLevelItemData? GetCurShowLevelInfo()
	{
		if (LevelDataList != null && CurLevelIndex < LevelDataList.Count)
		{
			return LevelDataList[CurLevelIndex];
		}
		return null;
	}

	private void RefreshCenterContent()
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		ClearCountdownTimer();
		IDropCatchLevelItemData curShowLevelInfo = GetCurShowLevelInfo();
		if (curShowLevelInfo == null)
		{
			return;
		}
		DropCatchLevelData dropCatchLevelData = Data?.GetLevelData(curShowLevelInfo.CfgId);
		if (dropCatchLevelData == null)
		{
			return;
		}
		GetArtText(5).SetText(dropCatchLevelData.HighestScore.ToString().PadLeft(5, '0'));
		bool flag = curShowLevelInfo.State == EDropCatchLevelState.Lock;
		bool flag2 = curShowLevelInfo.State == EDropCatchLevelState.Unlock;
		bool flag3 = curShowLevelInfo.State == EDropCatchLevelState.Rewarded;
		GetItem(14).SetUIActive(flag2 | flag3);
		GetItem(16).SetUIActive(flag);
		GetItem(11).SetUIActive(!flag);
		GetItem(8).SetUIActive(flag);
		GetItem(10).SetUIActive(flag);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(!flag);
		Nullable dropCatchGameplayById = DropCatchConfig.Instance.GetDropCatchGameplayById(curShowLevelInfo.CfgId);
		if (flag)
		{
			RefreshLockTips(curShowLevelInfo.CfgId);
		}
		if (!dropCatchGameplayById.HasValue)
		{
			return;
		}
		DropCatchActivityController instance = DropCatchActivityController.Instance;
		DropCatchGameplay value = dropCatchGameplayById.Value;
		bool flag4 = instance.IsNewRoleClicked(value.RoleId);
		GetItem(13).SetUIActive(!flag & flag4);
		UUIText? text = GetText(15);
		value = dropCatchGameplayById.Value;
		text.ShowTextNew(value.Desc);
		DropCatchConfig instance2 = DropCatchConfig.Instance;
		value = dropCatchGameplayById.Value;
		Nullable dropCatchRoleById = instance2.GetDropCatchRoleById(value.RoleId);
		if (dropCatchRoleById.HasValue)
		{
			DropCatchRole value2;
			if (flag)
			{
				GetText(6).ShowTextNew("CoinCatch_Character_UnlockName");
			}
			else
			{
				UUIText? text2 = GetText(6);
				value2 = dropCatchRoleById.Value;
				text2.ShowTextNew(value2.Name);
			}
			value2 = dropCatchRoleById.Value;
			SetTextureByPath(value2.RoleTexturePath, GetTexture(12));
			value2 = dropCatchRoleById.Value;
			SetTextureByPath(value2.SilhouettePath, GetTexture(20));
		}
	}

	private void RefreshPreviewContent(int cfgId)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropCatchGameplayById = DropCatchConfig.Instance.GetDropCatchGameplayById(cfgId);
		if (!dropCatchGameplayById.HasValue)
		{
			return;
		}
		DropCatchLevelData dropCatchLevelData = Data?.GetLevelData(cfgId);
		if (dropCatchLevelData == null)
		{
			return;
		}
		List<IDropCatchRewardPreviewData> list = new List<IDropCatchRewardPreviewData>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			DropCatchGameplay value = dropCatchGameplayById.Value;
			if (num2 >= value.RewardIds().Length)
			{
				break;
			}
			value = dropCatchGameplayById.Value;
			int id = value.RewardIds(num);
			Nullable dropCatchRewardById = DropCatchConfig.Instance.GetDropCatchRewardById(id);
			if (!dropCatchRewardById.HasValue)
			{
				return;
			}
			DropCatchRewardPreviewData dropCatchRewardPreviewData = new DropCatchRewardPreviewData();
			DropCatchReward value2 = dropCatchRewardById.Value;
			dropCatchRewardPreviewData.CfgId = value2.Id;
			dropCatchRewardPreviewData.State = dropCatchLevelData.GetTargetStarState(num);
			int num3 = num;
			value = dropCatchGameplayById.Value;
			dropCatchRewardPreviewData.IsLast = num3 == value.RewardIds().Length - 1;
			list.Add(dropCatchRewardPreviewData);
			num++;
		}
		PreviewLayout?.RefreshByData(list);
	}

	private void RefreshLockTips(int configId)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		DropCatchLevelData dropCatchLevelData = Data?.GetLevelData(configId);
		if (dropCatchLevelData == null)
		{
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = dropCatchLevelData.UnlockTime - serverTime;
		UpdateUnlockText(configId);
		if (num > 0.0)
		{
			CountdownTimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
			{
				UpdateUnlockText(configId);
			}), 1000f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void UpdateUnlockText(int configId)
	{
		string levelUnlockHintText = Data.GetLevelUnlockHintText(configId);
		if (levelUnlockHintText != null)
		{
			GetText(21).SetText(levelUnlockHintText, true);
		}
	}

	private void ClearCountdownTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(CountdownTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(CountdownTimerHandle);
		}
		CountdownTimerHandle = null;
	}
}

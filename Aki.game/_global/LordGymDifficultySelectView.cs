using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LordGymDifficultySelectView : UiViewBase
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int DifficultyLoopScrollView = 1;

		public const int DifficultyLoopItem = 2;

		public const int LordNameText = 3;

		public const int LordLevelText = 4;

		public const int DetailText = 5;

		public const int RewardScrollView = 6;

		public const int HistoryButton = 7;

		public const int HistoryText = 8;

		public const int WarningItem = 9;

		public const int StartChallengeButton = 10;

		public const int StartChallengeText = 11;

		public const int LockItem = 12;

		public const int ConditionText = 13;

		public const int BackBtn = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymDifficultySelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymDifficultySelectView lordGymDifficultySelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0197;
				}
				if (!(lordGymDifficultySelectView.OpenParam is ILordGymDifficultySelectViewParam lordGymDifficultySelectViewParam))
				{
					Log.Instance.Error((ELogModule)109, (ELogAuthor)44, "领主道馆打开错误, ILordGymDifficultySelectViewParam为空", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					lordGymDifficultySelectView.LordEntranceSetId = lordGymDifficultySelectViewParam.LordEntranceSetId;
					lordGymDifficultySelectView.LordEntranceId = lordGymDifficultySelectViewParam.LordEntranceId;
					if (ConfigLordGymEntranceSetById.GetConfig(lordGymDifficultySelectView.LordEntranceSetId, true).HasValue)
					{
						int[] lordGymEntranceList = LordGymModel.Instance.GetLordGymEntranceList(lordGymDifficultySelectView.LordEntranceId);
						if (lordGymEntranceList != null)
						{
							lordGymDifficultySelectView.LordList = new List<int>(lordGymEntranceList);
							UUILoopScrollViewComponent? loopScrollViewComponent = lordGymDifficultySelectView.GetLoopScrollViewComponent(1);
							AActor owner = ((UActorComponent)lordGymDifficultySelectView.GetItem(2)).GetOwner();
							lordGymDifficultySelectView.LordDifficultyScrollView = new LoopScrollView<LordGymDifficultyItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), lordGymDifficultySelectView.CreateDifficultyLoopItem, isAsync: true);
							lordGymDifficultySelectView.RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(lordGymDifficultySelectView.GetScrollViewWithScrollbar(6), lordGymDifficultySelectView.CreateRewardItem);
							lordGymDifficultySelectView.CaptionItem = new PopupCaptionItem();
							UniTask val2 = UniTask.WhenAll(new UniTask[2]
							{
								lordGymDifficultySelectView.LordDifficultyScrollView.RefreshByDataAsync(lordGymDifficultySelectView.LordList),
								lordGymDifficultySelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)lordGymDifficultySelectView.GetItem(0)).GetOwner())
							});
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
								return;
							}
							goto IL_0197;
						}
					}
				}
				goto end_IL_000e;
				IL_0197:
				val.GetResult();
				Nullable config = ConfigLordGymEntranceById.GetConfig(lordGymDifficultySelectView.LordEntranceId, true);
				PopupCaptionItem? captionItem = lordGymDifficultySelectView.CaptionItem;
				LordGymEntrance value = config.Value;
				captionItem.SetTitleByTextIdAndArgNew(value.EntranceTitle);
				lordGymDifficultySelectView.CaptionItem.SetHelpCallBack(lordGymDifficultySelectView.OnHelpBtnClick);
				lordGymDifficultySelectView.SetDefaultSelect();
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

	protected PopupCaptionItem? CaptionItem;

	protected int LordEntranceSetId;

	protected int LordEntranceId;

	protected List<int>? LordList;

	protected LoopScrollView<LordGymDifficultyItem, int>? LordDifficultyScrollView;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	protected int SelectedLordId;

	public LordGymDifficultySelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(10, new Action(OnStartChallengeButtonClick)),
			(7, new Action(OnHistoryButtonClick)),
			(14, new Action(OnCloseBtnClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandleLoadScene()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UiSceneManager.Instance.InitLordSkeletalHandle();
		LordGymController.Instance.CreateLordModelByEntranceId();
		UniTaskExtensions.Forget(LordGymController.Instance.LoadLordModelByEntranceId(LordEntranceId));
	}

	protected override void OnHandleReleaseScene()
	{
		UiSceneManager.Instance.DestroyLordSkeletalHandle();
	}

	protected virtual void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnHelpBtnClick()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		LordGymEntranceSet value = ConfigLordGymEntranceSetById.GetConfig(LordEntranceSetId, true).Value;
		int helpId = value.HelpId;
		HelpController.Instance.OpenHelpById(helpId);
	}

	private LordGymDifficultyItem CreateDifficultyLoopItem()
	{
		return CreateItem();
	}

	protected virtual LordGymDifficultyItem CreateItem()
	{
		return new LordGymDifficultyItem
		{
			OnToggleClick = OnLordDifficultyToggleClick,
			CanExecuteChangeCallBack = CanLordDifficultyToggleChange
		};
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnStartChallengeButtonClick()
	{
		OnStartChallenge();
	}

	protected virtual void OnStartChallenge()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (!LordGymController.Instance.IsInEntranceEntity())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("LordGymOpen_ErrorTipText");
			return;
		}
		int selectedGridIndex = LordDifficultyScrollView.GetSelectedGridIndex();
		int num = LordList[selectedGridIndex];
		LordGymModel.Instance.EntryChallengeId = num;
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(LordGymController.Instance.LordGymBeginRequest(num), (Action<bool>)((bool isSuccess) =>
		{
			if (isSuccess)
			{
				UiManager.Instance.ResetToBattleView();
				LordGymModel.Instance.LastChallengeLordEntranceId = LordEntranceId;
			}
		})));
	}

	private void OnHistoryButtonClick()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(SelectedLordId);
		LordGymChallengeRecordViewParam lordGymChallengeRecordViewParam = new LordGymChallengeRecordViewParam
		{
			EntranceId = LordEntranceId
		};
		int difficulty;
		if (!lordGymConfig.HasValue)
		{
			difficulty = 0;
		}
		else
		{
			LordGym value = lordGymConfig.Value;
			difficulty = value.Difficulty;
		}
		lordGymChallengeRecordViewParam.Difficulty = difficulty;
		LordGymChallengeRecordViewParam param = lordGymChallengeRecordViewParam;
		UiManager.Instance.OpenView(EUiViewName.LordGymChallengeRecordView, param);
	}

	private void SetDefaultSelect()
	{
		if (LordList == null || LordList.Count == 0)
		{
			return;
		}
		int num = (OpenParam as ILordGymDifficultySelectViewParam)?.DefaultLordId ?? 0;
		if (num > 0)
		{
			int num2 = LordList.IndexOf(num);
			if (num2 >= 0)
			{
				SelectLordDifficultyByIndex(num2);
				return;
			}
		}
		int num3 = 0;
		LordGymModel instance = LordGymModel.Instance;
		for (int i = 0; i < LordList.Count; i++)
		{
			int lordId = LordList[i];
			if (instance.GetLordGymIsUnLock(lordId) && instance.GetLastGymFinish(lordId) && i >= num3)
			{
				num3 = i;
			}
		}
		SelectLordDifficultyByIndex(num3);
	}

	protected bool CanLordDifficultyToggleChange(int index)
	{
		return index != LordDifficultyScrollView.GetSelectedGridIndex();
	}

	protected void OnLordDifficultyToggleClick(int index)
	{
		if (CanLordDifficultyToggleChange(index))
		{
			SelectLordDifficultyByIndex(index);
		}
	}

	public void SelectLordDifficultyByIndex(int index)
	{
		LordDifficultyScrollView?.SelectGridProxy(index);
		SelectedLordId = LordList[index];
		RefreshDetail();
	}

	public virtual void RefreshDetail()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(SelectedLordId);
		if (!lordGymConfig.HasValue)
		{
			return;
		}
		LordGym value = lordGymConfig.Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "Text_InstanceDungeonRecommendLevel_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(value.MonsterLevel.ToString()));
		int rewardId = value.RewardId;
		List<TItem> exchangeRewardPreviewRewardList = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(rewardId);
		bool isPass = LordGymModel.Instance.GetLordGymIsFinish(SelectedLordId);
		RewardScrollView.RefreshByData(exchangeRewardPreviewRewardList, () =>
		{
			foreach (CommonItemSmallItemGrid scrollItem in RewardScrollView.GetScrollItemList())
			{
				scrollItem.SetReceivedVisible(isPass);
			}
		});
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value.PlayDescription);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), value.NewGymTitle);
		LordGymModel.Instance.LordGymRecord.TryGetValue(SelectedLordId, out LordGymPassRecord value2);
		if (value2 != null && value2 != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "BestPassTime", new _003C_003Ez__ReadOnlySingleElementList<object>(TimeUtil.Instance.GetTimeString(value2.PassTime)));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "NoPassRecord");
		}
		bool flag = !LordGymModel.Instance.GetLordGymIsUnLock(SelectedLordId);
		bool lastGymFinish = LordGymModel.Instance.GetLastGymFinish(SelectedLordId);
		bool flag2 = (float)value.MonsterLevel > FormationModel.Instance.GetFormationAverageLevel(includeMecha: false);
		GetItem(12).SetUIActive(flag || !lastGymFinish);
		GetItem(9).SetUIActive((flag2 && !flag) & lastGymFinish);
		UUIItem val = ((ULGUIBehaviour)GetButton(10)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(!flag && lastGymFinish);
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(13), value.LockDescription);
		}
		else if (!lastGymFinish)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(13), "LordGymLockTips");
		}
		else if (flag2)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(13), "LordGymLowLevel");
		}
		if (isPass)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "Text_ButtonTextChallengeOneMore_Text");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "Text_StartBattle_Text");
		}
	}
}

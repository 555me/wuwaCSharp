using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GachaAccumulateBonusViewContentStage : GachaAccumulateBonusContentBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaAccumulateBonusViewContentStage _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaAccumulateBonusViewContentStage gachaAccumulateBonusViewContentStage = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					gachaAccumulateBonusViewContentStage.CaptionItem = new PopupCaptionItem();
					gachaAccumulateBonusViewContentStage.BigRewardPanel = new GachaAccumulateStageBigRewardPanel();
					gachaAccumulateBonusViewContentStage.CyclicPanel = new GachaAccumulateStageCyclicPanel();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						gachaAccumulateBonusViewContentStage.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)gachaAccumulateBonusViewContentStage.GetItem(0)).GetOwner()),
						gachaAccumulateBonusViewContentStage.BigRewardPanel.CreateThenShowByActorAsync(((UActorComponent)gachaAccumulateBonusViewContentStage.GetItem(8)).GetOwner()),
						gachaAccumulateBonusViewContentStage.CyclicPanel.CreateThenShowByActorAsync(((UActorComponent)gachaAccumulateBonusViewContentStage.GetItem(9)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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
				gachaAccumulateBonusViewContentStage.CaptionItem.SetHelpBtnActive(state: false);
				gachaAccumulateBonusViewContentStage.CaptionItem.SetCloseCallBack(gachaAccumulateBonusViewContentStage.OnBackButtonClick);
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
	private struct _003CPlayCloseSequence_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaAccumulateBonusViewContentStage _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaAccumulateBonusViewContentStage gachaAccumulateBonusViewContentStage = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = gachaAccumulateBonusViewContentStage.UiSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequence_003Ed__24>(ref val2, ref this);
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
	private struct _003CPlayStartSequence_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaAccumulateBonusViewContentStage _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaAccumulateBonusViewContentStage gachaAccumulateBonusViewContentStage = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = gachaAccumulateBonusViewContentStage.UiSequencePlayer.PlaySequenceAsync("Start", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartSequence_003Ed__23>(ref val2, ref this);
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
	private struct _003CSpawnFixedItemsAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaAccumulateBonusViewContentStage _003C_003E4__this;

		public int count;

		public int accumulateId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaAccumulateBonusViewContentStage gachaAccumulateBonusViewContentStage = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f9;
				}
				UUIItem item = gachaAccumulateBonusViewContentStage.GetItem(12);
				UUIHorizontalLayout horizontalLayout = gachaAccumulateBonusViewContentStage.GetHorizontalLayout(11);
				if (item != null && horizontalLayout != null)
				{
					item.SetUIActive(false);
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < count; i++)
					{
						UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)horizontalLayout).RootUIComp));
						val2.SetUIActive(true);
						GachaAccumulateRewardItemStage gachaAccumulateRewardItemStage = new GachaAccumulateRewardItemStage();
						gachaAccumulateBonusViewContentStage.SpawnedFixedRewardItems.Add(gachaAccumulateRewardItemStage);
						list.Add(gachaAccumulateRewardItemStage.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()));
					}
					UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSpawnFixedItemsAsync_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_00f9;
				}
				goto end_IL_000e;
				IL_00f9:
				val.GetResult();
				gachaAccumulateBonusViewContentStage.FixedReady = true;
				GachaAccumulateData accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(accumulateId);
				if (accumulateData != null)
				{
					gachaAccumulateBonusViewContentStage.RefreshFixedRewardItemsData(accumulateId, accumulateData);
					gachaAccumulateBonusViewContentStage.RefreshFixedProgressBar(accumulateData);
				}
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

	private const int FirstRewardPixelOffset = 90;

	private const int BetweenRewardPixelOffset = 180;

	private const int UnobservedEndGridIndex = -2;

	private const int FixedLayoutMaxCount = 9;

	private UiSequencePlayer? UiSequencePlayer;

	private LoopScrollView<GachaAccumulateRewardItemStage, GachaAccumulateRewardItemStageData>? LoopScroll;

	private PopupCaptionItem? CaptionItem;

	private GachaAccumulateStageBigRewardPanel? BigRewardPanel;

	private GachaAccumulateStageCyclicPanel? CyclicPanel;

	private Action OnClickBackButtonCallBack = () =>
	{
	};

	private int CurrentAccumulateId;

	private int LastSeenEndGridIndex = -2;

	private int LastAutoScrollAccumulateId;

	private bool NeedLateUpdate;

	private readonly List<UUIItem> SpawnedPointItems = new List<UUIItem>();

	private readonly List<GachaAccumulateRewardItemStage> SpawnedFixedRewardItems = new List<GachaAccumulateRewardItemStage>();

	private readonly List<UUIItem> SpawnedFixedPointItems = new List<UUIItem>();

	private bool FixedSpawnStarted;

	private bool FixedReady;

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		UiSequencePlayer = new UiSequencePlayer(RootItem);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(2);
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		LoopScroll = new LoopScrollView<GachaAccumulateRewardItemStage, GachaAccumulateRewardItemStageData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () => new GachaAccumulateRewardItemStage());
		LoopScroll.BindOnScrollValueChanged((FVector2D _) =>
		{
			OnLoopScrollValueChanged();
		});
		LoopScroll.BindLateUpdate(OnLoopScrollLateUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		if (LoopScroll != null)
		{
			LoopScroll.UnBindLateUpdate();
			LoopScroll.ClearGridProxies();
			LoopScroll = null;
		}
	}

	[AsyncStateMachine(typeof(_003CPlayStartSequence_003Ed__23))]
	public override UniTask PlayStartSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartSequence_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartSequence_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequence_003Ed__24))]
	public override UniTask PlayCloseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequence_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequence_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetOnClickBackButtonCallBack(Action callback)
	{
		OnClickBackButtonCallBack = callback;
	}

	private void OnBackButtonClick()
	{
		OnClickBackButtonCallBack();
	}

	private void RefreshCaptionHelpBtn(int accumulateId)
	{
		int helpId = GachaAccumulateConfig.Instance.GetHelpId(accumulateId);
		if (helpId <= 0)
		{
			CaptionItem?.SetHelpBtnActive(state: false);
			return;
		}
		CaptionItem?.SetHelpBtnActive(state: true);
		CaptionItem?.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(helpId);
		});
	}

	public override void RefreshView(int accumulateId)
	{
		CurrentAccumulateId = accumulateId;
		GachaAccumulateData accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(accumulateId);
		if (accumulateData != null)
		{
			RefreshCaptionHelpBtn(accumulateId);
			int cyclicBaseGachaNum = accumulateData.GetCyclicBaseGachaNum();
			bool num = cyclicBaseGachaNum > 0 && accumulateData.CurGachaNum >= cyclicBaseGachaNum;
			UUIText text = GetText(10);
			UUIItem item = GetItem(17);
			if (num)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "allProgressRewardsCompleted");
				item.SetUIActive(false);
			}
			else
			{
				text.SetText(accumulateData.CurGachaNum.ToString(), true);
				item.SetUIActive(true);
			}
			bool flag = CollectNonCyclicMilestones(accumulateData).Count <= 9;
			ApplyLayoutVisibility(flag);
			if (flag)
			{
				BigRewardPanel?.SetUiActive(visibility: false);
				CyclicPanel?.SetUiActive(visibility: false);
				NeedLateUpdate = false;
				LastAutoScrollAccumulateId = accumulateId;
				RefreshFixedLayout(accumulateId, accumulateData);
				RefreshFixedProgressBar(accumulateData);
			}
			else
			{
				RefreshLayout(accumulateId, accumulateData);
				RefreshProgressBar(accumulateData);
				RefreshBigRewardByScroll(accumulateData);
			}
		}
	}

	private void ApplyLayoutVisibility(bool useFixed)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		LoopScroll?.SetTargetRootComponentActive(!useFixed);
		GetItem(4).SetUIActive(!useFixed);
		GetItem(8).SetUIActive(!useFixed);
		GetItem(9).SetUIActive(!useFixed);
		((ULGUIBehaviour)GetHorizontalLayout(11)).RootUIComp.Get().SetUIActive(useFixed);
		GetItem(13).SetUIActive(useFixed);
	}

	private void RefreshLayout(int accumulateId, GachaAccumulateData accumulateData)
	{
		List<GachaAccumulateRewardItemStageData> list = new List<GachaAccumulateRewardItemStageData>();
		GachaAccumulateRewardData lastData = null;
		foreach (GachaAccumulateRewardData rewardInfo in accumulateData.GroupData.RewardInfos)
		{
			if (!rewardInfo.GetIfCyclic())
			{
				list.Add(new GachaAccumulateRewardItemStageData
				{
					AccumulateId = accumulateId,
					Data = rewardInfo,
					LastData = lastData
				});
				lastData = rewardInfo;
			}
		}
		LastSeenEndGridIndex = -2;
		if (LastAutoScrollAccumulateId != accumulateId)
		{
			LastAutoScrollAccumulateId = accumulateId;
			NeedLateUpdate = true;
		}
		LoopScroll.RefreshByData(list);
	}

	private void RefreshProgressBar(GachaAccumulateData accumulateData)
	{
		EnsurePointItems(accumulateData);
		List<int> milestones = CollectNonCyclicMilestones(accumulateData);
		GetSprite(5).SetFillAmount(CalcProgressFillAmount(milestones, accumulateData.CurGachaNum));
		RefreshPointItemsState(SpawnedPointItems, milestones, accumulateData.CurGachaNum);
	}

	private void RefreshFixedLayout(int accumulateId, GachaAccumulateData accumulateData)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!FixedSpawnStarted)
		{
			FixedSpawnStarted = true;
			int count = CollectNonCyclicMilestones(accumulateData).Count;
			SpawnFixedPointItems(count);
			UniTaskExtensions.Forget(SpawnFixedItemsAsync(accumulateId, count));
		}
		else if (FixedReady)
		{
			RefreshFixedRewardItemsData(accumulateId, accumulateData);
		}
	}

	[AsyncStateMachine(typeof(_003CSpawnFixedItemsAsync_003Ed__33))]
	private UniTask SpawnFixedItemsAsync(int accumulateId, int count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSpawnFixedItemsAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.accumulateId = accumulateId;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSpawnFixedItemsAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshFixedRewardItemsData(int accumulateId, GachaAccumulateData accumulateData)
	{
		GachaAccumulateRewardData lastData = null;
		int num = 0;
		foreach (GachaAccumulateRewardData rewardInfo in accumulateData.GroupData.RewardInfos)
		{
			if (!rewardInfo.GetIfCyclic())
			{
				if (num < SpawnedFixedRewardItems.Count)
				{
					GachaAccumulateRewardItemStage gachaAccumulateRewardItemStage = SpawnedFixedRewardItems[num];
					GachaAccumulateRewardItemStageData data = new GachaAccumulateRewardItemStageData
					{
						AccumulateId = accumulateId,
						Data = rewardInfo,
						LastData = lastData
					};
					gachaAccumulateRewardItemStage.Refresh(data, isSelected: false, num);
				}
				lastData = rewardInfo;
				num++;
			}
		}
	}

	private void SpawnFixedPointItems(int count)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(16);
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(15);
		if (item != null && horizontalLayout != null)
		{
			item.SetUIActive(false);
			for (int i = 0; i < count; i++)
			{
				UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)horizontalLayout).RootUIComp));
				val.SetUIActive(true);
				SpawnedFixedPointItems.Add(val);
			}
		}
	}

	private void RefreshFixedProgressBar(GachaAccumulateData accumulateData)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		List<int> milestones = CollectNonCyclicMilestones(accumulateData);
		GetSprite(14).SetFillAmount(CalcFixedProgressFillAmount(pointListWidth: ((ULGUIBehaviour)GetHorizontalLayout(15)).RootUIComp.Get().Width, milestones: milestones, cur: accumulateData.CurGachaNum));
		RefreshPointItemsState(SpawnedFixedPointItems, milestones, accumulateData.CurGachaNum);
	}

	private void RefreshPointItemsState(List<UUIItem> pointItems, List<int> milestones, int cur)
	{
		for (int i = 0; i < pointItems.Count; i++)
		{
			UUIItem attachUIChild = pointItems[i].GetAttachUIChild(1);
			if (attachUIChild != null)
			{
				bool uIActive = i < milestones.Count && cur >= milestones[i];
				attachUIChild.SetUIActive(uIActive);
			}
		}
	}

	private List<int> CollectNonCyclicMilestones(GachaAccumulateData accumulateData)
	{
		List<int> list = new List<int>();
		foreach (GachaAccumulateRewardData rewardInfo in accumulateData.GroupData.RewardInfos)
		{
			if (!rewardInfo.GetIfCyclic())
			{
				list.Add(rewardInfo.GachaNum);
			}
		}
		return list;
	}

	private float CalcProgressFillAmount(List<int> milestones, int cur)
	{
		if (milestones.Count == 0)
		{
			return 0f;
		}
		int num = 90;
		int num2 = 180;
		int num3 = num + num2 * (milestones.Count - 1);
		double num4 = 0.0;
		int num5 = milestones[milestones.Count - 1];
		if (cur >= num5)
		{
			num4 = num3;
		}
		else if (cur < milestones[0])
		{
			num4 = (double)num * ((double)cur / (double)milestones[0]);
		}
		else
		{
			int i;
			for (i = 0; i < milestones.Count - 1 && (cur < milestones[i] || cur >= milestones[i + 1]); i++)
			{
			}
			double num6 = (double)(cur - milestones[i]) / (double)(milestones[i + 1] - milestones[i]);
			num4 = (double)(num + num2 * i) + (double)num2 * num6;
		}
		double num7 = ((num3 > 0) ? (num4 / (double)num3) : 0.0);
		return (float)((num7 < 0.0) ? 0.0 : ((num7 > 1.0) ? 1.0 : num7));
	}

	private float CalcFixedProgressFillAmount(List<int> milestones, int cur, float pointListWidth)
	{
		if (milestones.Count == 0)
		{
			return 0f;
		}
		int num = 90;
		float num2 = (float)num + pointListWidth;
		if (milestones.Count == 1)
		{
			int num3 = milestones[0];
			if (num3 <= 0)
			{
				return 0f;
			}
			float num4 = (float)cur / (float)num3;
			if (!(num4 < 0f))
			{
				if (!(num4 > 1f))
				{
					return num4;
				}
				return 1f;
			}
			return 0f;
		}
		float num5 = pointListWidth / (float)(milestones.Count - 1);
		double num6 = 0.0;
		int num7 = milestones[milestones.Count - 1];
		if (cur >= num7)
		{
			num6 = num2;
		}
		else if (cur < milestones[0])
		{
			num6 = (double)num * ((double)cur / (double)milestones[0]);
		}
		else
		{
			int i;
			for (i = 0; i < milestones.Count - 1 && (cur < milestones[i] || cur >= milestones[i + 1]); i++)
			{
			}
			double num8 = (double)(cur - milestones[i]) / (double)(milestones[i + 1] - milestones[i]);
			num6 = (double)((float)num + num5 * (float)i) + (double)num5 * num8;
		}
		double num9 = ((num2 > 0f) ? (num6 / (double)num2) : 0.0);
		return (float)((num9 < 0.0) ? 0.0 : ((num9 > 1.0) ? 1.0 : num9));
	}

	private void EnsurePointItems(GachaAccumulateData accumulateData)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(7);
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(6);
		if (item == null || horizontalLayout == null)
		{
			return;
		}
		item.SetUIActive(false);
		int count = accumulateData.GroupData.RewardInfos.FindAll((GachaAccumulateRewardData reward) => !reward.GetIfCyclic()).Count;
		if (SpawnedPointItems.Count == count)
		{
			return;
		}
		foreach (UUIItem spawnedPointItem in SpawnedPointItems)
		{
			AActor owner = ((UActorComponent)spawnedPointItem).GetOwner();
			if (owner != null)
			{
				owner.K2_DestroyActor();
			}
		}
		SpawnedPointItems.Clear();
		for (int num = 0; num < count; num++)
		{
			UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)horizontalLayout).RootUIComp));
			val.SetUIActive(true);
			SpawnedPointItems.Add(val);
		}
	}

	private void OnLoopScrollLateUpdate(float deltaTime)
	{
		if (NeedLateUpdate && LoopScroll != null)
		{
			NeedLateUpdate = false;
			GachaAccumulateData accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(CurrentAccumulateId);
			if (accumulateData != null)
			{
				int gridIndex = FindHighestClaimedIndex(accumulateData);
				LoopScroll.ScrollToGridIndex(gridIndex);
			}
		}
	}

	private int FindHighestClaimedIndex(GachaAccumulateData accumulateData)
	{
		int num = -1;
		int num2 = 0;
		foreach (GachaAccumulateRewardData rewardInfo in accumulateData.GroupData.RewardInfos)
		{
			if (!rewardInfo.GetIfCyclic())
			{
				if (rewardInfo.Status == EGachaAccumulateRewardStatus.Claimed)
				{
					num = num2;
				}
				num2++;
			}
		}
		if (num >= 0)
		{
			return num;
		}
		return 0;
	}

	private void OnLoopScrollValueChanged()
	{
		if (LoopScroll == null)
		{
			return;
		}
		int displayGridEndIndex = LoopScroll.GetDisplayGridEndIndex();
		if (displayGridEndIndex == LastSeenEndGridIndex)
		{
			return;
		}
		LastSeenEndGridIndex = displayGridEndIndex;
		if (displayGridEndIndex >= 0)
		{
			GachaAccumulateData accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(CurrentAccumulateId);
			if (accumulateData != null)
			{
				RefreshBigRewardByScroll(accumulateData);
			}
		}
	}

	private void RefreshBigRewardByScroll(GachaAccumulateData accumulateData)
	{
		BigRewardSlot bigRewardSlot = PickBigRewardSlot(accumulateData);
		if (bigRewardSlot.Kind == EBigRewardSlotKind.Big)
		{
			BigRewardPanel?.SetUiActive(visibility: true);
			BigRewardPanel?.Refresh(CurrentAccumulateId, bigRewardSlot.Reward);
			CyclicPanel?.SetUiActive(visibility: false);
			return;
		}
		BigRewardPanel?.SetUiActive(visibility: false);
		if (bigRewardSlot.Kind == EBigRewardSlotKind.Cyclic)
		{
			GachaAccumulateRewardData reward = accumulateData.GroupData.RewardInfos.Find((GachaAccumulateRewardData gachaAccumulateRewardData) => gachaAccumulateRewardData.GetIfCyclic());
			CyclicPanel?.SetUiActive(visibility: true);
			CyclicPanel?.Refresh(CurrentAccumulateId, reward, accumulateData);
		}
		else
		{
			CyclicPanel?.SetUiActive(visibility: false);
		}
	}

	private BigRewardSlot PickBigRewardSlot(GachaAccumulateData accumulateData)
	{
		List<GachaAccumulateRewardData> rewardInfos = accumulateData.GroupData.RewardInfos;
		List<GachaAccumulateRewardData> list = rewardInfos.FindAll((GachaAccumulateRewardData reward) => !reward.GetIfCyclic() && reward.IsBigReward);
		GachaAccumulateRewardData gachaAccumulateRewardData = rewardInfos.Find((GachaAccumulateRewardData reward) => reward.GetIfCyclic());
		bool flag = accumulateData.CurGachaNum >= accumulateData.GetCyclicBaseGachaNum();
		bool flag2 = gachaAccumulateRewardData != null && (gachaAccumulateRewardData.IsPreView | flag);
		int num = LoopScroll?.GetDisplayGridEndIndex() ?? (-1);
		GachaAccumulateRewardItemStageData endData = ((num < 0) ? null : LoopScroll?.TryGetCachedData(num));
		if (endData?.Data == null)
		{
			return PickInitialSlot(list, flag2);
		}
		GachaAccumulateRewardData gachaAccumulateRewardData2 = list.Find((GachaAccumulateRewardData reward) => reward.GachaNum > endData.Data.GachaNum);
		if (gachaAccumulateRewardData2 != null)
		{
			return BigRewardSlot.MakeBig(gachaAccumulateRewardData2);
		}
		if (flag2)
		{
			return BigRewardSlot.MakeCyclic();
		}
		return BigRewardSlot.MakeNone();
	}

	private BigRewardSlot PickInitialSlot(List<GachaAccumulateRewardData> nonCyclicBigList, bool cyclicAllowed)
	{
		if (nonCyclicBigList.Count > 0)
		{
			return BigRewardSlot.MakeBig(nonCyclicBigList.Find((GachaAccumulateRewardData reward) => reward.Status == EGachaAccumulateRewardStatus.NotReached) ?? nonCyclicBigList[0]);
		}
		if (!cyclicAllowed)
		{
			return BigRewardSlot.MakeNone();
		}
		return BigRewardSlot.MakeCyclic();
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerBossHandBookView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerBossHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerBossHandBookView CS_0024_003C_003E8__locals31 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (CS_0024_003C_003E8__locals31.OpenParam is IWheelTowerBossHandBookViewData wheelTowerBossHandBookViewData)
					{
						CS_0024_003C_003E8__locals31.IsCurEndless = wheelTowerBossHandBookViewData.IsEndless;
						CS_0024_003C_003E8__locals31.SelectedBossId = wheelTowerBossHandBookViewData.BossId;
						CS_0024_003C_003E8__locals31.SelectedBossRound = wheelTowerBossHandBookViewData.BossRound;
						CS_0024_003C_003E8__locals31.SelectedTeamRound = wheelTowerBossHandBookViewData.TeamRound;
					}
					CS_0024_003C_003E8__locals31.Caption = new PopupCaptionItem();
					UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals31.GetLoopScrollViewComponent(2);
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(3)).GetOwner();
					CS_0024_003C_003E8__locals31.TitleScroll = new LoopScrollView<WheelTowerBossHandBookTitleItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals31.CreateTitleItem);
					UUIHorizontalLayout? horizontalLayout = CS_0024_003C_003E8__locals31.GetHorizontalLayout(5);
					Func<WheelTowerBossHandBookModeItem> gridProxyCreateFunction = CS_0024_003C_003E8__locals31.CreateModeItem;
					AActor owner2 = ((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(6)).GetOwner();
					CS_0024_003C_003E8__locals31.ModeLayout = new GenericLayout<WheelTowerBossHandBookModeItem, bool>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = CS_0024_003C_003E8__locals31.GetScrollViewWithScrollbar(7);
					Func<WheelTowerBossHandBookBuffItem> gridProxyCreateFunction2 = CS_0024_003C_003E8__locals31.CreateBuffItem;
					AActor owner3 = ((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(8)).GetOwner();
					CS_0024_003C_003E8__locals31.BuffScroll = new GenericScrollViewNew<WheelTowerBossHandBookBuffItem, IWheelTowerBossHandBookBuffData>(scrollViewWithScrollbar, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner3 is AUIBaseActor) ? owner3 : null));
					CS_0024_003C_003E8__locals31.AttrItem = new WheelTowerBossAttrItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals31.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals31.AttrItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(4)).GetOwner())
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
				CS_0024_003C_003E8__locals31.InitAllBossIdList();
				CS_0024_003C_003E8__locals31.ModeLayout.RefreshByData(new _003C_003Ez__ReadOnlyArray<bool>(new bool[2] { false, true }), () =>
				{
					CS_0024_003C_003E8__locals31.ModeLayout.SelectGridProxy(CS_0024_003C_003E8__locals31.IsCurEndless ? 1 : 0, fireEvent: true);
				});
				CS_0024_003C_003E8__locals31.Caption.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals31.CloseMe();
				});
				UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)CS_0024_003C_003E8__locals31.GetScrollViewWithScrollbar(7)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
				CS_0024_003C_003E8__locals31.AnimationController = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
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
	private struct _003CPlaySwitchSequenceNextFrameAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerBossHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerBossHandBookView wheelTowerBossHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					YieldAwaitable val = UniTask.Yield();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySwitchSequenceNextFrameAsync_003Ed__30>(ref val2, ref this);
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
				wheelTowerBossHandBookView.UiViewSequence?.StopSequenceByKey("Switch");
				wheelTowerBossHandBookView.UiViewSequence?.PlaySequence("Switch", blockClick: true);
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

	private PopupCaptionItem? Caption;

	private LoopScrollView<WheelTowerBossHandBookTitleItem, int>? TitleScroll;

	private GenericLayout<WheelTowerBossHandBookModeItem, bool>? ModeLayout;

	private GenericScrollViewNew<WheelTowerBossHandBookBuffItem, IWheelTowerBossHandBookBuffData>? BuffScroll;

	private WheelTowerBossAttrItem? AttrItem;

	private UUIExtendToggle? CurrentTitleToggle;

	private UUIExtendToggle? CurrentModeToggle;

	private UUIInturnAnimController? AnimationController;

	private bool IsCurEndless;

	private bool IsForbidPlaySwitch;

	private bool IsFirstEnter = true;

	private List<int> NormalWaveIdList = new List<int>();

	private List<int> EndlessWaveIdList = new List<int>();

	private List<int> NormalBossIdList = new List<int>();

	private List<int> EndlessBossIdList = new List<int>();

	private int SelectedBossId;

	private int SelectedBossRound;

	private int SelectedTeamRound = -1;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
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

	private WheelTowerBossHandBookTitleItem CreateTitleItem()
	{
		return new WheelTowerBossHandBookTitleItem
		{
			OnClickToggleBack = OnClickTitle
		};
	}

	private WheelTowerBossHandBookModeItem CreateModeItem()
	{
		return new WheelTowerBossHandBookModeItem
		{
			OnClickToggleBack = OnClickMode
		};
	}

	private WheelTowerBossHandBookBuffItem CreateBuffItem()
	{
		return new WheelTowerBossHandBookBuffItem();
	}

	private (List<int>, List<int>) GetBossHandBookInfoList(bool isEndless, int bossRound)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		NewTowerClimbingLevelRecord levelRecord = WheelTowerModel.Instance.ActivityData.GetLevelRecord(isEndless);
		IReadOnlyList<NewTowerWave> waveConfigListByLevelId = WheelTowerConfig.Instance.GetWaveConfigListByLevelId(levelRecord.LevelId);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (waveConfigListByLevelId != null)
		{
			int num = 0;
			foreach (NewTowerWave item in waveConfigListByLevelId)
			{
				NewTowerWave current = item;
				num = Math.Max(num, current.Round);
			}
			int num2 = ((bossRound > num) ? num : bossRound);
			foreach (NewTowerWave item2 in waveConfigListByLevelId)
			{
				NewTowerWave current2 = item2;
				if (current2.IsShowInView && current2.Round == num2)
				{
					list.Add(current2.Id);
					list2.Add(current2.MonsterId);
				}
			}
		}
		return (list, list2);
	}

	private void InitAllBossIdList()
	{
		(List<int>, List<int>) bossHandBookInfoList = GetBossHandBookInfoList(isEndless: false, 1);
		NormalWaveIdList = bossHandBookInfoList.Item1;
		NormalBossIdList = bossHandBookInfoList.Item2;
		int round = WheelTowerModel.Instance.GetLastBossInfo(isEndless: true).Round;
		int val = ((SelectedBossRound != 0) ? SelectedBossRound : round);
		val = Math.Max(1, val);
		(EndlessWaveIdList, EndlessBossIdList) = GetBossHandBookInfoList(isEndless: true, val);
	}

	private void UpdateTitleDetailByMode(bool isEndless)
	{
		List<int> data = (isEndless ? EndlessWaveIdList : NormalWaveIdList);
		List<int> list = (isEndless ? EndlessBossIdList : NormalBossIdList);
		int targetIndex = list.IndexOf(SelectedBossId);
		if (targetIndex == -1)
		{
			targetIndex = 0;
		}
		TitleScroll.RefreshByData(data, keepContentPosition: true, () =>
		{
			TitleScroll.SelectGridProxy(targetIndex, fireEvent: true);
		});
	}

	private void UpdateModeDetailByBossId(int bossId)
	{
		List<bool> list = new List<bool>();
		if (NormalBossIdList.Contains(bossId))
		{
			list.Add(item: false);
		}
		if (EndlessBossIdList.Contains(bossId))
		{
			list.Add(item: true);
		}
		int targetIndex = list.IndexOf(IsCurEndless);
		if (targetIndex == -1)
		{
			targetIndex = 0;
		}
		ModeLayout.RefreshByData(list, () =>
		{
			ModeLayout.SelectGridProxy(targetIndex);
		});
	}

	private void UpdateBossInfoDetail(NewTowerWave waveConfig)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		WheelTowerBossAttrData attrData = new WheelTowerBossAttrData
		{
			AttrName = waveConfig.Name,
			AttrLevel = waveConfig.MonsterLevel,
			ElementId = waveConfig.ElementId,
			TagIdList = NoLinq.ToList<int>(waveConfig.TagIdListIter())
		};
		AttrItem.Refresh(attrData);
		WheelTowerModel instance = WheelTowerModel.Instance;
		int lastChallengeRound = instance.GetLastChallengeRound(IsCurEndless);
		int round = ((SelectedTeamRound != -1) ? SelectedTeamRound : lastChallengeRound);
		MonsterInfoPreview bossInfoByRound = instance.GetBossInfoByRound(round, IsCurEndless);
		List<IWheelTowerBossHandBookBuffData> list = new List<IWheelTowerBossHandBookBuffData>();
		foreach (DicIntIntArray item in waveConfig.HandBookBuffIter())
		{
			DicIntIntArray current = item;
			WheelTowerBossHandBookBuffData wheelTowerBossHandBookBuffData = new WheelTowerBossHandBookBuffData
			{
				Round = current.Key
			};
			IntArray value = current.Value.Value;
			wheelTowerBossHandBookBuffData.BuffIdList = NoLinq.ToList<int>(value.ArrayIntIter());
			wheelTowerBossHandBookBuffData.IsActivate = bossInfoByRound.Round >= current.Key;
			list.Add(wheelTowerBossHandBookBuffData);
		}
		BuffScroll.RefreshByData(list, () =>
		{
			UUIInturnAnimController? animationController = AnimationController;
			if (animationController != null)
			{
				animationController.Play("", -1, false);
			}
		});
		SetTextureByPath(waveConfig.MonsterPortrait, GetTexture(1));
	}

	private void OnClickTitle(Nullable waveConfig, UUIExtendToggle toggle)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (!waveConfig.HasValue)
		{
			return;
		}
		UUIExtendToggle? currentTitleToggle = CurrentTitleToggle;
		if (currentTitleToggle != null)
		{
			currentTitleToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentTitleToggle = toggle;
		CurrentTitleToggle.SetToggleState((EToggleState)1, false, false, false);
		NewTowerWave value = waveConfig.Value;
		SelectedBossId = value.MonsterId;
		UpdateBossInfoDetail(waveConfig.Value);
		value = waveConfig.Value;
		UpdateModeDetailByBossId(value.MonsterId);
		if (!IsForbidPlaySwitch || IsFirstEnter)
		{
			if (IsFirstEnter)
			{
				UniTaskExtensions.Forget(PlaySwitchSequenceNextFrameAsync());
			}
			else
			{
				UiViewSequence?.StopSequenceByKey("Switch");
				UiViewSequence?.PlaySequence("Switch", blockClick: true);
			}
		}
		IsForbidPlaySwitch = false;
		IsFirstEnter = false;
	}

	[AsyncStateMachine(typeof(_003CPlaySwitchSequenceNextFrameAsync_003Ed__30))]
	private UniTask PlaySwitchSequenceNextFrameAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySwitchSequenceNextFrameAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySwitchSequenceNextFrameAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickMode(bool isEndless, UUIExtendToggle toggle, bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentModeToggle = CurrentModeToggle;
		if (currentModeToggle != null)
		{
			currentModeToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentModeToggle = toggle;
		CurrentModeToggle.SetToggleState((EToggleState)1, false, false, false);
		if (fireEvent)
		{
			IsCurEndless = isEndless;
			IsForbidPlaySwitch = true;
			UpdateTitleDetailByMode(isEndless);
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(isEndless);
			}
			UUIItem? item2 = GetItem(10);
			if (item2 != null)
			{
				item2.SetUIActive(!isEndless);
			}
		}
	}
}

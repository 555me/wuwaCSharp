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

public class DailyActivityRewardPanel : UiPanelBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CGroupPlayItemRewardAnim_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass22_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass22_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.GroupPlayItemRewardAnimAsync(obj.goalIds);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CGroupPlayItemRewardAnim_003Eb__0_003Ed>(ref val2, ref this);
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

		public DailyActivityRewardPanel _003C_003E4__this;

		public List<int> goalIds;

		[AsyncStateMachine(typeof(_003C_003CGroupPlayItemRewardAnim_003Eb__0_003Ed))]
		internal UniTask _003CGroupPlayItemRewardAnim_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CGroupPlayItemRewardAnim_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CGroupPlayItemRewardAnim_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGroupPlayItemRewardAnimAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<int> goalIds;

		public DailyActivityRewardPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DailyActivityRewardPanel dailyActivityRewardPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<int>.Enumerator enumerator = goalIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							list.Add(dailyActivityRewardPanel.PlayItemRewardAnimAsync(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGroupPlayItemRewardAnimAsync_003Ed__21>(ref val2, ref this);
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
	private struct _003CPlayItemRewardAnimAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityRewardPanel _003C_003E4__this;

		public int goalId;

		private DailyActivityRewardItem _003CrewardItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DailyActivityRewardPanel dailyActivityRewardPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f5;
				}
				int num2 = -1;
				for (int i = 0; i < dailyActivityRewardPanel.RewardDataList.Count; i++)
				{
					if (dailyActivityRewardPanel.RewardDataList[i].RewardId == goalId)
					{
						num2 = i;
						break;
					}
				}
				if (num2 >= 0)
				{
					_003CrewardItem_003E5__2 = dailyActivityRewardPanel.RewardLayout.GetLayoutItemList()[num2];
					if (_003CrewardItem_003E5__2 != null)
					{
						UUIItem rootItem = _003CrewardItem_003E5__2.GetRootItem();
						if (rootItem != null && ((UnrealObject)rootItem).IsValid())
						{
							UniTask val2 = _003CrewardItem_003E5__2.PlayRewardAnimAsync();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayItemRewardAnimAsync_003Ed__20>(ref val, ref this);
								return;
							}
							goto IL_00f5;
						}
					}
				}
				goto end_IL_000e;
				IL_00f5:
				val.GetResult();
				_003CrewardItem_003E5__2.RefreshSelf();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrewardItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrewardItem_003E5__2 = null;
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

	private const float PROGRESS_ANIMATE_TIME = 0.5f;

	private GenericLayout<DailyActivityRewardItem, DailyActivityRewardData>? RewardLayout;

	private double CurrentValue;

	private double MaxValue;

	private float GoalValue;

	private double CurrentSaveValue;

	private bool IsShowAnimate;

	private double AnimateRunTime;

	private List<(int, int)>? RefreshIdContainer = new List<(int, int)>();

	private List<DailyActivityRewardData> RewardDataList = new List<DailyActivityRewardData>();

	private int TotalRewardCount;

	public DailyActivityDefine.IActivityRewardPanelDataAdapter? DataAdapter;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<DailyActivityRewardItem, DailyActivityRewardData>((UUILayoutBase)(object)GetHorizontalLayout(0), OnCreateRewardItem);
	}

	protected override void OnBeforeDestroy()
	{
		RefreshIdContainer = null;
	}

	public void Init()
	{
		DailyActivityDefine.IActivityRewardPanelDataAdapter activityRewardPanelDataAdapter = DataAdapter ?? new DailyActivityRewardAdapter();
		IReadOnlyDictionary<int, DailyActivityDefine.IActivityGoalData> goalMap = activityRewardPanelDataAdapter.GoalMap;
		CurrentValue = activityRewardPanelDataAdapter.CurrentValue;
		MaxValue = activityRewardPanelDataAdapter.MaxValue;
		double num = ((MaxValue > 0.0) ? (CurrentValue / MaxValue) : 0.0);
		int count = goalMap.Count;
		List<DailyActivityRewardData> list = new List<DailyActivityRewardData>();
		foreach (DailyActivityDefine.IActivityGoalData value in goalMap.Values)
		{
			list.Add(new DailyActivityRewardData(value.Id, num, count));
		}
		TotalRewardCount = list.Count;
		if (TotalRewardCount > 0)
		{
			RewardDataList = list;
			RewardLayout.RefreshByData(list);
			SetProgressBarPercent(num);
		}
	}

	public UUIItem? GetRewardItemByIndex(int index)
	{
		return RewardLayout.GetItemByIndex(index);
	}

	private void RefreshAllRewardItem()
	{
		foreach (DailyActivityRewardItem layoutItem in RewardLayout.GetLayoutItemList())
		{
			layoutItem.RefreshSelf();
		}
	}

	private void RefreshRewardItem(int goalId)
	{
		int num = -1;
		for (int i = 0; i < RewardDataList.Count; i++)
		{
			if (RewardDataList[i].RewardId == goalId)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			RewardLayout.GetLayoutItemList()[num].RefreshSelf();
		}
	}

	private void RefreshRewardItemDynamic(double value)
	{
		if (RefreshIdContainer.Count != 0)
		{
			(int, int) tuple = RefreshIdContainer[0];
			if ((double)tuple.Item1 <= value)
			{
				RefreshRewardItem(tuple.Item2);
				RefreshIdContainer.RemoveAt(0);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayItemRewardAnimAsync_003Ed__20))]
	private UniTask PlayItemRewardAnimAsync(int goalId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayItemRewardAnimAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.goalId = goalId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayItemRewardAnimAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGroupPlayItemRewardAnimAsync_003Ed__21))]
	private UniTask GroupPlayItemRewardAnimAsync(List<int> goalIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGroupPlayItemRewardAnimAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.goalIds = goalIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGroupPlayItemRewardAnimAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void GroupPlayItemRewardAnim(List<int> goalIds)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass22_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass22_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.goalIds = goalIds;
		UiAsyncTask task = new UiAsyncTask("Reward", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass22_0._003C_003CGroupPlayItemRewardAnim_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass22_0._003C_003CGroupPlayItemRewardAnim_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass22_0._003C_003CGroupPlayItemRewardAnim_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	public void OnTickRefresh(float deltaTime)
	{
		if (IsShowAnimate)
		{
			AnimateRunTime += (double)deltaTime * TimeUtil.Instance.Millisecond;
			double num = ((AnimateRunTime / 0.5 > 1.0) ? 1.0 : (AnimateRunTime / 0.5));
			CurrentValue = MathUtils.Instance.Lerp(CurrentSaveValue, (double)GoalValue, num);
			double progressBarPercent = ((MaxValue > 0.0) ? (CurrentValue / MaxValue) : 0.0);
			RefreshRewardItemDynamic(CurrentValue);
			SetProgressBarPercent(progressBarPercent);
			if (CurrentValue == (double)GoalValue)
			{
				EndProgressAnimate();
			}
		}
	}

	private void SetProgressBarPercent(double percent)
	{
		foreach (DailyActivityRewardItem layoutItem in RewardLayout.GetLayoutItemList())
		{
			layoutItem.RefreshProgress(percent);
		}
	}

	private void StartProgressAnimate(float goalValue)
	{
		GoalValue = goalValue;
		CurrentSaveValue = CurrentValue;
		AnimateRunTime = 0.0;
		IsShowAnimate = true;
	}

	private void EndProgressAnimate()
	{
		IsShowAnimate = false;
		CurrentValue = GoalValue;
		double progressBarPercent = ((MaxValue > 0.0) ? MathUtils.Instance.Clamp((double)GoalValue / MaxValue, 0.0, 1.0) : 0.0);
		RefreshAllRewardItem();
		SetProgressBarPercent(progressBarPercent);
	}

	public void RefreshProgressBarDynamic(float value)
	{
		if ((double)value <= CurrentValue)
		{
			return;
		}
		if (IsShowAnimate)
		{
			EndProgressAnimate();
		}
		IReadOnlyDictionary<int, DailyActivityDefine.IActivityGoalData> goalMap = (DataAdapter ?? new DailyActivityRewardAdapter()).GoalMap;
		RefreshIdContainer = new List<(int, int)>();
		foreach (KeyValuePair<int, DailyActivityDefine.IActivityGoalData> item in goalMap)
		{
			int key = item.Key;
			DailyActivityDefine.IActivityGoalData value2 = item.Value;
			if (CurrentValue < (double)value2.Goal && (float)value2.Goal <= value)
			{
				RefreshIdContainer.Add((value2.Goal, key));
			}
		}
		StartProgressAnimate(value);
	}

	private void OnRewardTake(IReadOnlyList<int> ids)
	{
		foreach (int id in ids)
		{
			RefreshRewardItem(id);
		}
	}

	private void RequestGetAllAvailableReward()
	{
		DailyActivityDefine.IActivityRewardPanelDataAdapter activityRewardPanelDataAdapter = DataAdapter ?? new DailyActivityRewardAdapter();
		List<int> idList = activityRewardPanelDataAdapter.GetCanRewardIdList();
		Action onClose = () =>
		{
			GroupPlayItemRewardAnim(idList);
		};
		activityRewardPanelDataAdapter.RequestReward(idList, onClose);
	}

	private DailyActivityRewardItem OnCreateRewardItem()
	{
		return new DailyActivityRewardItem
		{
			RewardRequestDelegate = RequestGetAllAvailableReward,
			DataAdapter = DataAdapter
		};
	}
}

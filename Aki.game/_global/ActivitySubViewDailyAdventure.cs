using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewDailyAdventure : ActivitySubViewBase
{
	private class ESubViewComponents
	{
		public const int TxtName = 0;

		public const int TxtInfo = 1;

		public const int TexMap = 2;

		public const int PanelQuest = 3;

		public const int TxtTitle = 4;

		public const int PanelTime = 5;

		public const int TxtTime = 6;

		public const int TxtProgress = 7;

		public const int PanelReward = 8;

		public const int Reward1 = 9;

		public const int Reward2 = 10;

		public const int Reward3 = 11;

		public const int Reward4 = 12;

		public const int Reward5 = 13;

		public const int ProgressNiagara = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRewardItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AActor itemActor;

		public ActivitySubViewDailyAdventure _003C_003E4__this;

		private DailyAdventureRewardItem _003CrewardItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewDailyAdventure activitySubViewDailyAdventure = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CrewardItem_003E5__2 = new DailyAdventureRewardItem();
					UniTask val = _003CrewardItem_003E5__2.CreateThenShowByActorAsync(itemActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardItem_003Ed__11>(ref val2, ref this);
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
				activitySubViewDailyAdventure.RewardItemList.Add(_003CrewardItem_003E5__2);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewDailyAdventure _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewDailyAdventure activitySubViewDailyAdventure = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySubViewDailyAdventure.TaskLayout = new GenericLayout<DailyAdventureTaskItem, DailyAdventureTaskData>((UUILayoutBase)(object)activitySubViewDailyAdventure.GetVerticalLayout(3), activitySubViewDailyAdventure.InitQuestItem);
					int[] array = new int[5] { 9, 10, 11, 12, 13 };
					List<UniTask> list = new List<UniTask>();
					int[] array2 = array;
					foreach (int name in array2)
					{
						list.Add(activitySubViewDailyAdventure.CreateRewardItem(((UActorComponent)activitySubViewDailyAdventure.GetItem(name)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	protected ActivityDailyAdventureData? DailyAdventureData;

	protected GenericLayout<DailyAdventureTaskItem, DailyAdventureTaskData>? TaskLayout;

	protected List<DailyAdventureRewardItem> RewardItemList = new List<DailyAdventureRewardItem>();

	private UUIItem? PanelTime;

	private UUIText? TextTime;

	private UUINiagara? NiagaraProgressItem;

	private int ProgressPoint;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		DailyAdventureData = ActivityBaseData as ActivityDailyAdventureData;
		ProgressPoint = DailyAdventureData.ProgressPoint;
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

	[AsyncStateMachine(typeof(_003CCreateRewardItem_003Ed__11))]
	private UniTask CreateRewardItem(AActor itemActor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemActor = itemActor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		PanelTime = GetItem(5);
		TextTime = GetText(6);
		NiagaraProgressItem = GetUiNiagara(14);
		((UUIItem)NiagaraProgressItem).SetUIActive(false);
		RefreshInfo();
	}

	protected override void OnBeforeDestroy()
	{
		NiagaraProgressItem.DeactivateSystem();
		((UUIItem)NiagaraProgressItem).SetUIActive(false);
	}

	private DailyAdventureTaskItem InitQuestItem()
	{
		return new DailyAdventureTaskItem();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
		EventSystem.Instance.Add(EEventName.ActivityCrossDayRefresh, (Action)OnActivityCrossDayRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
		EventSystem.Instance.Remove(EEventName.ActivityCrossDayRefresh, (Action)OnActivityCrossDayRefresh);
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (id == ActivityBaseData.Id)
		{
			RefreshTask();
			RefreshReward();
		}
	}

	protected override void OnRefreshView()
	{
		RefreshTimerText();
		RefreshTask();
		RefreshReward();
		DailyAdventureData.ReadDailyTips();
	}

	private void RefreshInfo()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		GetText(4).SetText(DailyAdventureData.GetTitle(), true);
		Nullable activityDailyAdventureConfig = ActivityDailyAdventureConfig.Instance.GetActivityDailyAdventureConfig(DailyAdventureData.Id);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		DailyAdventureActivity value = activityDailyAdventureConfig.Value;
		instance.SetLocalTextNew(text, value.AreaTitle);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(1);
		value = activityDailyAdventureConfig.Value;
		instance2.SetLocalTextNew(text2, value.AreaDescription);
		UUITexture texture = GetTexture(2);
		((UUIItem)texture).SetUIActive(false);
		value = activityDailyAdventureConfig.Value;
		SetTextureByPath(value.AreaPic, texture, null, (bool _) =>
		{
			((UUIItem)texture).SetUIActive(true);
		});
	}

	private void RefreshTask()
	{
		List<DailyAdventureTaskData> allTaskInfo = DailyAdventureData.GetAllTaskInfo();
		TaskLayout.RefreshByData(allTaskInfo);
	}

	private void RefreshReward()
	{
		GetText(7).SetText(DailyAdventureData.ProgressPoint.ToString(), true);
		if (DailyAdventureData.ProgressPoint > ProgressPoint)
		{
			((UUIItem)NiagaraProgressItem).SetUIActive(true);
			NiagaraProgressItem.ActivateSystem(true);
		}
		ProgressPoint = DailyAdventureData.ProgressPoint;
		List<DailyAdventureRewardData> allPointReward = DailyAdventureData.GetAllPointReward();
		for (int i = 0; i < allPointReward.Count && i < RewardItemList.Count; i++)
		{
			RewardItemList[i].Refresh(allPointReward[i]);
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void RefreshTimerText()
	{
		var (flag, text, _) = GetTimeVisibleAndRemainTime();
		PanelTime.SetUIActive(flag);
		if (flag)
		{
			TextTime.SetText(text, true);
		}
	}

	private void OnActivityCrossDayRefresh()
	{
		if (DailyAdventureData.CheckIfInShowTime())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DailyAdventureRefresh);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}
}

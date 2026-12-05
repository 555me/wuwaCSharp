using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace ActivityNamespace.MapTravel.MapTravelSubViewTravelTask;

internal class AreaLayout : GridProxyAbstract<MapTravelAreaData>
{
	private class ELayoutDefine
	{
		public const int Title = 0;

		public const int Layout = 1;

		public const int TaskItem = 2;

		public const int LockTaskItem = 3;

		public const int PanelTitle = 4;

		public const int LockItem = 5;

		public const int FinishedItem = 6;

		public const int TexIcon = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AreaLayout _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AreaLayout areaLayout = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					areaLayout.LockItem = new TaskLockItem(areaLayout.ActivityBaseData);
					UniTask val = areaLayout.LockItem.CreateByActorAsync(((UActorComponent)areaLayout.GetItem(3)).GetOwner());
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
				areaLayout.LevelSequencePlayer = new LevelSequencePlayer(areaLayout.RootItem);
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
	private struct _003CWaitRefreshDone_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AreaLayout _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AreaLayout areaLayout = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0082;
				}
				if (areaLayout.IsLoading)
				{
					areaLayout.LoadingPromise = new CustomPromise();
					UniTask promise = areaLayout.LoadingPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitRefreshDone_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0082;
				}
				goto end_IL_000e;
				IL_0082:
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

	private ActivityMapTravelData ActivityBaseData;

	protected GenericLayout<TaskNormalItem, ActivityTaskData>? TaskLayout;

	private TaskLockItem? LockItem;

	private CustomPromise? LoadingPromise;

	private bool IsLoading;

	private bool IsUnlock;

	protected LevelSequencePlayer? LevelSequencePlayer;

	public AreaLayout(ActivityMapTravelData ActivityBaseData)
	{
		this.ActivityBaseData = ActivityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		TaskLayout = new GenericLayout<TaskNormalItem, ActivityTaskData>((UUILayoutBase)(object)GetVerticalLayout(1), InitItem);
	}

	private TaskNormalItem InitItem()
	{
		TaskNormalItem taskNormalItem = new TaskNormalItem(ActivityBaseData);
		taskNormalItem.SetBtnClickCallback(() =>
		{
			List<int> list = ((TaskLayout == null) ? null : new List<ActivityTaskData>(TaskLayout.GetDatas()).FindAll((ActivityTaskData data) => data.Status == EActivityTaskState.FinishedAndUnclaimed).ConvertAll((ActivityTaskData data) => data.Id));
			if (list != null)
			{
				ActivityMapTravelController.Instance.RequestMultiMapTravelTaskReward(list);
			}
		});
		return taskNormalItem;
	}

	public override void Refresh(MapTravelAreaData data, bool isSelected, int gridIndex)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		IsLoading = true;
		IsUnlock = data.IsUnlock;
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(data.AreaId);
		Nullable areaConfig = ActivityMapTravelConfig.Instance.GetAreaConfig(data.AreaId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		Area value = areaInfo.Value;
		instance.SetLocalTextNew(text, value.Title);
		bool uIActive = true;
		foreach (int item in data.TravelTaskIdSet)
		{
			if (ActivityBaseData.AreaTaskMap[item].Status != EActivityTaskState.FinishedAndClaimed)
			{
				uIActive = false;
				break;
			}
		}
		UUIText? text2 = GetText(0);
		bool flag = !data.IsUnlock;
		Nullable val = ((UUIItem)GetText(0)).changeColor;
		((UUIItem)text2).SetChangeColor(flag, ref val);
		UUITexture? texture = GetTexture(7);
		bool flag2 = !data.IsUnlock;
		val = ((UUIItem)GetTexture(7)).changeColor;
		((UUIItem)texture).SetChangeColor(flag2, ref val);
		GetItem(5).SetUIActive(!data.IsUnlock);
		GetItem(6).SetUIActive(uIActive);
		List<ActivityTaskData> data2 = new List<ActivityTaskData>();
		LockItem.SetActive(!data.IsUnlock);
		if (data.IsUnlock)
		{
			TryUnlockArea(data);
			data2 = ActivityBaseData.GetAreaTaskDataList(data.AreaId);
		}
		else
		{
			MapTravelLockAreaData mapTravelLockAreaData = new MapTravelLockAreaData(data.AreaId);
			TravelTaskArea value2 = areaConfig.Value;
			mapTravelLockAreaData.ConditionGroupId = value2.UnLockCondition;
			value2 = areaConfig.Value;
			mapTravelLockAreaData.JumpId = value2.UnlockAccessId;
			LockItem.Refresh(mapTravelLockAreaData);
		}
		TaskLayout.RefreshByData(data2, () =>
		{
			IsLoading = false;
			TaskLayout.BindLateUpdate((float _) =>
			{
				TaskLayout.UnBindLateUpdate();
				CustomPromise? loadingPromise = LoadingPromise;
				if (loadingPromise != null)
				{
					loadingPromise.SetResult();
				}
			});
		});
	}

	[AsyncStateMachine(typeof(_003CWaitRefreshDone_003Ed__14))]
	public UniTask WaitRefreshDone()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitRefreshDone_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitRefreshDone_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryUnlockArea(MapTravelAreaData data)
	{
		if (ActivityBaseData.GetAreaNewUnlockState(data.AreaId))
		{
			ActivityBaseData.SaveFirstCheckRedDotState(EMapTravelSaveFlag.AreaNewUnlock, data.AreaId);
			LevelSequencePlayer.PlayLevelSequenceByName("Unlock", blockClick: true);
		}
	}

	public UUIItem? GetFirstItem()
	{
		if (IsUnlock)
		{
			return TaskLayout.GetItemByIndex(0);
		}
		return LockItem?.GetRootItem();
	}
}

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

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class AreaLayout : GridProxyAbstract<AreaLayoutItemData>, IDynamicScrollItem<AreaLayoutItemData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AreaLayout _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AreaLayout CS_0024_003C_003E8__locals14 = _003C_003E4__this;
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
						goto IL_013a;
					}
					val2 = CS_0024_003C_003E8__locals14.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__8>(ref val, ref this);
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
				CS_0024_003C_003E8__locals14.LockItem = new RoadBookTaskLockItem(CS_0024_003C_003E8__locals14.ActivityBaseData);
				CS_0024_003C_003E8__locals14.NormalItem = new RoadBookTaskNormalItem(CS_0024_003C_003E8__locals14.ActivityBaseData);
				val2 = UniTask.WhenAll(new UniTask[2]
				{
					CS_0024_003C_003E8__locals14.LockItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(3)).GetOwner()),
					CS_0024_003C_003E8__locals14.NormalItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(2)).GetOwner())
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_013a;
				IL_013a:
				val.GetResult();
				CS_0024_003C_003E8__locals14.NormalItem.SetBtnClickCallback(() =>
				{
					List<ActivityTaskData> areaTaskDataList = CS_0024_003C_003E8__locals14.ActivityBaseData.GetAreaTaskDataList(CS_0024_003C_003E8__locals14.AreaData.AreaId);
					List<int> list = new List<int>();
					foreach (ActivityTaskData item in areaTaskDataList)
					{
						if (item.Status == EActivityTaskState.FinishedAndUnclaimed)
						{
							list.Add(item.Id);
						}
					}
					if (list.Count > 0)
					{
						ActivityRoadBookController.Instance.RequestMultiRoadBookTaskReward(list.ToArray());
					}
				});
				CS_0024_003C_003E8__locals14.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals14.RootItem);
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

	protected GenericLayout<RoadBookTaskNormalItem, ActivityTaskData>? TaskLayout;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private RoadBookTaskLockItem? LockItem;

	private RoadBookTaskNormalItem? NormalItem;

	private RoadBookAreaData? AreaData;

	protected ActivityRoadBookData ActivityBaseData;

	public AreaLayout(ActivityRoadBookData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUITexture))
		};
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__8))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Update(AreaLayoutItemData data, int index)
	{
		Refresh(data, isSelected: false, index);
	}

	public override void Refresh(AreaLayoutItemData data, bool isSelected, int gridIndex)
	{
		AreaData = data.AreaData;
		if (data.IsTitle)
		{
			RefreshTitle(data.AreaData);
		}
		else
		{
			RefreshTask(data.TaskData);
		}
	}

	private void RefreshTitle(RoadBookAreaData areaData)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		Area value = AreaConfig.Instance.GetAreaInfo(areaData.AreaId).Value;
		GetItem(4).SetUIActive(true);
		((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().SetUIActive(false);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), value.Title);
		bool uIActive = true;
		foreach (int item in areaData.TravelTaskIdSet)
		{
			if (ActivityBaseData.AreaTaskMap.TryGetValue(item, out ActivityTaskData value2) && value2.Status != EActivityTaskState.FinishedAndClaimed)
			{
				uIActive = false;
				break;
			}
		}
		UUIText? text = GetText(0);
		bool flag = !areaData.IsUnlock;
		Nullable val = ((UUIItem)GetText(0)).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		UUITexture? texture = GetTexture(7);
		bool flag2 = !areaData.IsUnlock;
		val = ((UUIItem)GetTexture(7)).changeColor;
		((UUIItem)texture).SetChangeColor(flag2, ref val);
		GetItem(3).SetUIActive(!areaData.IsUnlock);
		GetItem(6).SetUIActive(uIActive);
		if (!areaData.IsUnlock)
		{
			RoadBookLockAreaData roadBookLockAreaData = new RoadBookLockAreaData(areaData.AreaId);
			RoadBookArea value3 = ActivityRoadBookConfig.Instance.GetAreaConfig(areaData.AreaId).Value;
			roadBookLockAreaData.ConditionGroupId = value3.UnLockCondition;
			roadBookLockAreaData.JumpId = value3.UnlockAccessId;
			LockItem.Refresh(roadBookLockAreaData, isSelected: false, 0);
		}
	}

	private void RefreshTask(ActivityTaskData taskData)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		GetItem(4).SetUIActive(false);
		((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().SetUIActive(true);
		NormalItem.Refresh(taskData, isSelected: false, 0);
	}

	public void PlayUnlockAnim()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Unlock", blockClick: true);
	}

	public UUIItem? GetFirstItem()
	{
		return TaskLayout.GetItemByIndex(0);
	}

	public AUIBaseActor? GetUsingItem(AreaLayoutItemData data)
	{
		if (data.IsTitle)
		{
			AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
			return (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
		}
		AActor owner2 = ((UActorComponent)GetRootItem()).GetOwner();
		return (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null);
	}

	public void ClearItem()
	{
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		LockItem = null;
		NormalItem = null;
		AreaData = null;
	}
}

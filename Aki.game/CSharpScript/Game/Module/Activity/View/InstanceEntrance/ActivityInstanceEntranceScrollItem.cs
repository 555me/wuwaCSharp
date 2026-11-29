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

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityInstanceEntranceScrollItem : UiPanelBase, IDynamicScrollItem<ActivityEntranceItemData>
{
	private enum EComponent
	{
		InstanceSeriesItem,
		InstanceItem,
		LockInstanceSeriesItem,
		LockInstanceItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityInstanceEntranceScrollItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityInstanceEntranceScrollItem activityInstanceEntranceScrollItem = _003C_003E4__this;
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
						goto IL_00d7;
					}
					val2 = activityInstanceEntranceScrollItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__7>(ref val, ref this);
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
				val2 = activityInstanceEntranceScrollItem.InitChildItem();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_00d7;
				IL_00d7:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitChildItem_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityInstanceEntranceScrollItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityInstanceEntranceScrollItem activityInstanceEntranceScrollItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityInstanceEntranceScrollItem.MainContentItem = new MainContentItem();
					activityInstanceEntranceScrollItem.SubContentItem = new SubContentItem();
					activityInstanceEntranceScrollItem.LockMainContentItem = new MainContentItem();
					activityInstanceEntranceScrollItem.LockSubContentItem = new SubContentItem();
					activityInstanceEntranceScrollItem.AddChild(activityInstanceEntranceScrollItem.MainContentItem);
					activityInstanceEntranceScrollItem.AddChild(activityInstanceEntranceScrollItem.SubContentItem);
					activityInstanceEntranceScrollItem.AddChild(activityInstanceEntranceScrollItem.LockMainContentItem);
					activityInstanceEntranceScrollItem.AddChild(activityInstanceEntranceScrollItem.LockSubContentItem);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						activityInstanceEntranceScrollItem.MainContentItem.CreateByActorAsync(((UActorComponent)activityInstanceEntranceScrollItem.GetItem(0)).GetOwner()),
						activityInstanceEntranceScrollItem.SubContentItem.CreateByActorAsync(((UActorComponent)activityInstanceEntranceScrollItem.GetItem(1)).GetOwner()),
						activityInstanceEntranceScrollItem.LockMainContentItem.CreateByActorAsync(((UActorComponent)activityInstanceEntranceScrollItem.GetItem(2)).GetOwner()),
						activityInstanceEntranceScrollItem.LockSubContentItem.CreateByActorAsync(((UActorComponent)activityInstanceEntranceScrollItem.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChildItem_003Ed__9>(ref val2, ref this);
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

	protected ActivityEntranceItemData? Data;

	private MainContentItem? MainContentItem;

	private SubContentItem? SubContentItem;

	private MainContentItem? LockMainContentItem;

	private SubContentItem? LockSubContentItem;

	private UUIItem? CurrentUsingItem;

	[AsyncStateMachine(typeof(_003CInit_003Ed__7))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CInitChildItem_003Ed__9))]
	private UniTask InitChildItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChildItem_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChildItem_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public AUIBaseActor GetUsingItem(ActivityEntranceItemData data)
	{
		bool flag = !data.GetLockState();
		if (data.GetStyle() == 0)
		{
			AActor owner = ((UActorComponent)(flag ? GetItem(0) : GetItem(2))).GetOwner();
			return (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		}
		AActor owner2 = ((UActorComponent)(flag ? GetItem(1) : GetItem(3))).GetOwner();
		return (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
	}

	public void Update(ActivityEntranceItemData data, int index)
	{
		Data = data;
		bool flag = !data.GetLockState();
		int style = data.GetStyle();
		if (style == 0)
		{
			if (flag)
			{
				MainContentItem.RefreshView(data);
			}
			else
			{
				LockMainContentItem.RefreshView(data);
			}
		}
		else if (flag)
		{
			SubContentItem.RefreshView(data);
		}
		else
		{
			LockSubContentItem.RefreshView(data);
		}
		UUIItem val = null;
		if (style != 0)
		{
			val = (flag ? GetItem(1) : GetItem(3));
		}
		else
		{
			val = (flag ? GetItem(0) : GetItem(2));
		}
		if (CurrentUsingItem != val)
		{
			UUIItem? currentUsingItem = CurrentUsingItem;
			if (currentUsingItem != null)
			{
				currentUsingItem.SetUIActive(false);
			}
		}
		CurrentUsingItem = val;
		UUIItem? currentUsingItem2 = CurrentUsingItem;
		if (currentUsingItem2 != null)
		{
			currentUsingItem2.SetUIActive(true);
		}
	}

	public void ClearItem()
	{
		Destroy();
	}
}

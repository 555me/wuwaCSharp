using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerWaveView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EChildType
	{
		public const int PnlMission = 0;

		public const int PnlWaveHor = 1;

		public const int PnlWaveItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddWaveItem_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerWaveView _003C_003E4__this;

		public RoleTowerWaveRecordData record;

		private RoleTowerWaveTipsItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerWaveView roleTowerWaveView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				}
				UUIItem item = roleTowerWaveView.GetItem(2);
				UUIVerticalLayout? verticalLayout = roleTowerWaveView.GetVerticalLayout(1);
				UUIItem val2 = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).RootUIComp.Get() : null);
				if (item != null && val2 != null)
				{
					UUIItem val3 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)val2);
					val3.SetHierarchyIndex(0);
					val3.SetUIActive(true);
					_003Citem_003E5__2 = new RoleTowerWaveTipsItem();
					roleTowerWaveView.WaveItems[record] = _003Citem_003E5__2;
					roleTowerWaveView.NewestItem?.SetNewest(isNewest: false);
					roleTowerWaveView.NewestItem = _003Citem_003E5__2;
					UniTask val4 = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val3).GetOwner());
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddWaveItem_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0109;
				}
				goto end_IL_000e;
				IL_0109:
				val.GetResult();
				if (roleTowerWaveView.IsViewDestroyed || !roleTowerWaveView.WaveItems.TryGetValue(record, out RoleTowerWaveTipsItem value) || value != _003Citem_003E5__2)
				{
					_003Citem_003E5__2.Destroy();
				}
				else
				{
					_003Citem_003E5__2.Refresh(record, isSelected: false, 0);
					_003Citem_003E5__2.SetNewest(roleTowerWaveView.NewestItem == _003Citem_003E5__2);
					_003Citem_003E5__2.IsBound = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	private const float WaveItemShowMs = 5000f;

	private const int MaxWaveItemCount = 2;

	private readonly HashSet<RoleTowerWaveRecordData> ShownRecords = new HashSet<RoleTowerWaveRecordData>();

	private readonly Dictionary<RoleTowerWaveRecordData, RoleTowerWaveTipsItem> WaveItems = new Dictionary<RoleTowerWaveRecordData, RoleTowerWaveTipsItem>();

	private RoleTowerWaveTipsItem? NewestItem;

	private readonly List<RoleTowerWaveRecordData> DisplayOrder = new List<RoleTowerWaveRecordData>();

	private readonly Dictionary<RoleTowerWaveRecordData, TimerHandle> RemoveTimers = new Dictionary<RoleTowerWaveRecordData, TimerHandle>();

	private bool IsViewDestroyed;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoleTowerBattleWaveUpdate, (Action)OnWaveUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleTowerBattleWaveUpdate, (Action)OnWaveUpdate);
	}

	protected override void OnBeforeShow()
	{
		OnWaveUpdate();
	}

	protected override void OnBeforeDestroy()
	{
		IsViewDestroyed = true;
		foreach (TimerHandle value in RemoveTimers.Values)
		{
			TimerSystem.RealTimeInstance.Remove(value);
		}
		RemoveTimers.Clear();
		WaveItems.Clear();
		DisplayOrder.Clear();
		NewestItem = null;
	}

	private void OnWaveUpdate()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		IReadOnlyList<RoleTowerWaveRecordData> battleWaveRecords = RoleTowerModel.Instance.GetBattleWaveRecords();
		for (int num = battleWaveRecords.Count - 1; num >= 0; num--)
		{
			RoleTowerWaveRecordData record = battleWaveRecords[num];
			if (!ShownRecords.Add(record))
			{
				if (WaveItems.TryGetValue(record, out RoleTowerWaveTipsItem value) && value.IsBound)
				{
					value.Refresh(record, isSelected: false, 0);
				}
			}
			else
			{
				DisplayOrder.Insert(0, record);
				UniTaskExtensions.Forget(AddWaveItem(record));
				TrimOverflow();
				TimerHandle val = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
				{
					OnWaveItemExpire(record);
				}), 5000f, (Stat)null, (string)null, true, 1f);
				if (val != null)
				{
					RemoveTimers[record] = val;
				}
			}
		}
	}

	[AsyncStateMachine(typeof(_003CAddWaveItem_003Ed__17))]
	private UniTask AddWaveItem(RoleTowerWaveRecordData record)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAddWaveItem_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.record = record;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddWaveItem_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnWaveItemExpire(RoleTowerWaveRecordData record)
	{
		RemoveWaveItem(record);
	}

	private void TrimOverflow()
	{
		while (DisplayOrder.Count > 2)
		{
			RemoveWaveItem(DisplayOrder[DisplayOrder.Count - 1]);
		}
	}

	private void RemoveWaveItem(RoleTowerWaveRecordData record)
	{
		DisplayOrder.Remove(record);
		if (RemoveTimers.Remove(record, out TimerHandle value) && value != null)
		{
			TimerSystem.RealTimeInstance.Remove(value);
		}
		if (!WaveItems.Remove(record, out RoleTowerWaveTipsItem item))
		{
			return;
		}
		if (NewestItem == item)
		{
			NewestItem = null;
		}
		if (item.IsBound)
		{
			item.PlayClose(() =>
			{
				item.Destroy();
			});
		}
	}
}

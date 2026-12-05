using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public abstract class SlotPresenterBase<T> : ISlotPresenter where T : FormationSlotBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAllAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISlotPresenterCreateConfig config;

		public SlotPresenterBase<T> _003C_003E4__this;

		private FormationDragData _003CdragData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SlotPresenterBase<T> slotPresenterBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val4;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d2;
					}
					List<UniTask> list = new List<UniTask>();
					int num2 = 1;
					IEnumerator<int> enumerator = config.SlotKeys.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							UUIItem val2 = config.GetItem(current);
							T val3 = slotPresenterBase.CreateSlotView(num2, config.Provider);
							slotPresenterBase.BindDragHandlers(val3);
							val3.BindOnSelectRole(config.OnAddRole);
							list.Add(val3.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()));
							slotPresenterBase.Add(val3);
							num2++;
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					val4 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllAsync_003Ed__11>(ref val, ref this);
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
				_003CdragData_003E5__2 = new FormationDragData();
				_003CdragData_003E5__2.DraggableSlots = slotPresenterBase.Items.ConvertAll((Converter<T, IDraggableSlot>)((T item) => item));
				val4 = slotPresenterBase.InitializeDragRoleItemAsync(config, _003CdragData_003E5__2);
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_01d2;
				IL_01d2:
				val.GetResult();
				_003CdragData_003E5__2.ExchangeRoleCallBack = config.ExchangeCallback;
				slotPresenterBase.DragData = _003CdragData_003E5__2;
				FormationViewDragController.InitDragData(_003CdragData_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdragData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdragData_003E5__2 = null;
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
	private struct _003CInitializeDragRoleItemAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISlotPresenterCreateConfig config;

		public SlotPresenterBase<T> _003C_003E4__this;

		public FormationDragData dragData;

		private FormationRoleDragItem _003CdragRoleItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SlotPresenterBase<T> slotPresenterBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AActor owner = ((UActorComponent)config.GetItem(config.DragRoleItemKey)).GetOwner();
					_003CdragRoleItem_003E5__2 = slotPresenterBase.CreateDragRoleItem();
					UniTask val = _003CdragRoleItem_003E5__2.CreateByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeDragRoleItemAsync_003Ed__4>(ref val2, ref this);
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
				dragData.DragRoleItem = _003CdragRoleItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdragRoleItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdragRoleItem_003E5__2 = null;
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

	protected readonly List<T> Items = new List<T>();

	protected FormationDragData? DragData;

	protected abstract T CreateSlotView(int position, IFormationProvider provider);

	protected abstract FormationRoleDragItem CreateDragRoleItem();

	[AsyncStateMachine(typeof(SlotPresenterBase<>._003CInitializeDragRoleItemAsync_003Ed__4))]
	protected virtual UniTask InitializeDragRoleItemAsync(ISlotPresenterCreateConfig config, FormationDragData dragData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeDragRoleItemAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj.dragData = dragData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeDragRoleItemAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected abstract void DestroyItem(T item);

	public void Add(T item)
	{
		Items.Add(item);
	}

	public T? GetByPosition(int position)
	{
		if (position <= 0 || position > Items.Count)
		{
			return null;
		}
		return Items[position - 1];
	}

	public void Refresh(int position, IRoleSlotDisplayData data)
	{
		GetByPosition(position)?.Refresh(data);
	}

	public void Reset(int position)
	{
		GetByPosition(position)?.ResetRole();
	}

	public void ResetAll()
	{
		foreach (T item in Items)
		{
			item.ResetRole();
		}
	}

	[AsyncStateMachine(typeof(SlotPresenterBase<>._003CCreateAllAsync_003Ed__11))]
	public UniTask CreateAllAsync(ISlotPresenterCreateConfig config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ActivateDragData()
	{
		if (DragData != null)
		{
			FormationViewDragController.InitDragData(DragData);
		}
	}

	public void BindDragHandlers(T slot)
	{
		slot.OnPointDown = FormationViewDragController.OnFormationRoleViewPointDown;
		slot.OnGamePadDown = FormationViewDragController.OnFormationRoleViewGamePadDown;
		slot.CanStartDrag = FormationViewDragController.CanFormationRoleViewStartDrag;
		slot.OnDragStart = FormationViewDragController.OnFormationRoleViewStartDrag;
		slot.OnDragMove = FormationViewDragController.OnFormationRoleViewMoveDrag;
		slot.OnDragEnd = FormationViewDragController.OnFormationRoleViewEndDrag;
	}

	public virtual void DestroyAll()
	{
		foreach (T item in Items)
		{
			DestroyItem(item);
		}
		Items.Clear();
		if (DragData != null)
		{
			FormationViewDragController.ClearDragData(DragData);
			DragData = null;
		}
	}

	public void OnTick(float delta)
	{
		foreach (T item in Items)
		{
			item.OnTick(delta);
		}
	}

	public virtual void OnHandleLoadScene()
	{
	}

	public virtual void OnHandleReleaseScene()
	{
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SlotPresenter3D : SlotPresenterBase<FormationRoleItem>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDragVisualsAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SlotPresenter3D _003C_003E4__this;

		public UUIItem mount;

		public FormationDragData dragData;

		private FormationRoleDragAvatarItem _003CdragRoleItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SlotPresenter3D slotPresenter3D = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CdragRoleItem_003E5__2 = slotPresenter3D.CreateDragRoleItem();
					slotPresenter3D.DragRoleItem = _003CdragRoleItem_003E5__2;
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						slotPresenter3D.CreateSlotDragAvatarItemsAsync(),
						_003CdragRoleItem_003E5__2.CreateByPathAsync("/Game/Aki/UI/UIResources/UiTeam/Prefabs/UiItem_TeamRoleSlotC.UiItem_TeamRoleSlotC", mount)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDragVisualsAsync_003Ed__8>(ref val2, ref this);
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
				if (slotPresenter3D.DragData != dragData || _003CdragRoleItem_003E5__2.IsDestroyOrDestroying || _003CdragRoleItem_003E5__2.IsPendingDestroy)
				{
					slotPresenter3D.DestroyDragRoleItem(_003CdragRoleItem_003E5__2);
				}
				else
				{
					_003CdragRoleItem_003E5__2.SetExchangeState(active: false);
					_003CdragRoleItem_003E5__2.SetBgVisible(visible: false);
					_003CdragRoleItem_003E5__2.SetUiActive(visibility: false);
					dragData.DragRoleItem = _003CdragRoleItem_003E5__2;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateSlotDragAvatarItemsAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SlotPresenter3D _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SlotPresenter3D slotPresenter3D = _003C_003E4__this;
			try
			{
				Awaiter<bool[]> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<bool>(EnumerableAsyncExtensions.Select<FormationRoleItem, bool>((IEnumerable<FormationRoleItem>)slotPresenter3D.Items, (Func<FormationRoleItem, UniTask<bool>>)((FormationRoleItem item) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						return item.CreateDragAvatarItemAsync();
					}))).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CCreateSlotDragAvatarItemsAsync_003Ed__9>(ref val, ref this);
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
	private struct _003CEnsureDragVisualsAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationDragData dragData;

		public SlotPresenter3D _003C_003E4__this;

		public UUIItem mount;

		private UniTask _003Cpromise_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SlotPresenter3D slotPresenter3D = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0087;
				}
				UniTask val;
				if (dragData.DragRoleItem == null && slotPresenter3D.DragData == dragData && ((UnrealObject)mount).IsValid())
				{
					if (!slotPresenter3D.DragVisualsCreatePromise.HasValue)
					{
						val = slotPresenter3D.CreateDragVisualsAsync(dragData, mount);
						slotPresenter3D.DragVisualsCreatePromise = val.Preserve();
					}
					_003Cpromise_003E5__2 = slotPresenter3D.DragVisualsCreatePromise.Value;
					goto IL_0087;
				}
				goto end_IL_000e;
				IL_0087:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						val2 = _003Cpromise_003E5__2.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureDragVisualsAsync_003Ed__7>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						ref Nullable dragVisualsCreatePromise = ref slotPresenter3D.DragVisualsCreatePromise;
						if (dragVisualsCreatePromise.HasValue)
						{
							val = dragVisualsCreatePromise.GetValueOrDefault();
							object obj = _003Cpromise_003E5__2;
							if (((object)val/*cast due to constrained. prefix*/).Equals(obj))
							{
								slotPresenter3D.DragVisualsCreatePromise = null;
							}
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__2 = default;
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

	private FormationRoleDragAvatarItem? DragRoleItem;

	private Nullable DragVisualsCreatePromise;

	public List<FormationRoleItem> RoleItems => Items;

	protected override FormationRoleItem CreateSlotView(int position, IFormationProvider provider)
	{
		return new FormationRoleItem(position, provider);
	}

	protected override FormationRoleDragAvatarItem CreateDragRoleItem()
	{
		return new FormationRoleDragAvatarItem();
	}

	protected override UniTask InitializeDragRoleItemAsync(ISlotPresenterCreateConfig config, FormationDragData dragData)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		UUIItem dragRoleItemMount = config.GetItem(config.DragRoleItemKey);
		dragData.PrepareDragVisuals = () =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return EnsureDragVisualsAsync(dragData, dragRoleItemMount);
		};
		return UniTask.CompletedTask;
	}

	[AsyncStateMachine(typeof(_003CEnsureDragVisualsAsync_003Ed__7))]
	private UniTask EnsureDragVisualsAsync(FormationDragData dragData, UUIItem mount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureDragVisualsAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dragData = dragData;
		obj.mount = mount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureDragVisualsAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateDragVisualsAsync_003Ed__8))]
	private UniTask CreateDragVisualsAsync(FormationDragData dragData, UUIItem mount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDragVisualsAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dragData = dragData;
		obj.mount = mount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDragVisualsAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateSlotDragAvatarItemsAsync_003Ed__9))]
	private UniTask CreateSlotDragAvatarItemsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSlotDragAvatarItemsAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSlotDragAvatarItemsAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyDragRoleItem(FormationRoleDragAvatarItem item)
	{
		if (!item.IsDestroyOrDestroying)
		{
			item.Destroy();
		}
		if (DragRoleItem == item)
		{
			DragRoleItem = null;
		}
	}

	public override void DestroyAll()
	{
		DragRoleItem?.Destroy();
		DragRoleItem = null;
		DragVisualsCreatePromise = null;
		base.DestroyAll();
	}

	protected override void DestroyItem(FormationRoleItem item)
	{
		item.DestroyDragAvatarItem();
		item.ResetRole();
	}

	public override void OnHandleLoadScene()
	{
		foreach (FormationRoleItem item in Items)
		{
			item.OnHandleLoadScene();
		}
	}

	public override void OnHandleReleaseScene()
	{
		foreach (FormationRoleItem item in Items)
		{
			item.OnHandleReleaseScene();
		}
	}

	public UniTask<long?> RefreshAndWaitModelLoaded(int position, IRoleSlotDisplayData data)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return GetByPosition(position)?.RefreshAndWaitModelLoaded(data) ?? UniTask.FromResult<long?>((long?)null);
	}
}

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class MarkPanelBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateByPoolResourceIdAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem parentItem;

		public MarkPanelBase _003C_003E4__this;

		public string resourceId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkPanelBase markPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				if (IsParentItemValid(parentItem))
				{
					UniTask val2 = markPanelBase.CreateByResourceIdAsync(resourceId, parentItem, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateByPoolResourceIdAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0087;
				}
				goto end_IL_000e;
				IL_0087:
				val.GetResult();
				if (markPanelBase.IsCreateFailedAfterLoad(parentItem))
				{
					markPanelBase.Destroy();
				}
				else
				{
					UUIItem? rootItem = markPanelBase.RootItem;
					if (rootItem != null)
					{
						rootItem.SetChildrenAdditionalRenderOrder(parentItem.GetAdditionalRenderOrder(), true);
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateThenShowByPoolResourceIdAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem parentItem;

		public MarkPanelBase _003C_003E4__this;

		public string resourceId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkPanelBase markPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				if (IsParentItemValid(parentItem))
				{
					UniTask val2 = markPanelBase.CreateThenShowByResourceIdAsync(resourceId, parentItem, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateThenShowByPoolResourceIdAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				goto end_IL_000e;
				IL_0084:
				val.GetResult();
				if (markPanelBase.IsCreateFailedAfterLoad(parentItem))
				{
					markPanelBase.Destroy();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRecycleToPoolAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MarkPanelBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkPanelBase markPanelBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (markPanelBase.LoadingPromise == null)
					{
						goto IL_0080;
					}
					UniTask task = markPanelBase.LoadingPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRecycleToPoolAsync_003Ed__17>(ref val, ref this);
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
				markPanelBase.LoadingTaskCompletionSource = null;
				goto IL_0080;
				IL_0080:
				markPanelBase.Destroy();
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

	protected UniTaskCompletionSource? LoadingTaskCompletionSource;

	private float? LastVisibleAnchorOffsetX;

	public UniTaskCompletionSource? LoadingPromise => LoadingTaskCompletionSource;

	public bool EventRegistered { get; private set; }

	[AsyncStateMachine(typeof(_003CCreateByPoolResourceIdAsync_003Ed__4))]
	public UniTask CreateByPoolResourceIdAsync(string resourceId, UUIItem? parentItem = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateByPoolResourceIdAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateByPoolResourceIdAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateThenShowByPoolResourceIdAsync_003Ed__5))]
	public UniTask CreateThenShowByPoolResourceIdAsync(string resourceId, UUIItem? parentItem = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateThenShowByPoolResourceIdAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateThenShowByPoolResourceIdAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsCreateFailedAfterLoad(UUIItem? parentItem)
	{
		if (!IsDestroyOrDestroying && !WaitToDestroy && RootItem != null)
		{
			return !IsParentItemValid(parentItem);
		}
		return true;
	}

	private static bool IsParentItemValid(UUIItem? parentItem)
	{
		if (parentItem != null && ((UnrealObject)parentItem).IsValid())
		{
			AActor owner = ((UActorComponent)parentItem).GetOwner();
			if (owner == null)
			{
				return false;
			}
			return ((UnrealObject)owner).IsValid();
		}
		return false;
	}

	protected void DoRegisterEvents()
	{
		if (!EventRegistered)
		{
			EventRegistered = true;
			RegisterEvents();
		}
	}

	protected void DoUnRegisterEvents()
	{
		if (EventRegistered)
		{
			EventRegistered = false;
			UnRegisterEvents();
		}
	}

	public virtual void RegisterEvents()
	{
	}

	public virtual void UnRegisterEvents()
	{
	}

	public virtual void RecycleToPool()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		DoUnRegisterEvents();
		RecycleToPoolAsync();
	}

	[AsyncStateMachine(typeof(_003CRecycleToPoolAsync_003Ed__17))]
	private UniTask RecycleToPoolAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRecycleToPoolAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRecycleToPoolAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		MarkSpritePool.UnRef(ComponentId);
	}

	protected override void OnAfterDestroyImplement()
	{
		MarkSpritePool.UnRef(ComponentId);
	}

	protected override void SetSpriteByPath(string path, UUISprite uiSprite, bool setSize, EUiViewName? syncLoadViewName = null, Action<bool>? callback = null)
	{
		if (string.IsNullOrEmpty(path))
		{
			callback?.Invoke(obj: false);
			return;
		}
		ULGUISpriteData_BaseObject val = MarkSpritePool.Get(ComponentId, path);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			base.SetSpriteByPath(path, uiSprite, setSize, syncLoadViewName, (bool result) =>
			{
				if (result)
				{
					MarkSpritePool.Ref(ComponentId, path, ((UUISpriteBase)uiSprite).GetSprite());
				}
				if (callback != null)
				{
					callback(result);
				}
			});
		}
		else
		{
			CancelSpriteLoad(uiSprite);
			((UUISpriteBase)uiSprite).SetSprite(val, setSize);
			callback?.Invoke(obj: true);
		}
	}

	public void SetVisible(bool visible)
	{
		if (visible)
		{
			RestoreLastVisiblePosition();
			UUIItem? rootItem = RootItem;
			if (rootItem == null || !rootItem.bIsUIActive)
			{
				SetUiActive(visibility: true);
			}
		}
		else
		{
			SaveLastVisiblePosition();
			RootItem.SetAnchorOffsetX(2.1474836E+09f);
		}
	}

	private void SaveLastVisiblePosition()
	{
		LastVisibleAnchorOffsetX = RootItem.GetAnchorOffsetX();
	}

	private void RestoreLastVisiblePosition()
	{
		if (LastVisibleAnchorOffsetX.HasValue)
		{
			RootItem.SetAnchorOffsetX(LastVisibleAnchorOffsetX.Value);
		}
	}
}

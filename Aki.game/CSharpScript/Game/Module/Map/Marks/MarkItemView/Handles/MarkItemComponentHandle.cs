using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public abstract class MarkItemComponentHandle<T>(IMarkItemComponentContext context) : IMarkItemHandle where T : MarkPanelBase, new()
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public MarkItemComponentHandle<T> _003C_003E4__this;

		private Awaiter<T> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkItemComponentHandle<T> markItemComponentHandle = _003C_003E4__this;
			T result;
			try
			{
				Awaiter<T> val;
				if (num != 0)
				{
					val = UniTask.FromResult<T>(markItemComponentHandle.ComponentInternal).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<T>, _003CLoadComponentAsync_003Ed__33>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CPreloadComponentAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MarkItemComponentHandle<T> _003C_003E4__this;

		private Awaiter<T> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkItemComponentHandle<T> markItemComponentHandle = _003C_003E4__this;
			try
			{
				Awaiter<T> val;
				if (num != 0)
				{
					val = markItemComponentHandle.LoadComponentAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<T>, _003CPreloadComponentAsync_003Ed__32>(ref val, ref this);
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

	protected readonly IMarkItemComponentContext Context = context;

	protected T? ComponentInternal;

	private bool _isDisposed;

	protected bool Visible { get; private set; }

	protected bool VisibleDirty { get; private set; }

	public bool IsVisible => Visible;

	public bool IsVisibleDirty => VisibleDirty;

	protected void CleanVisibleDirty()
	{
		VisibleDirty = false;
	}

	protected void MarkVisibleDirty()
	{
		VisibleDirty = true;
	}

	public virtual void ResetVisibleState()
	{
		Visible = false;
		VisibleDirty = ComponentInternal != null;
	}

	public void Init()
	{
		OnInit();
	}

	private bool CanExecuteComponentLogic()
	{
		if (!_isDisposed)
		{
			return Context.CanExecuteComponentLogic();
		}
		return false;
	}

	public void Update()
	{
		if (CanExecuteComponentLogic())
		{
			OnUpdate();
		}
	}

	public void UpdateNoCheck()
	{
		OnUpdate();
	}

	public void SetVisible(bool active)
	{
		if (CanExecuteComponentLogic())
		{
			if (Visible != active)
			{
				Visible = active;
				VisibleDirty = true;
			}
			OnSetVisible(active);
		}
	}

	public void ApplyModified()
	{
		if (CanExecuteComponentLogic())
		{
			OnApplyModified();
		}
	}

	public void ApplyModifiedNoCheck()
	{
		OnApplyModified();
	}

	public void Dispose()
	{
		_isDisposed = true;
		OnDispose();
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnUpdate()
	{
	}

	protected virtual void OnDispose()
	{
		DestroyComponent();
	}

	protected virtual void OnSetVisible(bool active)
	{
	}

	protected virtual void OnApplyModified()
	{
	}

	[AsyncStateMachine(typeof(MarkItemComponentHandle<>._003CPreloadComponentAsync_003Ed__32))]
	protected virtual UniTask PreloadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadComponentAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadComponentAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(MarkItemComponentHandle<>._003CLoadComponentAsync_003Ed__33))]
	protected virtual UniTask<T> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual T GetOrCreateComponent()
	{
		return ComponentInternal;
	}

	protected virtual void DestroyComponent()
	{
		if (ComponentInternal != null)
		{
			ComponentInternal.RecycleToPool();
			ComponentInternal = null;
		}
	}

	protected virtual bool IsComponentValid(T? component)
	{
		if (component != null)
		{
			if (!component.IsStart && !component.IsShowOrShowing)
			{
				return component.IsHideOrHiding;
			}
			return true;
		}
		return false;
	}

	protected static void SetComponentActive(MarkPanelBase component, bool active)
	{
		if (!(active ? component.IsShow : component.IsHide))
		{
			component.SetActive(active);
		}
	}
}

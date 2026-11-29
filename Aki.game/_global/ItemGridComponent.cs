using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ItemGridComponent : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ItemGridComponent> _003C_003Et__builder;

		public ItemGridComponent _003C_003E4__this;

		private Awaiter<ItemGridComponent> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemGridComponent itemGridComponent = _003C_003E4__this;
			ItemGridComponent result;
			try
			{
				Awaiter<ItemGridComponent> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0073;
				}
				if (itemGridComponent.IsCreating)
				{
					val = itemGridComponent.WaitLoadPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ItemGridComponent>, _003CGetAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0073;
				}
				result = itemGridComponent;
				goto end_IL_000e;
				IL_0073:
				result = val.GetResult();
				end_IL_000e:;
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
	private struct _003CLoad_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ItemGridComponent> _003C_003Et__builder;

		public ItemGridComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemGridComponent itemGridComponent = _003C_003E4__this;
			ItemGridComponent result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						itemGridComponent.WaitLoadPromise = new CustomPromise<ItemGridComponent>();
						UniTask val;
						if (itemGridComponent.UseFixedAsync)
						{
							val = itemGridComponent.CreateByResourceIdAsync(itemGridComponent.ResourceId, itemGridComponent.ParentItem);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoad_003Ed__9>(ref val2, ref this);
								return;
							}
							goto IL_0090;
						}
						val = itemGridComponent.CreateThenShowByResourceIdAsync(itemGridComponent.ResourceId, itemGridComponent.ParentItem);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoad_003Ed__9>(ref val2, ref this);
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
					goto IL_0102;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0090;
				IL_0090:
				val2.GetResult();
				goto IL_0102;
				IL_0102:
				itemGridComponent.WaitLoadPromise.SetResult(itemGridComponent);
				result = itemGridComponent;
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

	private UUIItem? ParentItem;

	private string? ResourceId;

	private object? Params;

	private bool IsInitialized;

	private bool IsBegin;

	private CustomPromise<ItemGridComponent>? WaitLoadPromise;

	public Action<ItemGridComponent, bool>? OnComponentVisibleChanged;

	private bool UseFixedAsync;

	public void Initialize(UUIItem parentItem, bool useFixedAsync)
	{
		if (!IsInitialized)
		{
			ParentItem = parentItem;
			ResourceId = GetResourceId();
			UseFixedAsync = useFixedAsync;
			OnInitialize();
			IsInitialized = true;
		}
	}

	[AsyncStateMachine(typeof(_003CLoad_003Ed__9))]
	public UniTask<ItemGridComponent?> Load()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoad_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ItemGridComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoad_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetAsync_003Ed__10))]
	public UniTask<ItemGridComponent> GetAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ItemGridComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStartImplement()
	{
		IsBegin = true;
		OnActivate();
		if (Params != null)
		{
			OnRefresh(Params);
		}
	}

	public void Refresh(object? @params = null)
	{
		Params = @params;
		if (IsCreateOrCreating)
		{
			return;
		}
		if (UseFixedAsync)
		{
			if (Params != null)
			{
				OnRefresh(Params);
			}
		}
		else
		{
			OnRefresh(@params);
		}
	}

	protected override void OnBeforeDestroyImplement()
	{
		if (IsBegin)
		{
			OnDeactivate();
		}
		IsBegin = false;
		IsInitialized = false;
		Params = null;
	}

	protected virtual void OnInitialize()
	{
	}

	protected virtual void OnActivate()
	{
	}

	protected virtual void OnDeactivate()
	{
	}

	protected virtual void OnRefresh(object? @params = null)
	{
		Log.Instance.Error((ELogModule)53, (ELogAuthor)38, "没有实现 OnRefresh", new ReadOnlySpan<(string, object)>(("ComponentName", (object)GetType().Name)));
	}

	protected virtual string? GetResourceId()
	{
		Log.Instance.Error((ELogModule)53, (ELogAuthor)38, "没有实现 GetResourceId", new ReadOnlySpan<(string, object)>(("ComponentName", (object)GetType().Name)));
		return null;
	}

	public virtual EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Top;
	}

	public override void SetActive(bool visibility)
	{
		if (UseFixedAsync)
		{
			base.SetActive(visibility);
			OnComponentVisibleChanged?.Invoke(this, visibility);
		}
		else if (!visibility || !IsShowOrShowing)
		{
			base.SetActive(visibility);
		}
	}

	public void SetHierarchyIndex(int hierarchyIndex)
	{
		if (RootItem.GetHierarchyIndex() != hierarchyIndex)
		{
			RootItem.SetHierarchyIndex(hierarchyIndex);
		}
	}
}

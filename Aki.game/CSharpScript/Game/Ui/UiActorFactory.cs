using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

internal class UiActorFactory
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UiPoolActor> _003C_003Et__builder;

		public UiActorFactory _003C_003E4__this;

		public string path;

		public UUIItem parent;

		private UiPoolActor _003CuiPoolActor_003E5__2;

		private UiPoolActor _003C_003E7__wrap2;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiActorFactory uiActorFactory = _003C_003E4__this;
			UiPoolActor result2;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					_003CuiPoolActor_003E5__2 = (uiActorFactory.Queue.Empty ? uiActorFactory.Creator() : uiActorFactory.Queue.Pop());
					if (_003CuiPoolActor_003E5__2.IsValid)
					{
						goto IL_00ce;
					}
					_003C_003E7__wrap2 = _003CuiPoolActor_003E5__2;
					val = uiActorFactory.LoadActorAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CGetAsync_003Ed__17>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				_003C_003E7__wrap2.Actor = result;
				_003C_003E7__wrap2 = null;
				goto IL_00ce;
				IL_00ce:
				UUIItem uiItem = _003CuiPoolActor_003E5__2.UiItem;
				if (uiItem == null)
				{
					Log.Instance.Error((ELogModule)15, (ELogAuthor)16, "获取UiPoolActor对象失败, 未成功加载Actor", new ReadOnlySpan<(string, object)>(("资源路径", (object)path)));
					result2 = null;
				}
				else
				{
					if (parent != null && uiItem != null)
					{
						uiItem.SetUIParent(parent, false);
					}
					if (uiItem != null)
					{
						uiItem.SetUIActive(true);
					}
					result2 = _003CuiPoolActor_003E5__2;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CuiPoolActor_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CuiPoolActor_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CLoadActorAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public UiActorFactory _003C_003E4__this;

		private Awaiter<AActor> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiActorFactory uiActorFactory = _003C_003E4__this;
			AActor result;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ea;
				}
				UiActorFactory uiActorFactory2 = _003C_003E4__this;
				if (uiActorFactory.PoolRootInternal != null)
				{
					CustomPromise<AActor> customPromise = new CustomPromise<AActor>();
					uiActorFactory.AsyncHandleId = LguiPrefabManager.Instance.LoadPrefabAsync(uiActorFactory.PathInternal, uiActorFactory.PoolRootInternal, (AActor? actor, string Path, ELguiLoadResultType resultType) =>
					{
						uiActorFactory2.AsyncHandleId = -1;
						customPromise.SetResult(actor);
					}, "js_undefined", (EResourceLoadPriority)100);
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadActorAsync_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00ea;
				}
				Log.Instance.Error((ELogModule)15, (ELogAuthor)10, "[UiActorFactory:TemplateActor]初始化缓存池有问题,缓存池挂载根节点为空", default(ReadOnlySpan<(string, object)>));
				result = null;
				goto end_IL_000e;
				IL_00ea:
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
	private struct _003CPreloadActor_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiActorFactory _003C_003E4__this;

		public Func<int> cacheCount;

		private Awaiter<UiPoolActor[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiActorFactory uiActorFactory = _003C_003E4__this;
			try
			{
				Awaiter<UiPoolActor[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				uiActorFactory.PoolCacheCount = cacheCount();
				int num2 = cacheCount() - uiActorFactory.Queue.Size;
				if (num2 > 0)
				{
					if (uiActorFactory.PoolRootInternal != null)
					{
						List<UniTask<UiPoolActor>> list = new List<UniTask<UiPoolActor>>();
						for (int i = 0; i < num2; i++)
						{
							list.Add(uiActorFactory.GetAsync(uiActorFactory.PathInternal, uiActorFactory.PoolRootInternal));
						}
						val = UniTask.WhenAll<UiPoolActor>((IEnumerable<UniTask<UiPoolActor>>)list).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor[]>, _003CPreloadActor_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_00f6;
					}
					Log.Instance.Error((ELogModule)15, (ELogAuthor)10, "[UiActorFactory:PreloadActor]初始化缓存池有问题,缓存池挂载根节点为空", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_00f6:
				UiPoolActor[] result = val.GetResult();
				foreach (UiPoolActor uiPoolActor in result)
				{
					if (uiPoolActor != null)
					{
						uiActorFactory.Queue.Push(uiPoolActor);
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

	private readonly string PathInternal = "";

	private readonly UUIItem? PoolRootInternal;

	private int PoolCacheCount;

	public bool IsKeepWhileCleaning;

	private readonly Queue<UiPoolActor> Queue = new Queue<UiPoolActor>(15);

	private int AsyncHandleId = -1;

	public bool HasPreloadCache => PoolCacheCount > 0;

	private UiPoolActor Creator()
	{
		return new UiPoolActor(PathInternal)
		{
			EndTime = Time.Instance.Now + 30000.0
		};
	}

	private void Clearer(UiPoolActor uiPoolActor)
	{
		uiPoolActor.Clear();
	}

	public UiActorFactory(string path, UUIItem? poolRoot)
	{
		PathInternal = path;
		PoolRootInternal = poolRoot;
		PoolCacheCount = (UiActorPool.Instance.PrepareConfigMap.TryGetValue(path, out Func<int> value) ? value() : 0);
		if (poolRoot == null)
		{
			Log.Instance.Error((ELogModule)15, (ELogAuthor)10, "[UiActorFactory:constructor]初始化缓存池有问题,缓存池挂载根节点为空", default(ReadOnlySpan<(string, object)>));
		}
	}

	[AsyncStateMachine(typeof(_003CPreloadActor_003Ed__8))]
	public UniTask PreloadActor(Func<int> cacheCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadActor_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cacheCount = cacheCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadActor_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool Release(UiPoolActor uiPoolActor)
	{
		if (uiPoolActor == null)
		{
			Log.Instance.Error((ELogModule)15, (ELogAuthor)16, "回收UiPoolActor对象不存在", default(ReadOnlySpan<(string, object)>));
			CancelGetAsync();
			return false;
		}
		if (!uiPoolActor.IsValid)
		{
			uiPoolActor.Clear();
			return false;
		}
		Queue.Push(uiPoolActor);
		UUIItem uiItem = uiPoolActor.UiItem;
		if (uiItem != null)
		{
			uiItem.SetUIParent(PoolRootInternal, false);
		}
		uiPoolActor.EndTime = Time.Instance.Now + 30000.0;
		return true;
	}

	public int GarbageCollect(int allowGarbageCount)
	{
		if (Queue.Size <= PoolCacheCount)
		{
			return allowGarbageCount;
		}
		int num = 0;
		for (int i = 0; i < allowGarbageCount; i++)
		{
			if (Queue.Empty)
			{
				break;
			}
			UiPoolActor front = Queue.Front;
			if (front.EndTime > Time.Instance.Now)
			{
				break;
			}
			Queue.Pop();
			Clearer(front);
			num++;
		}
		return allowGarbageCount - num;
	}

	public void TrimToCacheCount()
	{
		while (Queue.Size > PoolCacheCount)
		{
			UiPoolActor uiPoolActor = Queue.Pop();
			Clearer(uiPoolActor);
		}
	}

	public void Clear()
	{
		while (!Queue.Empty)
		{
			UiPoolActor uiPoolActor = Queue.Pop();
			Clearer(uiPoolActor);
		}
		Queue.Clear();
	}

	[AsyncStateMachine(typeof(_003CLoadActorAsync_003Ed__16))]
	private UniTask<AActor?> LoadActorAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadActorAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadActorAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetAsync_003Ed__17))]
	public UniTask<UiPoolActor?> GetAsync(string path, UUIItem? parent = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UiPoolActor>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CancelGetAsync()
	{
		LguiPrefabManager.Instance.CancelAsyncLoad(AsyncHandleId);
		AsyncHandleId = -1;
	}
}

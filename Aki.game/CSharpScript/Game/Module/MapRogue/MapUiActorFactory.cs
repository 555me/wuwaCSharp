using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapUiActorFactory
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UiPoolActor> _003C_003Et__builder;

		public MapUiActorFactory _003C_003E4__this;

		public string path;

		public UUIItem parent;

		private UiPoolActor _003CuiPoolActor_003E5__2;

		private UiPoolActor _003C_003E7__wrap2;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapUiActorFactory mapUiActorFactory = _003C_003E4__this;
			UiPoolActor result2;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					_003CuiPoolActor_003E5__2 = new UiPoolActor(mapUiActorFactory.PathInternal);
					if (_003CuiPoolActor_003E5__2.IsValid)
					{
						goto IL_00b6;
					}
					_003C_003E7__wrap2 = _003CuiPoolActor_003E5__2;
					val = mapUiActorFactory.LoadActorAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CGetAsync_003Ed__11>(ref val, ref this);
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
				goto IL_00b6;
				IL_00b6:
				UUIItem uiItem = _003CuiPoolActor_003E5__2.UiItem;
				if (uiItem == null)
				{
					Log.Instance.Error((ELogModule)15, (ELogAuthor)38, "[MapRogueActorPool] 获取UiPoolActor对象失败", new ReadOnlySpan<(string, object)>(("资源路径", (object)path)));
					result2 = null;
				}
				else
				{
					if (parent != null)
					{
						uiItem.SetUIParent(parent, false);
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
	private struct _003CLoadActorAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public MapUiActorFactory _003C_003E4__this;

		private int _003CresourceId_003E5__2;

		private Awaiter<AActor> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapUiActorFactory mapUiActorFactory = _003C_003E4__this;
			AActor result2;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					CustomPromise<AActor> customPromise = new CustomPromise<AActor>();
					_003CresourceId_003E5__2 = LguiPrefabManager.Instance.LoadPrefabAsync(mapUiActorFactory.PathInternal, mapUiActorFactory.PoolRootInternal, (AActor? actor, string _, ELguiLoadResultType _) =>
					{
						customPromise.SetResult(actor);
					}, "js_undefined", (EResourceLoadPriority)100);
					if (_003CresourceId_003E5__2 != -1)
					{
						mapUiActorFactory.ResourceIdSet.Add(_003CresourceId_003E5__2);
					}
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadActorAsync_003Ed__10>(ref val, ref this);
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
				mapUiActorFactory.ResourceIdSet.Remove(_003CresourceId_003E5__2);
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private readonly string PathInternal = "";

	private readonly UUIItem PoolRootInternal;

	private readonly List<UiPoolActor> List = new List<UiPoolActor>();

	private readonly HashSet<int> ResourceIdSet = new HashSet<int>();

	private const int ACTOR_MAX_CACHE_COUNT = 0;

	public MapUiActorFactory(string path, UUIItem poolRoot)
	{
		PathInternal = path;
		PoolRootInternal = poolRoot;
	}

	public void Clear()
	{
		CancelLoad();
		foreach (UiPoolActor item in List)
		{
			item.Clear();
		}
		List.Clear();
	}

	public void CancelLoad()
	{
		foreach (int item in ResourceIdSet)
		{
			LguiPrefabManager.Instance.CancelAsyncLoad(item);
		}
		ResourceIdSet.Clear();
	}

	public bool Release(UiPoolActor uiPoolActor)
	{
		if (uiPoolActor == null)
		{
			return false;
		}
		if (uiPoolActor.IsValid)
		{
			UUIItem uiItem = uiPoolActor.UiItem;
			if (uiItem != null)
			{
				uiItem.SetUIActive(false);
			}
			UUIItem uiItem2 = uiPoolActor.UiItem;
			if (uiItem2 != null)
			{
				uiItem2.SetUIParent(PoolRootInternal, false);
			}
			List.Add(uiPoolActor);
			return true;
		}
		return false;
	}

	public int GarbageCollect(int allowGarbageCount)
	{
		if (List.Count <= 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < allowGarbageCount; i++)
		{
			if (List.Count == 0)
			{
				break;
			}
			UiPoolActor uiPoolActor = List[List.Count - 1];
			List.RemoveAt(List.Count - 1);
			uiPoolActor.Clear();
			num++;
		}
		return num;
	}

	[AsyncStateMachine(typeof(_003CLoadActorAsync_003Ed__10))]
	private UniTask<AActor?> LoadActorAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadActorAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadActorAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetAsync_003Ed__11))]
	public UniTask<UiPoolActor?> GetAsync(string path, UUIItem? parent = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UiPoolActor>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}

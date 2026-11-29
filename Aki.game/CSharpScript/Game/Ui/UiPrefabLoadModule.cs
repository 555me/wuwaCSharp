using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiPrefabLoadModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadPrefabAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public UUIItem parent;

		public string memoryTag;

		public string path;

		public UiPrefabLoadModule _003C_003E4__this;

		private int _003CresourceId_003E5__2;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiPrefabLoadModule uiPrefabLoadModule = _003C_003E4__this;
			AActor result;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0102;
				}
				UUIItem parent = this.parent;
				if (GlobalData.World != null)
				{
					string realMemoryTag = LguiUtil.Instance.GetRootActorMemoryTag(parent, memoryTag);
					CustomPromise<AActor?> promise = new CustomPromise<AActor>();
					_003CresourceId_003E5__2 = ResourceSystem.Instance.LoadAsync<UPrefabAsset>(path, (Action<UPrefabAsset, string>)((UPrefabAsset? val3, string loadedPath) =>
					{
						AActor val2 = ULGUIBPLibrary.LoadPrefabWithAsset((UObject)(object)GlobalData.World, val3, (USceneComponent)(object)parent);
						LguiUtil.SetRootActorMemoryTag(val2, realMemoryTag);
						promise.SetResult(val2);
						if (parent != null && !((UnrealObject)parent).IsValid())
						{
							Log.Instance.Error((ELogModule)210, (ELogAuthor)10, "资源加载完成，父节点之前存在但现在已无效", new ReadOnlySpan<(string, object)>(("路径", (object)loadedPath)));
						}
					}), 102, realMemoryTag);
					if (_003CresourceId_003E5__2 != -1)
					{
						uiPrefabLoadModule.PrefabIdSet[_003CresourceId_003E5__2] = path;
					}
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadPrefabAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_0102;
				}
				result = null;
				goto end_IL_000e;
				IL_0102:
				AActor result2 = val.GetResult();
				uiPrefabLoadModule.PrefabIdSet.Remove(_003CresourceId_003E5__2);
				result = result2;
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

	private readonly Dictionary<int, string> PrefabIdSet = new Dictionary<int, string>();

	[AsyncStateMachine(typeof(_003CLoadPrefabAsync_003Ed__1))]
	public UniTask<AActor?> LoadPrefabAsync(string path, UUIItem? parent, string memoryTag = "js_undefined")
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPrefabAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parent = parent;
		obj.memoryTag = memoryTag;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPrefabAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, string> item in PrefabIdSet)
		{
			int key = item.Key;
			_ = item.Value;
			ResourceSystem.Instance.CancelAsyncLoad(key);
		}
		PrefabIdSet.Clear();
	}
}

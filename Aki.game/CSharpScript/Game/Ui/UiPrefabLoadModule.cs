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

		public string path;

		public UUIItem parent;

		public string memoryTag;

		public UiPrefabLoadModule _003C_003E4__this;

		private int _003ChandleId_003E5__2;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00f0;
				}
				if (GlobalData.World != null)
				{
					CustomPromise<AActor?> promise = new CustomPromise<AActor>();
					bool isCompleted = false;
					_003ChandleId_003E5__2 = LguiPrefabManager.Instance.LoadPrefabAsync(path, parent, (AActor? actor, string loadedPath, ELguiLoadResultType _) =>
					{
						isCompleted = true;
						promise.SetResult(actor);
					}, memoryTag, (EResourceLoadPriority)102);
					if (!isCompleted && _003ChandleId_003E5__2 != -1)
					{
						uiPrefabLoadModule.PrefabIdSet[_003ChandleId_003E5__2] = path;
					}
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadPrefabAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_00f0;
				}
				result = null;
				goto end_IL_000e;
				IL_00f0:
				AActor result2 = val.GetResult();
				uiPrefabLoadModule.PrefabIdSet.Remove(_003ChandleId_003E5__2);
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
			LguiPrefabManager.Instance.CancelAsyncLoad(key);
		}
		PrefabIdSet.Clear();
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui;

public static class LaunchUtil
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadResourceAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public UObject worldContextObject;

		public USceneComponent parent;

		public Action<AActor> callback;

		public string path;

		public string memoryTag;

		private Awaiter<AActor> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AActor result;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					UObject worldContextObject = this.worldContextObject;
					USceneComponent parent = this.parent;
					Action<AActor> callback = this.callback;
					UniTaskCompletionSource<AActor> tcs = new UniTaskCompletionSource<AActor>();
					LauncherResourceLib.Instance.LoadAsync<UPrefabAsset>(path, (Action<UPrefabAsset?, string>)((UPrefabAsset? prefabAsset, string p) =>
					{
						AActor val2 = ULGUIBPLibrary.LoadPrefabWithAsset(worldContextObject, prefabAsset, parent);
						callback?.Invoke(val2);
						tcs.TrySetResult(val2);
					}), 0, memoryTag);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadResourceAsync_003Ed__2>(ref val, ref this);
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

	public const string UiRootPath = "/Game/Aki/UI/Module/HotFix/Prefab/ScreenSpaceUIRoot.ScreenSpaceUIRoot";

	public static Dictionary<string, string> GetDataTableMap(UDataTable? table, string propertyValue)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (table == null)
		{
			return dictionary;
		}
		TArray<FName> val = new TArray<FName>();
		UDataTableFunctionLibrary.GetDataTableRowNames(table, ref val);
		TArray<string> dataTableColumnAsString = UDataTableFunctionLibrary.GetDataTableColumnAsString(table, new FName(propertyValue));
		for (int i = 0; i < val.Num(); i++)
		{
			string key = ((object)val.Get(i)/*cast due to constrained. prefix*/).ToString();
			string value = dataTableColumnAsString.Get(i);
			dictionary[key] = value;
		}
		return dictionary;
	}

	[AsyncStateMachine(typeof(_003CLoadResourceAsync_003Ed__2))]
	public static UniTask<AActor> LoadResourceAsync(string path, UObject? worldContextObject, USceneComponent? parent, Action<AActor> callback, string memoryTag = "js_call_launch")
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadResourceAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj.path = path;
		obj.worldContextObject = worldContextObject;
		obj.parent = parent;
		obj.callback = callback;
		obj.memoryTag = memoryTag;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadResourceAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static Dictionary<int, double> ObjToMap<TKey, TValue>(Dictionary<TKey, TValue> obj) where TKey : IConvertible where TValue : IConvertible
	{
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		foreach (KeyValuePair<TKey, TValue> item in obj)
		{
			int key = Convert.ToInt32(item.Key);
			if (!dictionary.ContainsKey(key))
			{
				dictionary[key] = Convert.ToDouble(item.Value);
			}
		}
		return dictionary;
	}
}

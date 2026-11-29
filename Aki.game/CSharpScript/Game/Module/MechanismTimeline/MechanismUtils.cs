using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MechanismTimeline;

public class MechanismUtils
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSequenceAsset_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ULevelSequence> _003C_003Et__builder;

		public string sequencePath;

		private Awaiter<ULevelSequence?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ULevelSequence result2;
			try
			{
				Awaiter<ULevelSequence> val;
				if (num != 0)
				{
					CustomPromise<ULevelSequence?> loadAssetPromise = new CustomPromise<ULevelSequence>();
					ResourceSystem.Instance.LoadAsync<ULevelSequence>(sequencePath, (Action<ULevelSequence, string>)((ULevelSequence? asset, string _) =>
					{
						loadAssetPromise.SetResult(asset);
					}), 100, "js_undefined");
					val = loadAssetPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelSequence>, _003CLoadSequenceAsset_003Ed__4>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ULevelSequence result = val.GetResult();
				result2 = ((result == null || !((UnrealObject)result).IsValid()) ? null : result);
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

	public static List<IEventData>? GetAllAnimNotifyEvents(ULevelSequence sequence)
	{
		return GetAllEvents(sequence, bAns: false);
	}

	public static List<IEventData>? GetAllAnimNotifyStateEvents(ULevelSequence sequence)
	{
		return GetAllEvents(sequence, bAns: true);
	}

	public static void GetAllAnimNotifyEventsByPath(string sequencePath, Action<List<IEventData>?> callback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<ULevelSequence>(LoadSequenceAsset(sequencePath), (Action<ULevelSequence>)((ULevelSequence sequence) =>
		{
			if (sequence != null)
			{
				List<IEventData> allAnimNotifyEvents = GetAllAnimNotifyEvents(sequence);
				callback(allAnimNotifyEvents);
			}
		}));
	}

	public static void GetAllAnimNotifyStateEventsByPath(string sequencePath, Action<List<IEventData>?> callback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<ULevelSequence>(LoadSequenceAsset(sequencePath), (Action<ULevelSequence>)((ULevelSequence sequence) =>
		{
			if (sequence != null)
			{
				List<IEventData> allAnimNotifyStateEvents = GetAllAnimNotifyStateEvents(sequence);
				callback(allAnimNotifyStateEvents);
			}
		}));
	}

	[AsyncStateMachine(typeof(_003CLoadSequenceAsset_003Ed__4))]
	private static UniTask<ULevelSequence?> LoadSequenceAsset(string sequencePath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSequenceAsset_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ULevelSequence>.Create();
		obj.sequencePath = sequencePath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSequenceAsset_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static List<IEventData>? GetAllEvents(ULevelSequence sequence, bool bAns)
	{
		return null;
	}
}

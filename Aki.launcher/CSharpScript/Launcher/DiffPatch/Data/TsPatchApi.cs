using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class TsPatchApi
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPatch_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<(int, HashSet<string>)> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass2_0 _003C_003E4__this;

			private Awaiter<(int, HashSet<string>)> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00de: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass2_0 obj = _003C_003E4__this;
				(int, HashSet<string>) result;
				try
				{
					Awaiter<(int, HashSet<string>)> val;
					if (num != 0)
					{
						_003C_003Ec__DisplayClass2_0 obj2 = obj;
						UniTaskCompletionSource<(int, HashSet<string>)> tcs = new UniTaskCompletionSource<(int, HashSet<string>)>();
						Action<int, TArray<string>> comCb = null;
						comCb = (int ret, TArray<string>? sucFiles) =>
						{
							obj2._003C_003E4__this.Patcher.ProgressDelegate.Remove(obj2.progress);
							obj2._003C_003E4__this.Patcher.CompleteDelegate.Remove(comCb);
							HashSet<string> hashSet = new HashSet<string>();
							int num2 = sucFiles?.Num() ?? 0;
							for (int i = 0; i < num2; i++)
							{
								string item = sucFiles.Get(i);
								hashSet.Add(item);
							}
							if (ret == 0)
							{
								LauncherLog instance = LauncherLog.Instance;
								_003C_003Ey__InlineArray3<(string, object)> buffer = default;
								buffer[0] = ("old", obj2.oldDir);
								buffer[1] = ("new", obj2.newDir);
								buffer[2] = ("diff", obj2.diffFile);
								instance.Info("patch success.", buffer);
							}
							else
							{
								LauncherLog instance2 = LauncherLog.Instance;
								_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
								buffer2[0] = ("old", obj2.oldDir);
								buffer2[1] = ("new", obj2.newDir);
								buffer2[2] = ("diff", obj2.diffFile);
								buffer2[3] = ("code", ret);
								buffer2[4] = ("successFiles", LauncherJson.Stringify(hashSet));
								instance2.Error("patch failed.", buffer2);
							}
							tcs.TrySetResult((ret, hashSet));
						};
						obj._003C_003E4__this.Patcher.ProgressDelegate.Add(obj.progress);
						obj._003C_003E4__this.Patcher.CompleteDelegate.Add(comCb);
						obj._003C_003E4__this.Patcher.BeginPatch(obj.diffFile, obj.oldDir, obj.newDir);
						val = tcs.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, HashSet<string>)>, _003C_003CPatch_003Eb__0_003Ed>(ref val, ref this);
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

		public TsPatchApi _003C_003E4__this;

		public Action<long> progress;

		public string oldDir;

		public string newDir;

		public string diffFile;

		[AsyncStateMachine(typeof(_003C_003CPatch_003Eb__0_003Ed))]
		internal UniTask<(int, HashSet<string>)> _003CPatch_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPatch_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(int, HashSet<string>)>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPatch_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPatch_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(int, HashSet<string>)> _003C_003Et__builder;

		public TsPatchApi _003C_003E4__this;

		public Action<long> progress;

		public string oldDir;

		public string newDir;

		public string diffFile;

		private Awaiter<(int, HashSet<string>)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			(int, HashSet<string>) result;
			try
			{
				Awaiter<(int, HashSet<string>)> val;
				if (num != 0)
				{
					_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass2_0();
					CS_0024_003C_003E8__locals11._003C_003E4__this = _003C_003E4__this;
					CS_0024_003C_003E8__locals11.progress = progress;
					CS_0024_003C_003E8__locals11.oldDir = oldDir;
					CS_0024_003C_003E8__locals11.newDir = newDir;
					CS_0024_003C_003E8__locals11.diffFile = diffFile;
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("old", CS_0024_003C_003E8__locals11.oldDir);
					buffer[1] = ("new", CS_0024_003C_003E8__locals11.newDir);
					buffer[2] = ("diff", CS_0024_003C_003E8__locals11.diffFile);
					instance.Info("will execute patch.", buffer);
					if (!UBlueprintPathsLibrary.DirectoryExists(CS_0024_003C_003E8__locals11.newDir))
					{
						UKuroLauncherLibrary.MakeDirectory(CS_0024_003C_003E8__locals11.newDir);
					}
					val = UniTask.Create<(int, HashSet<string>)>((Func<UniTask<(int, HashSet<string>)>>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass2_0._003C_003CPatch_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass2_0._003C_003CPatch_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(int, HashSet<string>)>.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals11;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass2_0._003C_003CPatch_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					})).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, HashSet<string>)>, _003CPatch_003Ed__2>(ref val, ref this);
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

	private readonly UKuroBinPatch Patcher;

	public TsPatchApi()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		Patcher = new UKuroBinPatch();
	}

	[AsyncStateMachine(typeof(_003CPatch_003Ed__2))]
	public UniTask<(int, HashSet<string>)> Patch(string diffFile, string oldDir, string newDir, Action<long> progress)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPatch_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(int, HashSet<string>)>.Create();
		obj._003C_003E4__this = this;
		obj.diffFile = diffFile;
		obj.oldDir = oldDir;
		obj.newDir = newDir;
		obj.progress = progress;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPatch_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}

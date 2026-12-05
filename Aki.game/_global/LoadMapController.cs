using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using CSharpScript.Launcher.DiffPatch.Update;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

public class LoadMapController : ControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public LoadMapController _003C_003E4__this;

		public SceneInformation sceneInformation;

		internal UniTask _003CLoad_003Eb__0()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return _003C_003E4__this.ApplyMaterialParameterCollectionAsync(sceneInformation);
		}

		internal UniTask _003CLoad_003Eb__1()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return _003C_003E4__this.LoadSubLevelsAsync(sceneInformation);
		}

		internal UniTask _003CLoad_003Eb__2()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return _003C_003E4__this.WorldDoneAsync(isSeamlessTravel: false);
		}

		internal UniTask _003CLoad_003Eb__3()
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return _003C_003E4__this.LoadEndAsync(sceneInformation.SceneId);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CLoadLevelInstanceAsync_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ULevelStreamingDynamic> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass9_0 _003C_003E4__this;

			private Awaiter<ULevelStreamingDynamic> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0074: Unknown result type (might be due to invalid IL or missing references)
				//IL_0182: Unknown result type (might be due to invalid IL or missing references)
				//IL_0187: Unknown result type (might be due to invalid IL or missing references)
				//IL_018b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0190: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass9_0 obj = _003C_003E4__this;
				ULevelStreamingDynamic result;
				try
				{
					Awaiter<ULevelStreamingDynamic> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d9;
					}
					bool flag = false;
					MathUtils.Instance.CommonTempVector.Reset();
					MathUtils.Instance.CommonTempRotator.Reset();
					ULevelStreamingDynamic levelStreamingDynamic = ULevelStreamingDynamic.LoadLevelInstance((UObject)(object)GlobalData.World, obj.mapPath, MathUtils.Instance.CommonTempVector.ToUeVectorOld(), MathUtils.Instance.CommonTempRotator.ToUeRotator(), ref flag, "", default(TSubclassOf<ULevelStreamingDynamic>));
					levelStreamingDynamic.bInitiallyLoaded = true;
					levelStreamingDynamic.bInitiallyVisible = obj.shouldBeVisible;
					((ULevelStreaming)levelStreamingDynamic).SetShouldBeLoaded(true);
					((ULevelStreaming)levelStreamingDynamic).SetShouldBeVisible(obj.shouldBeVisible);
					if (!flag)
					{
						Log.Instance.Error((ELogModule)82, (ELogAuthor)73, "LoadMapController加载场景:加载失败", default(ReadOnlySpan<(string, object)>));
						throw new Exception("LoadMapController加载场景");
					}
					if (!GameModeModel.Instance.LoadMapControllerDynamicStreamingLevels.ContainsKey(GameModeModel.Instance.LastMapPath))
					{
						GameModeModel.Instance.LoadMapControllerDynamicStreamingLevels[GameModeModel.Instance.LastMapPath] = new HashSet<ULevelStreamingDynamic>();
					}
					GameModeModel.Instance.LoadMapControllerDynamicStreamingLevels[GameModeModel.Instance.LastMapPath]?.Add(levelStreamingDynamic);
					if (obj.shouldBeVisible)
					{
						UniTaskCompletionSource<ULevelStreamingDynamic> tcs = new UniTaskCompletionSource<ULevelStreamingDynamic>();
						((ULevelStreaming)levelStreamingDynamic).OnLevelShown.Add((Action)(() =>
						{
							tcs.TrySetResult(levelStreamingDynamic);
							((FMulticastScriptDelegate)((ULevelStreaming)levelStreamingDynamic).OnLevelShown).Clear();
						}));
						val = tcs.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelStreamingDynamic>, _003C_003CLoadLevelInstanceAsync_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_01d9;
					}
					result = levelStreamingDynamic;
					goto end_IL_000e;
					IL_01d9:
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

		public string mapPath;

		public bool shouldBeVisible;

		[AsyncStateMachine(typeof(_003C_003CLoadLevelInstanceAsync_003Eb__0_003Ed))]
		internal UniTask<ULevelStreamingDynamic> _003CLoadLevelInstanceAsync_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoadLevelInstanceAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ULevelStreamingDynamic>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoadLevelInstanceAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAfterJoinSceneAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = GameModeModel.Instance.AfterJoinSceneNotifyPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAfterJoinSceneAsync_003Ed__15>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApplyMaterialParameterCollectionAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SceneInformation sceneInformation;

		private int _003CrelativeProgress_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003CrelativeProgress_003E5__2 = 5;
					GameModeController.Instance.ApplyMaterialParameterCollection((IDictionary<int, int>)sceneInformation.AreaMpc);
					val = GameModeModel.Instance.ApplyMaterialParameterCollectionPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CApplyMaterialParameterCollectionAsync_003Ed__11>(ref val, ref this);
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
				LoadingController.Instance.AddProgress((float)_003CrelativeProgress_003E5__2 * 0.2f, 35);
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
	private struct _003CCheckQuestResource_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				if (VideoResUpdate.Instance.GetIsSeparateVideo())
				{
					Log.Instance.Info((ELogModule)105, (ELogAuthor)71, "加载场景:开始检查视频资源", default(ReadOnlySpan<(string, object)>));
					if (QuestResourceModel.Instance.NeedCheckQuestResource())
					{
						UniTask val2 = QuestResourceModel.Instance.CheckQuestResource();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckQuestResource_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_0099;
					}
					goto IL_00a0;
				}
				goto end_IL_0007;
				IL_00a0:
				Log.Instance.Info((ELogModule)105, (ELogAuthor)71, "加载场景:完成检查视频资源", default(ReadOnlySpan<(string, object)>));
				goto end_IL_0007;
				IL_0099:
				val.GetResult();
				goto IL_00a0;
				end_IL_0007:;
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
	private struct _003CCommonAndEntityPreloadAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private int _003CrelativeProgress_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003CrelativeProgress_003E5__2 = 5;
					Action<bool> commonCallback = (bool _) =>
					{
						GameModeModel.Instance.RemoveLoadMapHandle("LoadMapController.WorldPartitionLoadLevelInstance");
						EventSystem.Instance.Emit(EEventName.AfterLoadMap);
					};
					GameModeController.Instance.CheckPreload(commonCallback);
					val = GameModeModel.Instance.PreloadPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommonAndEntityPreloadAsync_003Ed__12>(ref val, ref this);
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
				LoadingController.Instance.AddProgress((float)_003CrelativeProgress_003E5__2 * 0.6f, 35);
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
	private struct _003CControllerPreloadAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoadMapController _003C_003E4__this;

		private int _003CrelativeProgress_003E5__2;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoadMapController loadMapController = _003C_003E4__this;
			try
			{
				Awaiter<bool[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0107;
				}
				_003CrelativeProgress_003E5__2 = 5;
				List<(string, CustomPromise<bool>)> list = ((ControllerBase)loadMapController).Manager.Preload();
				if (list.Count != 0)
				{
					List<UniTask<bool>> list2 = new List<UniTask<bool>>();
					List<(string, CustomPromise<bool>)>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(string, CustomPromise<bool>) current = enumerator.Current;
							var (name, val2) = current;
							UniTaskExtensions.ContinueWith<bool>(val2.Promise, (Action<bool>)((bool result) =>
							{
								if (!result)
								{
									Log.Instance.Error((ELogModule)82, (ELogAuthor)73, "LoadMapController加载场景:执行Controller预加载失败", new ReadOnlySpan<(string, object)>(("Name", (object)name)));
								}
							}));
							list2.Add(val2.Promise);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CControllerPreloadAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0107;
				}
				goto end_IL_000e;
				IL_0107:
				val.GetResult();
				LoadingController.Instance.AddProgress((float)_003CrelativeProgress_003E5__2 * 0.1f, 35);
				LoadingController.Instance.SetProgress(35);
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
	private struct _003CCreateEntityAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				UniTask val3;
				Nullable val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01b9;
					}
					CameraController.Instance.ReturnLockOnCameraMode(0f, (EViewTargetBlendFunction)0);
					CreatureController.Instance.CreateEntityFromPending((EAddEntityType)0);
					Log.Instance.Info((ELogModule)82, (ELogAuthor)73, "LoadMapController加载场景:加载编队(开始)", default(ReadOnlySpan<(string, object)>));
					val2 = SceneTeamModel.Instance.LoadTeamPromise?.Promise;
					val3 = (val2.HasValue ? UniTask<bool>.op_Implicit(val2.GetValueOrDefault()) : UniTask.CompletedTask);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateEntityAsync_003Ed__19>(ref val, ref this);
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
				Log.Instance.Info((ELogModule)82, (ELogAuthor)73, "LoadMapController加载场景:加载编队(完成)", default(ReadOnlySpan<(string, object)>));
				Log.Instance.Info((ELogModule)82, (ELogAuthor)73, "LoadMapController加载场景:等待场景战斗实体加载(开始)", default(ReadOnlySpan<(string, object)>));
				val2 = BulletModel.Instance.WaitSceneBulletOwnerInit()?.Promise;
				val3 = (val2.HasValue ? UniTask<bool>.op_Implicit(val2.GetValueOrDefault()) : UniTask.CompletedTask);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateEntityAsync_003Ed__19>(ref val, ref this);
					return;
				}
				goto IL_01b9;
				IL_01b9:
				val.GetResult();
				Log.Instance.Info((ELogModule)82, (ELogAuthor)73, "LoadMapController加载场景:等待场景战斗实体加载(完成)", default(ReadOnlySpan<(string, object)>));
				LoadingController.Instance.SetProgress(80);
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
	private struct _003CLoad_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoadMapController _003C_003E4__this;

		public SceneInformation sceneInformation;

		private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

		private object _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_046e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0473: Unknown result type (might be due to invalid IL or missing references)
			//IL_0477: Unknown result type (might be due to invalid IL or missing references)
			//IL_047c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0491: Unknown result type (might be due to invalid IL or missing references)
			//IL_0493: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoadMapController loadMapController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04c5;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass23_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.sceneInformation = sceneInformation;
					_003C_003E7__wrap2 = 0;
				}
				UniTask val2;
				try
				{
					if (num != 0)
					{
						Dictionary<string, IGraphNode> nodeMap = new Dictionary<string, IGraphNode>
						{
							["OpenLoadingAsync"] = new GraphNodeImpl
							{
								Run = loadMapController.OpenLoadingAsync
							},
							["CheckQuestResource"] = new GraphNodeImpl
							{
								Run = loadMapController.CheckQuestResource
							},
							["LoadLevelsAsync"] = new GraphNodeImpl
							{
								Run = loadMapController.LoadLevelsAsync
							},
							["ApplyMaterialParameterCollectionAsync"] = new GraphNodeImpl
							{
								Run = () =>
								{
									//IL_000c: Unknown result type (might be due to invalid IL or missing references)
									return _003C_003E8__1._003C_003E4__this.ApplyMaterialParameterCollectionAsync(_003C_003E8__1.sceneInformation);
								}
							},
							["CommonAndEntityPreloadAsync"] = new GraphNodeImpl
							{
								Run = loadMapController.CommonAndEntityPreloadAsync
							},
							["LoadBattleViewAsync"] = new GraphNodeImpl
							{
								Run = loadMapController.LoadBattleViewAsync
							},
							["ControllerPreloadAsync"] = new GraphNodeImpl
							{
								Run = loadMapController.ControllerPreloadAsync
							},
							["AfterJoinSceneAsync"] = new GraphNodeImpl
							{
								Run = loadMapController.AfterJoinSceneAsync
							},
							["LoadSubLevelsAsync"] = new GraphNodeImpl
							{
								Run = () =>
								{
									//IL_000c: Unknown result type (might be due to invalid IL or missing references)
									return _003C_003E8__1._003C_003E4__this.LoadSubLevelsAsync(_003C_003E8__1.sceneInformation);
								}
							},
							["VoxelStreamingAsync"] = new GraphNodeImpl
							{
								Run = loadMapController.VoxelStreamingAsync
							},
							["StreamingAsync"] = new GraphNodeImpl
							{
								Run = loadMapController.StreamingAsync
							},
							["CreateEntityAsync"] = new GraphNodeImpl
							{
								Run = loadMapController.CreateEntityAsync
							},
							["RenderAssetStreamingAsync"] = new GraphNodeImpl
							{
								Run = loadMapController.RenderAssetStreamingAsync
							},
							["WorldDoneAsync"] = new GraphNodeImpl
							{
								Run = () =>
								{
									//IL_0007: Unknown result type (might be due to invalid IL or missing references)
									return _003C_003E8__1._003C_003E4__this.WorldDoneAsync(isSeamlessTravel: false);
								}
							},
							["LoadEndAsync"] = new GraphNodeImpl
							{
								Run = () =>
								{
									//IL_0011: Unknown result type (might be due to invalid IL or missing references)
									return _003C_003E8__1._003C_003E4__this.LoadEndAsync(_003C_003E8__1.sceneInformation.SceneId);
								}
							}
						};
						List<(string, string)> dependencies = new List<(string, string)>
						{
							("OpenLoadingAsync", "LoadLevelsAsync"),
							("LoadLevelsAsync", "AfterJoinSceneAsync"),
							("LoadLevelsAsync", "LoadSubLevelsAsync"),
							("AfterJoinSceneAsync", "ApplyMaterialParameterCollectionAsync"),
							("AfterJoinSceneAsync", "CommonAndEntityPreloadAsync"),
							("AfterJoinSceneAsync", "LoadBattleViewAsync"),
							("AfterJoinSceneAsync", "ControllerPreloadAsync"),
							("LoadSubLevelsAsync", "VoxelStreamingAsync"),
							("VoxelStreamingAsync", "StreamingAsync"),
							("ControllerPreloadAsync", "CreateEntityAsync"),
							("CommonAndEntityPreloadAsync", "CreateEntityAsync"),
							("CreateEntityAsync", "RenderAssetStreamingAsync"),
							("RenderAssetStreamingAsync", "WorldDoneAsync"),
							("WorldDoneAsync", "LoadEndAsync")
						};
						val2 = new TaskGraph(nodeMap, dependencies).Run();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoad_003Ed__23>(ref val, ref this);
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
				catch (Exception ex)
				{
					_003C_003E7__wrap1 = ex;
					_003C_003E7__wrap2 = 1;
				}
				int num2 = _003C_003E7__wrap2;
				if (num2 == 1)
				{
					Exception ex2 = (Exception)_003C_003E7__wrap1;
					Log.Instance.ErrorWithStack((ELogModule)82, (ELogAuthor)73, "TaskGraph执行异常", ex2, new ReadOnlySpan<(string, object)>(("error", (object)ex2.Message)));
					val2 = GameModeController.Instance.Load(_003C_003E8__1.sceneInformation);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoad_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_04c5;
				}
				goto IL_04cc;
				IL_04c5:
				val.GetResult();
				goto IL_04cc;
				IL_04cc:
				_003C_003E7__wrap1 = null;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CLoadBattleViewAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private int _003CrelativeProgress_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003CrelativeProgress_003E5__2 = 5;
					val = BattleUiControl.Instance.PreloadBattleViewFromLoading(SeamlessTravelModel.Instance.IsSeamlessTravel).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadBattleViewAsync_003Ed__13>(ref val, ref this);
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
				LoadingController.Instance.AddProgress((float)_003CrelativeProgress_003E5__2 * 0.1f, 35);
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
	private struct _003CLoadEndAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string sceneId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013f;
					}
					LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)10);
					WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
					Log.Instance.Info((ELogModule)82, (ELogAuthor)73, "LoadMapController加载场景:关闭Loading界面(开始)", default(ReadOnlySpan<(string, object)>));
					val2 = LoadingController.Instance.GameModeCloseLoading();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadEndAsync_003Ed__22>(ref val, ref this);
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
				Log.Instance.Info((ELogModule)82, (ELogAuthor)73, "LoadMapController加载场景:关闭Loading界面(完成)", default(ReadOnlySpan<(string, object)>));
				Log.Instance.Info((ELogModule)82, (ELogAuthor)73, "LoadMapController加载场景:通知服务端加载完成（开始）", default(ReadOnlySpan<(string, object)>));
				val2 = CreatureController.Instance.SceneLoadingFinishRequest(sceneId);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadEndAsync_003Ed__22>(ref val, ref this);
					return;
				}
				goto IL_013f;
				IL_013f:
				val.GetResult();
				Log.Instance.Info((ELogModule)82, (ELogAuthor)73, "LoadMapController加载场景:通知服务端加载完成（完成）", default(ReadOnlySpan<(string, object)>));
				BlackScreenFadeController.Instance.NeedGuarantee = true;
				GameModeModel.Instance.WorldDoneAndLoadingClosed = true;
				EventSystem.Instance.Emit(EEventName.WorldDoneAndCloseLoading);
				GameModeModel.Instance.ResetPromise();
				GameModeModel.Instance.LoadingPhase = ELoadingPhase.Finished;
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
	private struct _003CLoadLevelInstanceAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ULevelStreamingDynamic> _003C_003Et__builder;

		public string mapPath;

		public bool shouldBeVisible;

		private Awaiter<ULevelStreamingDynamic> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ULevelStreamingDynamic result;
			try
			{
				Awaiter<ULevelStreamingDynamic> val;
				if (num != 0)
				{
					_003C_003Ec__DisplayClass9_0 obj = new _003C_003Ec__DisplayClass9_0();
					obj.mapPath = mapPath;
					obj.shouldBeVisible = shouldBeVisible;
					val = UniTask.Create<ULevelStreamingDynamic>((Func<UniTask<ULevelStreamingDynamic>>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass9_0._003C_003CLoadLevelInstanceAsync_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass9_0._003C_003CLoadLevelInstanceAsync_003Eb__0_003Ed obj2 = default;
						obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<ULevelStreamingDynamic>.Create();
						obj2._003C_003E4__this = obj;
						obj2._003C_003E1__state = -1;
						obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass9_0._003C_003CLoadLevelInstanceAsync_003Eb__0_003Ed>(ref obj2);
						return obj2._003C_003Et__builder.Task;
					})).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelStreamingDynamic>, _003CLoadLevelInstanceAsync_003Ed__9>(ref val, ref this);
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
	private struct _003CLoadLevelsAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoadMapController _003C_003E4__this;

		private Awaiter<ULevelStreamingDynamic[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoadMapController loadMapController = _003C_003E4__this;
			try
			{
				Awaiter<ULevelStreamingDynamic[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0200;
				}
				UWorld worldInPackage = UKuroLevelPlayLibrary.GetWorldInPackage(GameModeModel.Instance.MapPath);
				if (worldInPackage != null && ((UnrealObject)worldInPackage).IsValid())
				{
					AWorldSettings val2 = worldInPackage.K2_GetWorldSettings();
					if (val2 != null && ((UnrealObject)val2).IsValid())
					{
						loadMapController.PreLoadLevels();
						GameModeModel.Instance.LoadMapControllerEnableWorldPartition = val2.bEnableWorldPartition;
						if (!val2.bEnableWorldPartition)
						{
							loadMapController.DisableWorldPartition();
							loadMapController.SetAlwaysLoadActorsEnable(enableActor: false);
							TArray<ULevelStreaming> streamingLevels = worldInPackage.StreamingLevels;
							List<UniTask<ULevelStreamingDynamic>> list = new List<UniTask<ULevelStreamingDynamic>> { loadMapController.LoadLevelInstanceAsync(GameModeModel.Instance.MapPath, shouldBeLoaded: true, shouldBeVisible: true) };
							int i = 0;
							for (int num2 = streamingLevels.Num(); i < num2; i++)
							{
								ULevelStreaming val3 = streamingLevels.Get(i);
								FName worldAssetPackageFName = val3.GetWorldAssetPackageFName();
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray3<(string, object)> buffer = default;
								buffer[0] = ("levelName ", worldAssetPackageFName);
								buffer[1] = ("bShouldBeLoaded ", val3.bShouldBeLoaded);
								buffer[2] = ("bShouldBeVisible ", val3.bShouldBeVisible);
								instance.Info((ELogModule)82, (ELogAuthor)73, "LoadMapController加载场景:", (ReadOnlySpan<(string, object)>)buffer);
								if (((object)worldAssetPackageFName/*cast due to constrained. prefix*/).ToString() != "")
								{
									list.Add(loadMapController.LoadLevelInstanceAsync(((object)worldAssetPackageFName/*cast due to constrained. prefix*/).ToString(), val3.bShouldBeLoaded, val3.bShouldBeVisible));
								}
							}
							val = UniTask.WhenAll<ULevelStreamingDynamic>((IEnumerable<UniTask<ULevelStreamingDynamic>>)list).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelStreamingDynamic[]>, _003CLoadLevelsAsync_003Ed__10>(ref val, ref this);
								return;
							}
							goto IL_0200;
						}
						loadMapController.SetAlwaysLoadActorsEnable(enableActor: true);
						HashSet<ULevelStreamingDynamic> hashSet = (GameModeModel.Instance.LoadMapControllerDynamicStreamingLevels.ContainsKey(GameModeModel.Instance.MapPath) ? GameModeModel.Instance.LoadMapControllerDynamicStreamingLevels[GameModeModel.Instance.MapPath] : null);
						if (hashSet != null)
						{
							List<ULevelStreamingDynamic> list2 = new List<ULevelStreamingDynamic>();
							HashSet<ULevelStreamingDynamic>.Enumerator enumerator = hashSet.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									ULevelStreamingDynamic current = enumerator.Current;
									if (((UnrealObject)current).IsValid())
									{
										((FMulticastScriptDelegate)((ULevelStreaming)current).OnLevelShown).Clear();
										((ULevelStreaming)current).SetShouldBeVisible(false);
										((ULevelStreaming)current).SetShouldBeLoaded(false);
									}
									list2.Add(current);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							List<ULevelStreamingDynamic>.Enumerator enumerator2 = list2.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									ULevelStreamingDynamic current2 = enumerator2.Current;
									hashSet.Remove(current2);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
							}
						}
						goto IL_02f5;
					}
				}
				goto end_IL_000e;
				IL_02f5:
				loadMapController.PostLoadLevels();
				goto end_IL_000e;
				IL_0200:
				val.GetResult();
				goto IL_02f5;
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
	private struct _003CLoadSubLevelsAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SceneInformation sceneInformation;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					GameModeController.Instance.LoadDataLayers(sceneInformation);
					GameModeController.Instance.UpdateStreamingQualityLevel();
					val = SubLevelController.Instance.CheckLoadSubLevels(sceneInformation).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadSubLevelsAsync_003Ed__16>(ref val, ref this);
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
				LoadingController.Instance.SetProgress(40);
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
	private struct _003COpenLoadingAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					UWorld world = UObjectExtensions.GetWorld((UObject)(object)GlobalData.World);
					UWorld worldInPackage = UKuroLevelPlayLibrary.GetWorldInPackage(GameModeModel.Instance.MapPath);
					AWorldSettings val = ((worldInPackage != null) ? worldInPackage.K2_GetWorldSettings() : null);
					if (world == null || !((UnrealObject)world).IsValid() || val == null || !((UnrealObject)val).IsValid())
					{
						throw new Exception("LoadMapController加载场景: 目标或者原世界无效");
					}
					HashSet<ULevelStreamingDynamic> hashSet = (GameModeModel.Instance.LoadMapControllerDynamicStreamingLevels.ContainsKey(GameModeModel.Instance.MapPath) ? GameModeModel.Instance.LoadMapControllerDynamicStreamingLevels[GameModeModel.Instance.MapPath] : null);
					bool flag = hashSet != null && hashSet.Count != 0;
					if (val.bEnableWorldPartition && !flag)
					{
						throw new Exception("LoadMapController加载场景: 不允许直接从非WP到WP, 只能先从WP到非WP然后回*原*WP");
					}
					if (!flag)
					{
						UNavigationSystemV1.CreateAndUseStreamingDungeonNavSystem(world, worldInPackage, val.NavigationSystemConfig);
					}
					else
					{
						UNavigationSystemV1.DestroyStreamingDungeonNavSystem(world);
					}
					GameModeModel instance = GameModeModel.Instance;
					instance.RenderAssetDone = false;
					Log.Instance.Info((ELogModule)82, (ELogAuthor)40, "LoadMapController:加载场景中止DataLayer切换", default(ReadOnlySpan<(string, object)>));
					GameModeController.Instance.InterruptDataLayerSwitch();
					if (!instance.BornLocation.HasValue || !instance.BornRotator.HasValue)
					{
						throw new Exception($"LoadMapController加载场景: 出生点坐标无效 {instance.BornLocation}, {instance.BornRotator}");
					}
					instance.CreatePromise();
					LoadingController.Instance.SetProgress(0, null, 1, reset: true);
					val2 = GameModeController.Instance.OpenLoading().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenLoadingAsync_003Ed__3>(ref val2, ref this);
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
	private struct _003CRenderAssetStreamingAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					bool flag = true;
					if (!flag)
					{
						Log.Instance.Info((ELogModule)81, (ELogAuthor)42, "LoadMapController加载场景:编辑器跳过等待Streaming阶段,加速进入场景。你可以在UGS勾选发布模式来恢复等待。", new ReadOnlySpan<(string, object)>(("bWaitStreamingCompleted", (object)flag)));
						goto IL_00b9;
					}
					val = GameModeController.Instance.CheckRenderAssetsStreamingCompleted(GameModeModel.Instance.BornLocation.Value, "LoadMapController加载场景").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRenderAssetStreamingAsync_003Ed__20>(ref val, ref this);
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
				goto IL_00b9;
				IL_00b9:
				EventSystem.Instance.Emit(EEventName.FixBornLocation);
				GameModeController.Instance.FixBornLocation();
				RoleTriggerController.Instance.UpdateTransform();
				if (GameModeModel.Instance.LoadMapControllerEnableWorldPartition)
				{
					GameModeModel.Instance.AttachStreamingSourcesToActor(RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined());
				}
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
	private struct _003CStreamingAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!GameModeModel.Instance.LoadMapControllerEnableWorldPartition)
					{
						goto IL_009f;
					}
					UniTask val = GameModeController.Instance.CheckStreamingCompleted(25f, 75);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStreamingAsync_003Ed__18>(ref val2, ref this);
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
				WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
				WorldController.Instance.ManuallyResetStreamingPool();
				GameModeModel.Instance.StopIndependentStreaming();
				goto IL_009f;
				IL_009f:
				LoadingController.Instance.SetProgress(75);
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
	private struct _003CVoxelStreamingAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!GameModeModel.Instance.LoadMapControllerEnableWorldPartition)
					{
						goto IL_00cc;
					}
					GameModeController.Instance.InitStreamingSources();
					ResourceManagerController.Instance.InitBlockDownloadState();
					WorldController.Instance.ManuallyClearStreamingPool();
					GameModeController.Instance.AddOrRemoveRenderAssetsQueryViewInfo(GameModeModel.Instance.BornLocation.Value, 42f);
					UniTask val = GameModeController.Instance.CheckVoxelStreamingCompleted(10f, 50);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CVoxelStreamingAsync_003Ed__17>(ref val2, ref this);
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
				WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
				goto IL_00cc;
				IL_00cc:
				LoadingController.Instance.SetProgress(50);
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
	private struct _003CWorldDoneAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isSeamlessTravel;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					GameModeModel.Instance.WorldDone = true;
					CreatureModel.Instance.SetIsLoadingScene(isLoading: false);
					InputController.Instance.SetMoveControlEnabled(bFront: true, bBack: true, bLeft: true, bRight: true);
					LevelEventLockInputState.Instance.Unlock();
					InputDistributeController.Instance.RefreshInputTag();
					GlobalData.BpEventManager.WorldDoneNotify.Broadcast();
					EventSystem.Instance.Emit(EEventName.WorldDone);
					RoleAudioController.Instance.SetUpdateAudioDynamicTrace(force: true);
					if (GameModeModel.Instance.PlayTravelMp4 || isSeamlessTravel)
					{
						goto IL_00e6;
					}
					val = BattleUiControl.Instance.OpenBattleViewFromLoading().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWorldDoneAsync_003Ed__21>(ref val, ref this);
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
				goto IL_00e6;
				IL_00e6:
				if (!isSeamlessTravel)
				{
					CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetArmLengthAndRotation(Rotator.ZeroRotator);
					CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetInitialCameraRotation();
				}
				LoadingController.Instance.SetProgress(90);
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

	private static LoadMapController? _Instance;

	public static LoadMapController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	protected override void OnTick(float delta)
	{
	}

	[AsyncStateMachine(typeof(_003COpenLoadingAsync_003Ed__3))]
	private UniTask OpenLoadingAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenLoadingAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenLoadingAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckQuestResource_003Ed__4))]
	private UniTask CheckQuestResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckQuestResource_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckQuestResource_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DisableWorldPartition()
	{
		GameModeController.Instance.InitStreamingSources();
		GameModeModel.Instance.DisableStreamingSources();
	}

	private void SetAlwaysLoadActorsEnable(bool enableActor)
	{
		UWorld world = UObjectExtensions.GetWorld((UObject)(object)GlobalData.World);
		if (world != null && ((UnrealObject)world).IsValid())
		{
			if (enableActor)
			{
				UKuroLevelPlayLibrary.FakeAddAlwaysLoadedActorsToWorld(world);
			}
			else
			{
				UKuroLevelPlayLibrary.FakeRemoveAlwaysLoadedActorsFromWorld(world);
			}
		}
	}

	private void PreLoadLevels()
	{
		EventSystem.Instance.Emit(EEventName.BeforeLoadMap);
		LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)3, (ELoadModeReason)10);
		AActor.SetKuroNetMode((EKuroNetMode)1);
		UiManager.Instance.LockOpen();
		Net.Instance.PauseAllNotifyCallback();
		GameModeModel.Instance.AddLoadMapHandle("LoadMapController.WorldPartitionLoadLevelInstance");
	}

	private void PostLoadLevels()
	{
		Net.Instance.ResumeAllNotifyCallback();
		UiManager.Instance.UnLockOpen();
		LevelSequencePlayer.SetBanned(value: false);
		LguiEventSystemManager.Instance.RefreshCurrentInputModule();
		LoadingController.Instance.SetProgress(30);
	}

	[AsyncStateMachine(typeof(_003CLoadLevelInstanceAsync_003Ed__9))]
	public UniTask<ULevelStreamingDynamic> LoadLevelInstanceAsync(string mapPath, bool shouldBeLoaded, bool shouldBeVisible)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLevelInstanceAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ULevelStreamingDynamic>.Create();
		obj.mapPath = mapPath;
		obj.shouldBeVisible = shouldBeVisible;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLevelInstanceAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadLevelsAsync_003Ed__10))]
	private UniTask LoadLevelsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLevelsAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLevelsAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CApplyMaterialParameterCollectionAsync_003Ed__11))]
	private UniTask ApplyMaterialParameterCollectionAsync(SceneInformation sceneInformation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyMaterialParameterCollectionAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.sceneInformation = sceneInformation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyMaterialParameterCollectionAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCommonAndEntityPreloadAsync_003Ed__12))]
	private UniTask CommonAndEntityPreloadAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCommonAndEntityPreloadAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommonAndEntityPreloadAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadBattleViewAsync_003Ed__13))]
	private UniTask LoadBattleViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBattleViewAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBattleViewAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CControllerPreloadAsync_003Ed__14))]
	private UniTask ControllerPreloadAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CControllerPreloadAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CControllerPreloadAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAfterJoinSceneAsync_003Ed__15))]
	private UniTask AfterJoinSceneAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CAfterJoinSceneAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAfterJoinSceneAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadSubLevelsAsync_003Ed__16))]
	private UniTask LoadSubLevelsAsync(SceneInformation sceneInformation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSubLevelsAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.sceneInformation = sceneInformation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSubLevelsAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CVoxelStreamingAsync_003Ed__17))]
	private UniTask VoxelStreamingAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CVoxelStreamingAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CVoxelStreamingAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStreamingAsync_003Ed__18))]
	private UniTask StreamingAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CStreamingAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStreamingAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateEntityAsync_003Ed__19))]
	private UniTask CreateEntityAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateEntityAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateEntityAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRenderAssetStreamingAsync_003Ed__20))]
	private UniTask RenderAssetStreamingAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRenderAssetStreamingAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRenderAssetStreamingAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWorldDoneAsync_003Ed__21))]
	private UniTask WorldDoneAsync(bool isSeamlessTravel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWorldDoneAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.isSeamlessTravel = isSeamlessTravel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWorldDoneAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadEndAsync_003Ed__22))]
	private UniTask LoadEndAsync(string sceneId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadEndAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.sceneId = sceneId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadEndAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoad_003Ed__23))]
	public UniTask Load(SceneInformation sceneInformation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoad_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sceneInformation = sceneInformation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoad_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static LoadMapController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new LoadMapController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LoadMapController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

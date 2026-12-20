using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Model;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.World.Controller.SubLevelAssistant;

public class SubLevelVisibleAssistant : ControllerAssistantBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public CustomPromise waitCapturePromise;

		public UKuroCaptureEventManager eventManager;

		public SubLevelVisibleAssistant _003C_003E4__this;

		internal void _003CStartSetSubLevelsVisible_003Eb__2(ELoadEffectResult result, int _)
		{
			_003C_003E4__this.WaitSceneShotLoadedPromise.SetResult(result);
		}

		internal void _003CStartSetSubLevelsVisible_003Eb__1(float _)
		{
			waitCapturePromise.SetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDisableLevel_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubLevelVisibleAssistant _003C_003E4__this;

		public string levelPath;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevelVisibleAssistant subLevelVisibleAssistant = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				}
				if (!subLevelVisibleAssistant.CheckLevelPathEmpty(levelPath, "disable"))
				{
					SubLevel preloadOrLoadedSubLevel = SubLevelModel.Instance.GetPreloadOrLoadedSubLevel(levelPath);
					if (preloadOrLoadedSubLevel != null && preloadOrLoadedSubLevel.Level != null)
					{
						UniTask val2 = preloadOrLoadedSubLevel.SetLevelVisible(bVisible: false, "LevelEventSetSubLevelsVisible.DisableLevel");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDisableLevel_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0133;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("subLevelPath", levelPath);
					buffer[1] = ("ActionId", subLevelVisibleAssistant.Id);
					buffer[2] = ("GroupId", subLevelVisibleAssistant.GroupId);
					instance.Warn((ELogModule)122, (ELogAuthor)19, "SubLevelController.SubLevelVisibleAssistant 想要Disable的子关卡没有加载", (ReadOnlySpan<(string, object)>)buffer);
				}
				goto end_IL_000e;
				IL_0133:
				val.GetResult();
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
	private struct _003CEnableLevel_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubLevelVisibleAssistant _003C_003E4__this;

		public string levelPath;

		private SubLevelModel _003CsubLevelModel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevelVisibleAssistant subLevelVisibleAssistant = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c4;
				}
				if (!subLevelVisibleAssistant.CheckLevelPathEmpty(levelPath, "enable"))
				{
					_003CsubLevelModel_003E5__2 = SubLevelModel.Instance;
					SubLevel preloadOrLoadedSubLevel = _003CsubLevelModel_003E5__2.GetPreloadOrLoadedSubLevel(levelPath);
					if (preloadOrLoadedSubLevel?.Level != null)
					{
						UniTask val3 = preloadOrLoadedSubLevel.SetLevelVisible(bVisible: true, "LevelEventSetSubLevelsVisible.EnableLevel");
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnableLevel_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00c0;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("subLevelPath", levelPath);
					buffer[1] = ("ActionId", subLevelVisibleAssistant.Id);
					buffer[2] = ("GroupId", subLevelVisibleAssistant.GroupId);
					instance.Error((ELogModule)122, (ELogAuthor)19, "SubLevelController.SubLevelVisibleAssistant 想要enable的子关卡没有预加载,强制执行加载后显示", (ReadOnlySpan<(string, object)>)buffer);
					val2 = SubLevelController.Instance.LoadSubLevel(levelPath, bVisibleAfterLoad: true).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnableLevel_003Ed__14>(ref val2, ref this);
						return;
					}
					goto IL_01c4;
				}
				goto end_IL_000e;
				IL_00c0:
				val.GetResult();
				_003CsubLevelModel_003E5__2.MovePreloadSubLevelToSubLevel(levelPath);
				goto end_IL_000e;
				IL_01c4:
				val2.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsubLevelModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsubLevelModel_003E5__2 = null;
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
	private struct _003CExecuteImp_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SubLevelVisibleAssistant _003C_003E4__this;

		public SetSubLevelVisibleParams @params;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevelVisibleAssistant subLevelVisibleAssistant = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					subLevelVisibleAssistant.Id = @params.ActionId;
					subLevelVisibleAssistant.GroupId = @params.GroupId;
					subLevelVisibleAssistant.Context = @params.Context;
					subLevelVisibleAssistant.InitPromise();
					subLevelVisibleAssistant.BeforeStartSetSubLevelsVisible(@params.ActionParams);
					UniTask val = subLevelVisibleAssistant.StartSetSubLevelsVisible(@params.ActionParams);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteImp_003Ed__7>(ref val2, ref this);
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
				subLevelVisibleAssistant.AfterStartSetSubLevelsVisible(@params.ActionParams);
				subLevelVisibleAssistant.ClearPromise();
				subLevelVisibleAssistant.Id = 0;
				subLevelVisibleAssistant.GroupId = 0;
				subLevelVisibleAssistant.Context = null;
				result = true;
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
	private struct _003CPlayScreenEffect_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EffectScreenPlayData_C> _003C_003Et__builder;

		public string screenEffectPath;

		public SubLevelVisibleAssistant _003C_003E4__this;

		private Awaiter<EffectScreenPlayData_C> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevelVisibleAssistant subLevelVisibleAssistant = _003C_003E4__this;
			EffectScreenPlayData_C result2;
			try
			{
				Awaiter<EffectScreenPlayData_C> val;
				if (num != 0)
				{
					CustomPromise<EffectScreenPlayData_C> waitResourceLoadPromise = new CustomPromise<EffectScreenPlayData_C>();
					ResourceSystem.Instance.LoadAsync<EffectScreenPlayData_C>(screenEffectPath, (Action<EffectScreenPlayData_C, string>)((EffectScreenPlayData_C? res, string _) =>
					{
						waitResourceLoadPromise.SetResult(res);
					}), 100, "js_undefined");
					val = waitResourceLoadPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EffectScreenPlayData_C>, _003CPlayScreenEffect_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				EffectScreenPlayData_C result = val.GetResult();
				if (((UnrealObject)result).IsValid())
				{
					ScreenEffectSystem.GetInstance().PlayScreenEffect(result);
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("Path", screenEffectPath);
					buffer[1] = ("ActionId", subLevelVisibleAssistant.Id);
					buffer[2] = ("GroupId", subLevelVisibleAssistant.GroupId);
					instance.Error((ELogModule)122, (ELogAuthor)19, "SubLevelController.SubLevelVisibleAssistant 屏幕特效资源无效", (ReadOnlySpan<(string, object)>)buffer);
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetSubLevelVisible_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SubLevelVisibleAssistant _003C_003E4__this;

		public SetSubLevelVisibleParams @params;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevelVisibleAssistant subLevelVisibleAssistant = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = subLevelVisibleAssistant.ExecuteImp(@params).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSetSubLevelVisible_003Ed__6>(ref val, ref this);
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
	private struct _003CSetVisibleImp_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ClientPreEnableSubLevels @params;

		public SubLevelVisibleAssistant _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevelVisibleAssistant subLevelVisibleAssistant = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowPrecomputedVisibility 0", (APlayerController)null);
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowOcclusionQueries 0", (APlayerController)null);
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowHardwareOcclusion  0", (APlayerController)null);
					List<UniTask> list = new List<UniTask>();
					if (@params.EnableLevels != null)
					{
						List<string>.Enumerator enumerator = @params.EnableLevels.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								string current = enumerator.Current;
								list.Add(subLevelVisibleAssistant.EnableLevel(current));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					if (@params.DisableLevels != null)
					{
						List<string>.Enumerator enumerator = @params.DisableLevels.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								string current2 = enumerator.Current;
								list.Add(subLevelVisibleAssistant.DisableLevel(current2));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					EventSystem.Instance.Emit<ELevelEnvChangeType, Nullable, float?>(EEventName.OnLevelEnvChange, ELevelEnvChangeType.SubLevelVisible, null, null);
					subLevelVisibleAssistant.RequestSetSubLevelVisible(@params.EnableLevels, @params.DisableLevels);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetVisibleImp_003Ed__13>(ref val2, ref this);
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
				Global.BaseCharacter?.CharacterActorComponent?.RefreshCurrentFloor();
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowPrecomputedVisibility 1", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowOcclusionQueries 1", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowHardwareOcclusion  1", (APlayerController)null);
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
	private struct _003CStartSetSubLevelsVisible_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubLevelVisibleAssistant _003C_003E4__this;

		public ClientPreEnableSubLevels @params;

		private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

		private bool _003CbIsWaitingCapture_003E5__2;

		private IEnableSubLevelTransitionWithSceneCapture _003CtransitionOptionSceneCapture_003E5__3;

		private EffectScreenPlayData_C _003CscreenEffectLoop_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<ELoadEffectResult> _003C_003Eu__2;

		private Awaiter<EffectScreenPlayData_C> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0434: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0566: Unknown result type (might be due to invalid IL or missing references)
			//IL_056b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Unknown result type (might be due to invalid IL or missing references)
			//IL_0661: Unknown result type (might be due to invalid IL or missing references)
			//IL_0666: Unknown result type (might be due to invalid IL or missing references)
			//IL_066e: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Expected Obj, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0623: Unknown result type (might be due to invalid IL or missing references)
			//IL_0628: Unknown result type (might be due to invalid IL or missing references)
			//IL_062c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0631: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0460: Unknown result type (might be due to invalid IL or missing references)
			//IL_046c: Expected Obj, but got Unknown
			//IL_0478: Unknown result type (might be due to invalid IL or missing references)
			//IL_047d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0481: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0646: Unknown result type (might be due to invalid IL or missing references)
			//IL_0648: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_049b: Unknown result type (might be due to invalid IL or missing references)
			//IL_049d: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_040e: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_0528: Unknown result type (might be due to invalid IL or missing references)
			//IL_052d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0531: Unknown result type (might be due to invalid IL or missing references)
			//IL_0536: Unknown result type (might be due to invalid IL or missing references)
			//IL_054b: Unknown result type (might be due to invalid IL or missing references)
			//IL_054d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevelVisibleAssistant subLevelVisibleAssistant = _003C_003E4__this;
			try
			{
				UniTask val4;
				Awaiter val2;
				Awaiter<ELoadEffectResult> val3;
				Awaiter<EffectScreenPlayData_C> val;
				ELoadEffectResult result;
				EffectScreenPlayData_C result2;
				switch (num)
				{
				default:
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass12_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					IEnableSubLevelTransitionWithSceneCapture transitionOption = @params.TransitionOption;
					if (transitionOption == null)
					{
						val4 = subLevelVisibleAssistant.SetVisibleImp(@params);
						val2 = val4.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartSetSubLevelsVisible_003Ed__12>(ref val2, ref this);
							return;
						}
						goto IL_00c0;
					}
					_003C_003E8__1.waitCapturePromise = new CustomPromise();
					_003C_003E8__1.eventManager = UKuroCaptureEventManager.Get();
					_003CbIsWaitingCapture_003E5__2 = false;
					_003CtransitionOptionSceneCapture_003E5__3 = transitionOption;
					if (_003CtransitionOptionSceneCapture_003E5__3.SceneCaptureEffect != null && !StringUtils.IsBlank(_003CtransitionOptionSceneCapture_003E5__3.SceneCaptureEffect))
					{
						UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.KuroCaptureSceneColor.Release", (APlayerController)null);
						UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.KuroCaptureSceneColor.ImmediateCapture 5", (APlayerController)null);
						if (_003C_003E8__1.eventManager != null)
						{
							_003C_003E8__1.eventManager.OnSceneColorCaptured.Add((Action)onCapturedCallback);
							_003CbIsWaitingCapture_003E5__2 = true;
						}
						else
						{
							Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "获取 KuroCaptureEventManager 失败！", default(ReadOnlySpan<(string, object)>));
						}
						EffectSystem instance = EffectSystem.Instance;
						UWorld? world = GlobalData.World;
						TsBaseCharacter? baseCharacter = Global.BaseCharacter;
						subLevelVisibleAssistant.ScreenCaptureEffectHandle = instance.SpawnEffect((UObject?)(object)world, (baseCharacter != null) ? new Nullable(((AActor)baseCharacter).D_GetTransform()) : ((Nullable)null), _003CtransitionOptionSceneCapture_003E5__3.SceneCaptureEffect, "[LevelEventSetSubLevelsVisible]", null, EEffectType.Scene, null, (ELoadEffectResult result3, int _) =>
						{
							_003C_003E8__1._003C_003E4__this.WaitSceneShotLoadedPromise.SetResult(result3);
						});
						EffectSystem.Instance.GetEffectActor(subLevelVisibleAssistant.ScreenCaptureEffectHandle).K2_AttachToActor((AActor?)(object)Global.BaseCharacter, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
						val3 = subLevelVisibleAssistant.WaitSceneShotLoadedPromise.Promise.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ELoadEffectResult>, _003CStartSetSubLevelsVisible_003Ed__12>(ref val3, ref this);
							return;
						}
						goto IL_027e;
					}
					goto IL_0336;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				case 1:
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_027e;
				case 2:
					val = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03c5;
				case 3:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0443;
				case 4:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04d2;
				case 5:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0582;
				case 6:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_067d;
				case 7:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_070c;
					}
					IL_0443:
					val2.GetResult();
					goto IL_04d9;
					IL_061c:
					val4 = subLevelVisibleAssistant.SetVisibleImp(@params);
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartSetSubLevelsVisible_003Ed__12>(ref val2, ref this);
						return;
					}
					goto IL_067d;
					IL_00c0:
					val2.GetResult();
					goto end_IL_000e;
					IL_027e:
					result = val3.GetResult();
					if (result != ELoadEffectResult.Success)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("loadResult", result);
						buffer[1] = ("Path", _003CtransitionOptionSceneCapture_003E5__3.SceneCaptureEffect);
						buffer[2] = ("ActionId", subLevelVisibleAssistant.Id);
						buffer[3] = ("GroupId", subLevelVisibleAssistant.GroupId);
						instance2.Error((ELogModule)122, (ELogAuthor)19, "SubLevelController.SubLevelVisibleAssistant:StartSetSubLevelsVisible 加载SceneCaptureEffect错误", (ReadOnlySpan<(string, object)>)buffer);
					}
					goto IL_0336;
					IL_0336:
					_003CscreenEffectLoop_003E5__4 = null;
					if (_003CtransitionOptionSceneCapture_003E5__3.ScreenEffectLoop != null && !StringUtils.IsBlank(_003CtransitionOptionSceneCapture_003E5__3.ScreenEffectLoop))
					{
						val = subLevelVisibleAssistant.PlayScreenEffect(_003CtransitionOptionSceneCapture_003E5__3.ScreenEffectLoop).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EffectScreenPlayData_C>, _003CStartSetSubLevelsVisible_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_03c5;
					}
					goto IL_03d6;
					IL_067d:
					val2.GetResult();
					if (_003CtransitionOptionSceneCapture_003E5__3.ScreenEffect == null || StringUtils.IsBlank(_003CtransitionOptionSceneCapture_003E5__3.ScreenEffect))
					{
						break;
					}
					val = subLevelVisibleAssistant.PlayScreenEffect(_003CtransitionOptionSceneCapture_003E5__3.ScreenEffect).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EffectScreenPlayData_C>, _003CStartSetSubLevelsVisible_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_070c;
					IL_04d9:
					if (_003CtransitionOptionSceneCapture_003E5__3.DelayTime.HasValue)
					{
						float num2 = _003CtransitionOptionSceneCapture_003E5__3.DelayTime.Value * 1000f;
						if (num2 >= 20f && num2 <= 180000f)
						{
							val4 = TimerSystem.GameplayTimeInstance.Wait(num2, (Stat)null);
							val2 = val4.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 5);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartSetSubLevelsVisible_003Ed__12>(ref val2, ref this);
								return;
							}
							goto IL_0582;
						}
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
						buffer2[0] = ("ActionId", subLevelVisibleAssistant.Id);
						buffer2[1] = ("GroupId", subLevelVisibleAssistant.GroupId);
						buffer2[2] = ("DelayTime", _003CtransitionOptionSceneCapture_003E5__3.DelayTime);
						instance3.Error((ELogModule)122, (ELogAuthor)40, "SubLevelController.SubLevelVisibleAssistant:StartSetSubLevelsVisible 等待指定时间配置过长或过短，跳过等待", (ReadOnlySpan<(string, object)>)buffer2);
					}
					goto IL_061c;
					IL_03c5:
					result2 = val.GetResult();
					_003CscreenEffectLoop_003E5__4 = result2;
					goto IL_03d6;
					IL_04d2:
					val2.GetResult();
					goto IL_04d9;
					IL_0582:
					val2.GetResult();
					goto IL_061c;
					IL_070c:
					val.GetResult();
					break;
					IL_03d6:
					if (_003CbIsWaitingCapture_003E5__2)
					{
						val4 = _003C_003E8__1.waitCapturePromise.Promise;
						val2 = val4.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartSetSubLevelsVisible_003Ed__12>(ref val2, ref this);
							return;
						}
						goto IL_0443;
					}
					TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
					{
						_003C_003E8__1.waitCapturePromise.SetResult();
					}), (Stat)null, (string)null);
					val4 = _003C_003E8__1.waitCapturePromise.Promise;
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartSetSubLevelsVisible_003Ed__12>(ref val2, ref this);
						return;
					}
					goto IL_04d2;
				}
				EffectScreenPlayData_C effectScreenPlayData_C = _003CscreenEffectLoop_003E5__4;
				if (effectScreenPlayData_C != null && ((UnrealObject)effectScreenPlayData_C).IsValid())
				{
					ScreenEffectSystem.GetInstance().EndScreenEffect(_003CscreenEffectLoop_003E5__4);
				}
				if (EffectSystem.Instance.IsValid(subLevelVisibleAssistant.ScreenCaptureEffectHandle))
				{
					EffectSystem.Instance.StopEffectById(subLevelVisibleAssistant.ScreenCaptureEffectHandle, "[SubLevelVisibleAssistant.StopScreenCaptureEffect]", immediately: false);
					subLevelVisibleAssistant.ScreenCaptureEffectHandle = 0;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CtransitionOptionSceneCapture_003E5__3 = null;
				_003CscreenEffectLoop_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CtransitionOptionSceneCapture_003E5__3 = null;
			_003CscreenEffectLoop_003E5__4 = null;
			_003C_003Et__builder.SetResult();
			void onCapturedCallback()
			{
				((_003C_003Ec__DisplayClass12_0)(object)this).waitCapturePromise.SetResult();
				if (((_003C_003Ec__DisplayClass12_0)(object)this).eventManager != null)
				{
					((_003C_003Ec__DisplayClass12_0)(object)this).eventManager.OnSceneColorCaptured.Remove((Action)onCapturedCallback);
				}
			}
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

	private CustomPromise<ELoadEffectResult>? WaitSceneShotLoadedPromise;

	private int ScreenCaptureEffectHandle;

	private int Id;

	private int GroupId;

	private GeneralContext? Context;

	protected override void OnDestroy()
	{
		ClearPromise();
	}

	[AsyncStateMachine(typeof(_003CSetSubLevelVisible_003Ed__6))]
	public UniTask<bool> SetSubLevelVisible(SetSubLevelVisibleParams @params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetSubLevelVisible_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.@params = @params;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetSubLevelVisible_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteImp_003Ed__7))]
	private UniTask<bool> ExecuteImp(SetSubLevelVisibleParams @params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteImp_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.@params = @params;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteImp_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitPromise()
	{
		WaitSceneShotLoadedPromise = new CustomPromise<ELoadEffectResult>();
	}

	private void ClearPromise()
	{
		WaitSceneShotLoadedPromise = null;
	}

	private void BeforeStartSetSubLevelsVisible(ClientPreEnableSubLevels @params)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IEnableSubLevelTransitionWithSceneCapture transitionOption = @params.TransitionOption;
		bool flag = false;
		Nullable val = ((transitionOption != null) ? new Nullable(((IEnableSubLevelTransitionType)transitionOption).Type) : ((Nullable)null));
		flag = !val.HasValue || (int)val.GetValueOrDefault() != 0 || transitionOption.IsAllowInput != true;
		SubLevelModel.Instance.SetSubLevelSwitching(flag);
		InputDistributeController.Instance.RefreshInputTag();
	}

	private void AfterStartSetSubLevelsVisible(ClientPreEnableSubLevels @params)
	{
		SubLevelModel.Instance.UnsetSubLevelSwitching();
		InputDistributeController.Instance.RefreshInputTag();
	}

	[AsyncStateMachine(typeof(_003CStartSetSubLevelsVisible_003Ed__12))]
	private UniTask StartSetSubLevelsVisible(ClientPreEnableSubLevels @params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartSetSubLevelsVisible_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.@params = @params;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartSetSubLevelsVisible_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetVisibleImp_003Ed__13))]
	private UniTask SetVisibleImp(ClientPreEnableSubLevels @params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetVisibleImp_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.@params = @params;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetVisibleImp_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnableLevel_003Ed__14))]
	private UniTask EnableLevel(string levelPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnableLevel_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.levelPath = levelPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnableLevel_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDisableLevel_003Ed__15))]
	private UniTask DisableLevel(string levelPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDisableLevel_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.levelPath = levelPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDisableLevel_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayScreenEffect_003Ed__16))]
	private UniTask<EffectScreenPlayData_C> PlayScreenEffect(string screenEffectPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayScreenEffect_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EffectScreenPlayData_C>.Create();
		obj._003C_003E4__this = this;
		obj.screenEffectPath = screenEffectPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayScreenEffect_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckLevelPathEmpty(string path, string enableOrDisable)
	{
		if (!StringUtils.IsBlank(path))
		{
			return false;
		}
		string text = "";
		if (Context != null)
		{
			switch (Context.Type)
			{
			case EGeneralContextType.Entity:
			{
				EntityContext entityContext = (EntityContext)Context;
				Entity val = EntitySystem.Instance.Get(entityContext.EntityId.Value);
				text = (((val != null) ? val.GetComponent<CreatureDataComponent>() : null)?.GetPbDataId() ?? 0).ToString();
				break;
			}
			case EGeneralContextType.GeneralLogicTree:
			{
				GeneralLogicTreeContext generalLogicTreeContext = (GeneralLogicTreeContext)Context;
				text = $"{generalLogicTreeContext.TreeConfigId}_{generalLogicTreeContext.NodeId}";
				break;
			}
			}
		}
		string obj = "想要" + enableOrDisable + "的子关卡路径为空,配置来源：" + text;
		ErrorCodeController.Instance.OpenConfirmBoxByText(obj);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("subLevelPath", path);
		buffer[1] = ("source", text);
		instance.Error((ELogModule)122, (ELogAuthor)19, "SubLevelController.SubLevelVisibleAssistant 想要disable的子关卡路径为空", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	private void RequestSetSubLevelVisible(IList<string>? showSubLevels, IList<string>? hideSubLevels)
	{
		SceneSubLevelsRequest val = SceneSubLevelsRequest.Create();
		if (showSubLevels != null && showSubLevels.Count > 0)
		{
			val.ShowSubLevels.AddRange((IEnumerable<string>)showSubLevels);
		}
		if (hideSubLevels != null && hideSubLevels.Count > 0)
		{
			val.HideSubLevels.AddRange((IEnumerable<string>)hideSubLevels);
		}
		Net.Instance.Call((ERequestMessageId)23343, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}), 0);
	}
}

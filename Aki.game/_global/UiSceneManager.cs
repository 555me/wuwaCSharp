using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Kpose.Blueprint;
using AkiClient.Game.Aki.Map.UISceneLevel.UI_Scene.UI_BP;
using AkiClient.Game.Aki.Render.RuntimeBP.GI;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.UiComponent;
using CSharpScript.Game.Render;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class UiSceneManager : Singleton, ITickable
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass138_0
	{
		public UiSceneManager _003C_003E4__this;

		public Action callBack;

		public CustomPromise<bool> customPromise;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public bool isDone;

		public CustomPromise<bool> customPromise;

		internal void _003CSwitchUiSceneWithBlackScreen_003Eb__0(bool isSuccess)
		{
			isDone = true;
			customPromise.SetResult(isSuccess);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExitScene_003Ed__139 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiSceneManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSceneManager uiSceneManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = WorldController.Instance.EndWorldOriginInUiMode();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitScene_003Ed__139>(ref val2, ref this);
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
				RenderModuleController.Instance.ResetKuroUiSceneLoadOffset();
				uiSceneManager.ResetLandscapeValue();
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.ForceUpdateCSMOnce 1", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.EnableKuroTranslucentPrePassStencilFixed {uiSceneManager.LastStencilFixedValue}", (APlayerController)null);
				UKuroRenderingRuntimeBPPluginBPLibrary.SetDisableEffectPostProcessVolume((UObject)(object)GlobalData.World, false, 10f);
				RenderUtil.EndPSOSyncMode();
				uiSceneManager.CloseUiScene();
				if (Info.Instance.IsMacPlatform())
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowHardwareOcclusion 1", (APlayerController)null);
				}
				EventSystem.Instance.Emit(EEventName.UiSceneLastStepInExitScene);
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
	private struct _003CLoadDangoActorList_003Ed__115 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<TsUiSceneDangoActor>> _003C_003Et__builder;

		public List<IRacingBetsDangoActorData> dangoOddsList;

		public UiSceneManager _003C_003E4__this;

		public Action<TsUiSceneDangoActor> createCallback;

		private List<TsUiSceneDangoActor> _003CactorList_003E5__2;

		private Awaiter<object> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSceneManager uiSceneManager = _003C_003E4__this;
			List<TsUiSceneDangoActor> result2;
			try
			{
				Awaiter<object> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ac;
				}
				if (dangoOddsList.Count > 0)
				{
					_003CactorList_003E5__2 = new List<TsUiSceneDangoActor>();
					CustomPromise<object> customPromise = new CustomPromise<object>();
					List<int> result = new List<int>(dangoOddsList.Count);
					for (int i = 0; i < dangoOddsList.Count; i++)
					{
						result.Add(0);
					}
					List<IRacingBetsDangoActorData>.Enumerator enumerator = dangoOddsList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IRacingBetsDangoActorData current = enumerator.Current;
							TsUiSceneDangoActor tsUiSceneDangoActor = uiSceneManager.InitDangoActor(current.UiModelUseWay);
							_003CactorList_003E5__2.Add(tsUiSceneDangoActor);
							UiModelActorComponent? uiModelActorComponent = tsUiSceneDangoActor.Model.CheckGetComponent<UiModelActorComponent>();
							UiDangoLoadComponent uiDangoLoadComponent = tsUiSceneDangoActor.Model.CheckGetComponent<UiDangoLoadComponent>();
							uiModelActorComponent?.SetTransformByTag(current.DangoPointCase);
							uiDangoLoadComponent?.LoadModelByDangoId(current.DangoId, waitMeshStreaming: true, () =>
							{
								result.RemoveAt(result.Count - 1);
								if (result.Count <= 0)
								{
									customPromise.SetResult((object)null);
								}
							});
							createCallback?.Invoke(tsUiSceneDangoActor);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CLoadDangoActorList_003Ed__115>(ref val, ref this);
						return;
					}
					goto IL_01ac;
				}
				result2 = new List<TsUiSceneDangoActor>();
				goto end_IL_000e;
				IL_01ac:
				val.GetResult();
				result2 = _003CactorList_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactorList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactorList_003E5__2 = null;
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
	private struct _003CLoadScene_003Ed__138 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiSceneManager _003C_003E4__this;

		public Action callBack;

		public string sceneId;

		private _003C_003Ec__DisplayClass138_0 _003C_003E8__1;

		private bool _003CisSuccess_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSceneManager uiSceneManager = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0191;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass138_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.callBack = callBack;
					UKuroRenderingRuntimeBPPluginBPLibrary.SetDisableEffectPostProcessVolume((UObject)(object)GlobalData.World, true, 10f);
					RenderUtil.BeginPSOSyncMode();
					UniTask val2 = WorldController.Instance.StartWorldOriginInUiMode(uiSceneManager.GetUiSceneWorldOrigin(sceneId));
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadScene_003Ed__138>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				_003C_003E8__1.customPromise = new CustomPromise<bool>();
				_003CisSuccess_003E5__2 = uiSceneManager.OpenUiScene(sceneId, UiSceneLoadedFinish);
				if (!_003CisSuccess_003E5__2)
				{
					_003C_003E8__1.callBack();
					_003C_003E8__1.customPromise.SetResult(false);
				}
				val = _003C_003E8__1.customPromise.Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadScene_003Ed__138>(ref val, ref this);
					return;
				}
				goto IL_0191;
				IL_0191:
				val.GetResult();
				uiSceneManager.RecordAndLandscapeValue();
				if (_003CisSuccess_003E5__2 && uiSceneManager.CurUiSceneId == sceneId)
				{
					UiSceneUtils.SetSceneFloorReflection(isShow: true, isForce: true);
				}
				UKuroRenderingRuntimeBPPluginBPLibrary.SetDisableEffectPostProcessVolume((UObject)(object)GlobalData.World, true, 10f);
				uiSceneManager.LastStencilFixedValue = UKismetSystemLibrary.GetConsoleVariableIntValue("r.EnableKuroTranslucentPrePassStencilFixed");
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.EnableKuroTranslucentPrePassStencilFixed 1", (APlayerController)null);
				if (Info.Instance.IsMacPlatform())
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.AllowHardwareOcclusion 0", (APlayerController)null);
				}
				EventSystem.Instance.Emit(EEventName.UiSceneLastStepInLoadScene);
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
			void UiSceneLoadedFinish()
			{
				((_003C_003Ec__DisplayClass138_0)(object)this)._003C_003E4__this.SetEnterSceneCamera();
				((_003C_003Ec__DisplayClass138_0)(object)this).callBack();
				((_003C_003Ec__DisplayClass138_0)(object)this).customPromise.SetResult(false);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSwitchUiSceneWithBlackScreen_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string sceneId;

		public Func<bool, UniTask> callBack;

		private _003C_003Ec__DisplayClass20_0 _003C_003E8__1;

		public UiSceneManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private object _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private HashSet<string> _003CwaitingRemovedLevelNames_003E5__4;

		private bool _003CisSuccess_003E5__5;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0424: Unknown result type (might be due to invalid IL or missing references)
			//IL_0428: Unknown result type (might be due to invalid IL or missing references)
			//IL_042d: Unknown result type (might be due to invalid IL or missing references)
			//IL_045d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0462: Unknown result type (might be due to invalid IL or missing references)
			//IL_046a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0442: Unknown result type (might be due to invalid IL or missing references)
			//IL_0444: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0386: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_035e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSceneManager uiSceneManager = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass20_0();
					if (!StringUtils.IsBlank(sceneId))
					{
						val2 = BlackScreenController.Instance.AddBlackScreenAsync("Start", "SwitchScene");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchUiSceneWithBlackScreen_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_014f;
					}
					Log.Instance.Error((ELogModule)126, (ELogAuthor)44, "[UiSceneManager.SwitchUiSceneWithBlackScreen] sceneId 为空", default(ReadOnlySpan<(string, object)>));
					if (callBack != null)
					{
						val2 = callBack(arg: false);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchUiSceneWithBlackScreen_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_00d0;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d0;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014f;
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
					break;
					IL_014f:
					val.GetResult();
					_003C_003E8__1.isDone = false;
					break;
					IL_00d0:
					val.GetResult();
					goto end_IL_000e;
				}
				try
				{
					if ((uint)(num - 2) > 3u)
					{
						if (num == 6)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0479;
						}
						_003C_003E7__wrap2 = 0;
					}
					try
					{
						Awaiter<bool> val3;
						bool result;
						switch (num)
						{
						default:
							val2 = WorldController.Instance.UpdateWorldOriginInUiMode(uiSceneManager.GetUiSceneWorldOrigin(sceneId));
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchUiSceneWithBlackScreen_003Ed__20>(ref val, ref this);
								return;
							}
							goto IL_01fb;
						case 2:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01fb;
						case 3:
							val3 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02a6;
						case 4:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0320;
						case 5:
							{
								val = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
								goto IL_0395;
							}
							IL_0395:
							val.GetResult();
							break;
							IL_01fb:
							val.GetResult();
							_003CwaitingRemovedLevelNames_003E5__4 = uiSceneManager.CollectWaitingRemovedLevelNames(sceneId);
							_003C_003E8__1.customPromise = new CustomPromise<bool>();
							uiSceneManager.SwitchUiScene(sceneId, (bool isSuccess) =>
							{
								_003C_003E8__1.isDone = true;
								_003C_003E8__1.customPromise.SetResult(isSuccess);
							});
							val3 = _003C_003E8__1.customPromise.Promise.GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSwitchUiSceneWithBlackScreen_003Ed__20>(ref val3, ref this);
								return;
							}
							goto IL_02a6;
							IL_0320:
							val.GetResult();
							goto IL_0327;
							IL_02a6:
							result = val3.GetResult();
							_003CisSuccess_003E5__5 = result;
							if (_003CisSuccess_003E5__5)
							{
								val2 = uiSceneManager.WaitOldLevelsRemovedAsync(_003CwaitingRemovedLevelNames_003E5__4);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 4);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchUiSceneWithBlackScreen_003Ed__20>(ref val, ref this);
									return;
								}
								goto IL_0320;
							}
							goto IL_0327;
							IL_0327:
							if (callBack == null)
							{
								break;
							}
							val2 = callBack(_003CisSuccess_003E5__5);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 5);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchUiSceneWithBlackScreen_003Ed__20>(ref val, ref this);
								return;
							}
							goto IL_0395;
						}
						_003CwaitingRemovedLevelNames_003E5__4 = null;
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
						Log.Instance.ErrorWithStack((ELogModule)126, (ELogAuthor)44, "[UiSceneManager.SwitchUiSceneWithBlackScreen] 切换3d ui场景失败", ex2, new ReadOnlySpan<(string, object)>(("error", (object)ex2.Message)));
						if (!_003C_003E8__1.isDone && callBack != null)
						{
							val2 = callBack(arg: false);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 6);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchUiSceneWithBlackScreen_003Ed__20>(ref val, ref this);
								return;
							}
							goto IL_0479;
						}
					}
					goto IL_0480;
					IL_0479:
					val.GetResult();
					goto IL_0480;
					IL_0480:
					_003C_003E7__wrap1 = null;
				}
				finally
				{
					if (num < 0)
					{
						BlackScreenController.Instance.RemoveBlackScreen("Close", "SwitchScene");
					}
				}
				end_IL_000e:;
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
	private struct _003CWaitOldLevelsRemovedAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HashSet<string> waitingRemovedLevelNames;

		public UiSceneManager _003C_003E4__this;

		private long _003CstartTick_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSceneManager uiSceneManager = _003C_003E4__this;
			try
			{
				if (num == 0 || (waitingRemovedLevelNames != null && waitingRemovedLevelNames.Count != 0))
				{
					try
					{
						if (num != 0)
						{
							_003CstartTick_003E5__2 = Environment.TickCount64;
							goto IL_00e9;
						}
						Awaiter val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e2;
						IL_00e2:
						val.GetResult();
						goto IL_00e9;
						IL_00e9:
						if (uiSceneManager.IsAnyWaitingLevelLoaded(waitingRemovedLevelNames))
						{
							if (Environment.TickCount64 - _003CstartTick_003E5__2 < 2000)
							{
								YieldAwaitable val2 = UniTask.Yield();
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitOldLevelsRemovedAsync_003Ed__23>(ref val, ref this);
									return;
								}
								goto IL_00e2;
							}
							Log.Instance.Warn((ELogModule)126, (ELogAuthor)98, "[UiSceneManager.SwitchUiSceneWithBlackScreen] 等待旧场景卸载超时", new ReadOnlySpan<(string, object)>(("timeoutMs", (object)2000L)));
						}
					}
					catch (Exception ex)
					{
						Log.Instance.ErrorWithStack((ELogModule)126, (ELogAuthor)98, "[UiSceneManager.SwitchUiSceneWithBlackScreen] 等待旧场景卸载异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					}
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

	private int? LastClvEnableValue;

	private float? LastScreenPercentage;

	private const long OldLevelRemoveMaxWaitMs = 2000L;

	public string CurUiSceneId = string.Empty;

	public HashSet<string> CurUiScenePathSet = new HashSet<string>();

	public string GlobalGiMainScene = string.Empty;

	protected Action? LoadSuccessFunction;

	protected Action<bool>? SwitchUiSceneFunction;

	private readonly Stack<SkeletalObserverHandle> WeaponObserverStack = new Stack<SkeletalObserverHandle>();

	private readonly Stack<SkeletalObserverHandle> WeaponScabbardStack = new Stack<SkeletalObserverHandle>();

	private SkeletalObserverHandle PhantomObserver;

	private SkeletalObserverHandle? HuluObserver;

	private SkeletalObserverHandle HandBookObserver;

	private readonly Stack<TsUiSceneRoleActor> RoleSystemActorStack = new Stack<TsUiSceneRoleActor>();

	public int SelectFormationPosition = -1;

	private readonly List<TsUiSceneRoleActor> RoleFormationActorList = new List<TsUiSceneRoleActor>();

	private SkeletalObserverHandle GachaItemObserver;

	private SkeletalObserverHandle? DreamLinkRoleSkeletalHandle;

	private readonly List<SkeletalObserverHandle> DreamLinkWeaponSkeletalHandleStack = new List<SkeletalObserverHandle>();

	private BP_KposeBase_C? HandBookVision;

	private SkeletalObserverHandle? VisionSkeletalHandle;

	private SkeletalObserverHandle? AbyssDangoObserver;

	private SkeletalObserverHandle? LordSkeletalHandle;

	private SkeletalObserverHandle? AdamSmasherSkeletalHandle;

	private readonly Vector LocationOffset = Vector.Create();

	private FVector2D ScreenPosition = new FVector2D();

	private SkeletalObserverHandle GliderSkeletalHandle;

	private SkeletalObserverHandle? SpecialItemSummonSkeletalHandle;

	private readonly Stack<SkeletalObserverHandle> VehicleModelStack = new Stack<SkeletalObserverHandle>();

	private int LastStencilFixedValue;

	private int LastHideLandscapeValue;

	private int StartSequenceFrame;

	private int EndSequenceFrame;

	private static UiSceneManager? _instance;

	public static UiSceneManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiSceneManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		GlobalData.SetUiState((EKuroUI3DState)0);
		CurUiSceneId = string.Empty;
		CurUiScenePathSet.Clear();
		EventSystem.Instance.Add(EEventName.ResetModuleAfterResetToBattleView, (Action)ForceCloseUiSceneImmediately);
	}

	private void UnloadLastAndRecordCurrentUiScene(string sceneId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		UKuroUiSceneSystem kuroUiSceneSystem = UKuroUiSceneSystem.GetKuroUiSceneSystem(GlobalData.World);
		Nullable sceneConfig = UiViewConfig.Instance.GetSceneConfig(sceneId);
		if (!sceneConfig.HasValue)
		{
			return;
		}
		UiSceneCsv value = sceneConfig.Value;
		HashSet<string> hashSet = new HashSet<string>(value.SceneList());
		foreach (string item in CurUiScenePathSet)
		{
			if (!hashSet.Contains(item))
			{
				kuroUiSceneSystem.UnloadUiScene(item);
			}
		}
		CurUiScenePathSet = hashSet;
		value = sceneConfig.Value;
		GlobalGiMainScene = value.MainScene;
		kuroUiSceneSystem.CurrentShowScenePath = GlobalGiMainScene;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("sceneId", sceneId);
		buffer[1] = ("GlobalGIMainScene", GlobalGiMainScene);
		instance.Info((ELogModule)126, (ELogAuthor)87, "当前应用到GlobalGI的场景路径", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void PreloadAllUiScene()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UKuroUiSceneSystem kuroUiSceneSystem = UKuroUiSceneSystem.GetKuroUiSceneSystem(GlobalData.World);
		FVectorDouble kuroUiSceneLoadOffset = RenderModuleController.Instance.GetKuroUiSceneLoadOffset();
		foreach (string item in CurUiScenePathSet)
		{
			kuroUiSceneSystem.D_PreloadUiScene(item, kuroUiSceneLoadOffset);
		}
	}

	private void EndAllUiSceneRendering()
	{
		UKuroUiSceneSystem kuroUiSceneSystem = UKuroUiSceneSystem.GetKuroUiSceneSystem(GlobalData.World);
		foreach (string item in CurUiScenePathSet)
		{
			if (kuroUiSceneSystem.AllStreamingLevelInfo.Get(item) == null)
			{
				Log.Instance.Error((ELogModule)126, (ELogAuthor)87, "退出3d ui 关卡，关卡不存在", new ReadOnlySpan<(string, object)>(("ScenePath", (object)item)));
				break;
			}
		}
		kuroUiSceneSystem.EndUiSceneRendering();
		CurUiScenePathSet.Clear();
		GlobalGiMainScene = string.Empty;
	}

	private void StartAllUiSceneRendering()
	{
		UKuroUiSceneSystem kuroUiSceneSystem = UKuroUiSceneSystem.GetKuroUiSceneSystem(GlobalData.World);
		foreach (string item in CurUiScenePathSet)
		{
			if (kuroUiSceneSystem.AllStreamingLevelInfo.Get(item) == null)
			{
				Log.Instance.Error((ELogModule)126, (ELogAuthor)87, "渲染3d ui 场景，关卡不存在", new ReadOnlySpan<(string, object)>(("ScenePath", (object)item)));
				break;
			}
		}
		kuroUiSceneSystem.StartUiSceneRendering();
	}

	private bool CheckOpenUiScene(string sceneId)
	{
		if (GlobalData.World == null)
		{
			return false;
		}
		if (GlobalData.IsUiSceneLoading)
		{
			return false;
		}
		if (UiViewConfig.Instance.GetScenePathList(sceneId).Length == 0)
		{
			Log.Instance.Error((ELogModule)126, (ELogAuthor)87, "检查ui场景id配置，场景列表不存在", new ReadOnlySpan<(string, object)>(("sceneId", (object)sceneId)));
			return false;
		}
		return true;
	}

	private FVectorDouble GetUiSceneWorldOrigin(string sceneId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Nullable sceneConfig = UiViewConfig.Instance.GetSceneConfig(sceneId);
		if (sceneConfig.HasValue)
		{
			UiSceneCsv value = sceneConfig.Value;
			if (value.WorldOrigin.HasValue)
			{
				value = sceneConfig.Value;
				IntVector value2 = value.WorldOrigin.Value;
				return new FVectorDouble((double)value2.X, (double)value2.Y, (double)value2.Z);
			}
		}
		return FVectorDouble.ZeroVector;
	}

	private void SetKuroUiSceneLoadOffset(string sceneId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Nullable sceneConfig = UiViewConfig.Instance.GetSceneConfig(sceneId);
		if (sceneConfig.HasValue)
		{
			UiSceneCsv value = sceneConfig.Value;
			IntVector value2 = value.WorldOffset.Value;
			double num = value2.X;
			value = sceneConfig.Value;
			value2 = value.WorldOffset.Value;
			double num2 = value2.Y;
			value = sceneConfig.Value;
			value2 = value.WorldOffset.Value;
			FVectorDouble kuroUiSceneLoadOffset = new FVectorDouble(num, num2, (double)value2.Z);
			RenderModuleController.Instance.SetKuroUiSceneLoadOffset(kuroUiSceneLoadOffset);
		}
	}

	private bool DisableClvForUiScene(string sceneId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable sceneConfig = UiViewConfig.Instance.GetSceneConfig(sceneId);
		if (sceneConfig.HasValue)
		{
			UiSceneCsv value = sceneConfig.Value;
			if (value.DisableClv)
			{
				if (!LastClvEnableValue.HasValue)
				{
					LastClvEnableValue = UKismetSystemLibrary.GetConsoleVariableIntValue("r.CLV.Enable");
				}
				UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("r.CLV.Enable", 0);
				return true;
			}
		}
		return false;
	}

	private void RestoreClvEnableValue()
	{
		if (LastClvEnableValue.HasValue)
		{
			if (UKismetSystemLibrary.GetConsoleVariableIntValue("r.CLV.Enable") == 0)
			{
				UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Int("r.CLV.Enable", LastClvEnableValue.Value);
			}
			LastClvEnableValue = null;
		}
	}

	public bool OpenUiScene(string sceneId, Action? successCallBack = null)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckOpenUiScene(sceneId))
		{
			return false;
		}
		UiSceneUtils.RecordSceneFloorReflection();
		if (CurUiSceneId == sceneId)
		{
			if (!HandleEnterUiSceneParams())
			{
				LoadSuccessFunction = successCallBack;
				GlobalData.SetUiState((EKuroUI3DState)1);
				return true;
			}
			successCallBack?.Invoke();
			return true;
		}
		bool flag = DisableClvForUiScene(sceneId);
		SetKuroUiSceneLoadOffset(sceneId);
		FVectorDouble kuroUiSceneLoadOffset = RenderModuleController.Instance.GetKuroUiSceneLoadOffset();
		UnloadLastAndRecordCurrentUiScene(sceneId);
		if (!flag)
		{
			RestoreClvEnableValue();
		}
		PreloadAllUiScene();
		CurUiSceneId = sceneId;
		FTransformDouble value = RenderModuleController.Instance.UiSceneOffsetTransform.Value;
		value.SetLocation(ref kuroUiSceneLoadOffset);
		RenderModuleController.Instance.UiSceneOffsetTransform = value;
		RenderModuleController.Instance.DebugUiSceneLoadOffset = kuroUiSceneLoadOffset;
		RenderModuleController.Instance.DebugInUiSceneRendering = true;
		LoadSuccessFunction = successCallBack;
		GlobalData.SetUiState((EKuroUI3DState)1);
		EventSystem.Instance.Emit(EEventName.UiSceneStartLoad);
		return true;
	}

	public void SwitchUiScene(string sceneId, Action<bool>? callBack = null)
	{
		SwitchUiSceneFunction = callBack;
		if (!OpenUiScene(sceneId, () =>
		{
			Log.Instance.Info((ELogModule)126, (ELogAuthor)44, "切换3d ui场景成功", new ReadOnlySpan<(string, object)>(("sceneId", (object)sceneId)));
			SwitchUiSceneFunction?.Invoke(obj: true);
			SwitchUiSceneFunction = null;
		}))
		{
			Log.Instance.Error((ELogModule)126, (ELogAuthor)44, "切换3d ui场景失败", new ReadOnlySpan<(string, object)>(("sceneId", (object)sceneId)));
			SwitchUiSceneFunction?.Invoke(obj: false);
			SwitchUiSceneFunction = null;
		}
	}

	[AsyncStateMachine(typeof(_003CSwitchUiSceneWithBlackScreen_003Ed__20))]
	public UniTask SwitchUiSceneWithBlackScreen(string sceneId, Func<bool, UniTask>? callBack = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchUiSceneWithBlackScreen_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sceneId = sceneId;
		obj.callBack = callBack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchUiSceneWithBlackScreen_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private HashSet<string>? CollectWaitingRemovedLevelNames(string sceneId)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (CurUiScenePathSet.Count == 0 || CurUiSceneId == sceneId)
		{
			return null;
		}
		UKuroUiSceneSystem kuroUiSceneSystem = UKuroUiSceneSystem.GetKuroUiSceneSystem(GlobalData.World);
		Nullable sceneConfig = UiViewConfig.Instance.GetSceneConfig(sceneId);
		if (kuroUiSceneSystem == null || !sceneConfig.HasValue)
		{
			return null;
		}
		UiSceneCsv value = sceneConfig.Value;
		HashSet<string> hashSet = new HashSet<string>(value.SceneList());
		HashSet<string> hashSet2 = null;
		UKuroUiSceneInfo val = default;
		foreach (string item in CurUiScenePathSet)
		{
			if (hashSet.Contains(item) || !kuroUiSceneSystem.AllStreamingLevelInfo.TryGetValue(item, ref val) || ((val != null) ? val.LevelStreaming : null) == null)
			{
				continue;
			}
			string text = ((object)((ULevelStreaming)val.LevelStreaming).GetWorldAssetPackageFName()/*cast due to constrained. prefix*/).ToString();
			if (!string.IsNullOrEmpty(text))
			{
				if (hashSet2 == null)
				{
					hashSet2 = new HashSet<string>();
				}
				hashSet2.Add(text);
			}
		}
		return hashSet2;
	}

	private bool IsAnyWaitingLevelLoaded(HashSet<string> waitingRemovedLevelNames)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		UWorld world = GlobalData.World;
		if (world == null || waitingRemovedLevelNames.Count == 0)
		{
			return false;
		}
		TArray<ULevelStreaming> streamingLevels = world.StreamingLevels;
		for (int i = 0; i < streamingLevels.Num(); i++)
		{
			ULevelStreaming val = streamingLevels.Get(i);
			if (val != null && (val.IsLevelLoaded() || val.IsLevelVisible()))
			{
				string item = ((object)val.GetWorldAssetPackageFName()/*cast due to constrained. prefix*/).ToString();
				if (waitingRemovedLevelNames.Contains(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CWaitOldLevelsRemovedAsync_003Ed__23))]
	private UniTask WaitOldLevelsRemovedAsync(HashSet<string>? waitingRemovedLevelNames)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitOldLevelsRemovedAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.waitingRemovedLevelNames = waitingRemovedLevelNames;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitOldLevelsRemovedAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseUiScene()
	{
		ForceHandleScene();
	}

	private void ForceCloseUiSceneImmediately()
	{
		ForceHandleScene();
	}

	private void ForceHandleScene()
	{
		UiSceneUtils.RestoreSceneFloorReflection();
		if (StringUtils.IsEmpty(CurUiSceneId))
		{
			return;
		}
		CurUiSceneId = string.Empty;
		if (GlobalData.World != null)
		{
			RenderModuleController.Instance.DebugInUiSceneRendering = false;
			RenderModuleController.Instance.DebugStartShowingUiSceneRendering = false;
			EndAllUiSceneRendering();
			HandleExitUiSceneParams();
			RestoreClvEnableValue();
			GlobalData.SetUiState((EKuroUI3DState)0);
		}
		if (SwitchUiSceneFunction != null)
		{
			SwitchUiSceneFunction(obj: false);
			SwitchUiSceneFunction = null;
		}
		LoadSuccessFunction = null;
		if (!Info.Instance.IsPcOrGamepadPlatform())
		{
			UKuroSequencePerformanceManager.CloseKuroPerformanceMode();
			GameSettingsManager.Instance.ReApply(EFunction.MOBILERESOLUTION);
			float? lastScreenPercentage = LastScreenPercentage;
			if (lastScreenPercentage.HasValue && lastScreenPercentage.GetValueOrDefault() > 0f)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ScreenPercentage " + LastScreenPercentage.Value.ToString(CultureInfo.InvariantCulture), (APlayerController)null);
				LastScreenPercentage = null;
			}
			ULGUIBPLibrary.FreeUnusedResourcesInRenderTargetPool();
		}
	}

	public void Tick(float delta)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		if (!GlobalData.IsUiSceneLoading)
		{
			return;
		}
		EKuroUiSceneLoadingState allUiSceneLoadingState = UKuroUiSceneSystem.GetKuroUiSceneSystem(GlobalData.World).GetAllUiSceneLoadingState();
		if ((int)allUiSceneLoadingState == 0 || (int)allUiSceneLoadingState == 1)
		{
			GlobalData.SetUiState((EKuroUI3DState)1);
		}
		else if ((int)allUiSceneLoadingState == 2 && !RenderModuleController.Instance.DebugStartShowingUiSceneRendering)
		{
			StartAllUiSceneRendering();
			RenderModuleController.Instance.DebugStartShowingUiSceneRendering = true;
			GlobalData.SetUiState((EKuroUI3DState)1);
		}
		else if ((int)allUiSceneLoadingState == 3)
		{
			if (!HandleEnterUiSceneParams())
			{
				return;
			}
			GlobalData.SetUiState((EKuroUI3DState)2);
			LoadSuccessFunction?.Invoke();
			if (!Info.Instance.IsPcOrGamepadPlatform())
			{
				float valueOrDefault = LastScreenPercentage.GetValueOrDefault();
				if (!LastScreenPercentage.HasValue)
				{
					valueOrDefault = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.ScreenPercentage");
					LastScreenPercentage = valueOrDefault;
				}
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAA.Sharpness 1.0", (APlayerController)null);
				if (GameSettingsDeviceRender.Instance.IsAndroidPlatformLowest())
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ScreenPercentage 80", (APlayerController)null);
				}
				else
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ScreenPercentage 100", (APlayerController)null);
				}
			}
			EventSystem.Instance.Emit(EEventName.UiSceneLoaded);
			RenderModuleController.Instance.DebugStartShowingUiSceneRendering = false;
		}
		else
		{
			GlobalData.SetUiState((EKuroUI3DState)1);
		}
	}

	private bool HandleEnterUiSceneParams()
	{
		UKuroGISystem kuroGISystem = UKuroGISystem.GetKuroGISystem(GlobalData.World);
		if (kuroGISystem == null)
		{
			return false;
		}
		if (!(kuroGISystem.GetKuroGlobalGIActor() is BP_GlobalGI_C { GlobalPostProcessVolume: not null } bP_GlobalGI_C))
		{
			return false;
		}
		bP_GlobalGI_C.UINeedLerpData = true;
		if (bP_GlobalGI_C.GlobalUiScenePostProcess != null)
		{
			((UPostProcessComponent)bP_GlobalGI_C.GlobalUiScenePostProcess).bEnabled = false;
		}
		bP_GlobalGI_C.GlobalPostProcessVolume.bIsUISceneRendering = true;
		return true;
	}

	private void HandleExitUiSceneParams()
	{
		UKuroGISystem kuroGISystem = UKuroGISystem.GetKuroGISystem(GlobalData.World);
		if (kuroGISystem != null && kuroGISystem.GetKuroGlobalGIActor() is BP_GlobalGI_C bP_GlobalGI_C)
		{
			bP_GlobalGI_C.UINeedLerpData = false;
			if (bP_GlobalGI_C.GlobalPostProcessVolume != null)
			{
				bP_GlobalGI_C.GlobalPostProcessVolume.bIsUISceneRendering = false;
			}
		}
	}

	private SkeletalObserverHandle SpawnSkeletalObserverHandle(EUiModelUseWay useWay)
	{
		if (GlobalData.World == null)
		{
			Log.Instance.Error((ELogModule)126, (ELogAuthor)16, "SpawnSkeletalObserverHandle failed, GlobalData.World is null", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return SkeletalObserverManager.NewSkeletalObserver(useWay);
	}

	public SkeletalObserverHandle InitWeaponObserver(bool needMeshStreaming = false)
	{
		EUiModelUseWay useWay = (needMeshStreaming ? EUiModelUseWay.WeaponWithLoadingIcon : EUiModelUseWay.WeaponInWeaponView);
		SkeletalObserverHandle skeletalObserverHandle = SpawnSkeletalObserverHandle(useWay);
		WeaponObserverStack.Push(skeletalObserverHandle);
		return skeletalObserverHandle;
	}

	public SkeletalObserverHandle GetWeaponObserver()
	{
		if (WeaponObserverStack.Empty)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)16, "[WeaponObserverStack]为空", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return WeaponObserverStack.Peek();
	}

	public void DestroyWeaponObserver(SkeletalObserverHandle weaponObserver)
	{
		if (!WeaponObserverStack.Empty)
		{
			WeaponObserverStack.Delete(weaponObserver);
			SkeletalObserverManager.DestroySkeletalObserver(weaponObserver);
		}
	}

	public void DestroyAllWeaponObserver()
	{
		while (!WeaponObserverStack.Empty)
		{
			SkeletalObserverHandle weaponObserver = WeaponObserverStack.Pop();
			DestroyWeaponObserver(weaponObserver);
		}
	}

	public SkeletalObserverHandle InitWeaponScabbardObserver()
	{
		SkeletalObserverHandle skeletalObserverHandle = SpawnSkeletalObserverHandle(EUiModelUseWay.WeaponInWeaponView);
		WeaponScabbardStack.Push(skeletalObserverHandle);
		return skeletalObserverHandle;
	}

	public SkeletalObserverHandle GetWeaponScabbardObserver()
	{
		if (WeaponScabbardStack.Empty)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)16, "[WeaponScabbardStack]为空", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return WeaponScabbardStack.Peek();
	}

	public void DestroyWeaponScabbardObserver(SkeletalObserverHandle weaponScabbard)
	{
		if (!WeaponScabbardStack.Empty)
		{
			WeaponScabbardStack.Delete(weaponScabbard);
			SkeletalObserverManager.DestroySkeletalObserver(weaponScabbard);
		}
	}

	public void DestroyAllWeaponScabbardObserver()
	{
		while (!WeaponScabbardStack.Empty)
		{
			SkeletalObserverHandle weaponScabbard = WeaponScabbardStack.Pop();
			DestroyWeaponScabbardObserver(weaponScabbard);
		}
	}

	public void InitPhantomObserver()
	{
		if (PhantomObserver != null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)16, "[PhantomObserver]重复初始化", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			PhantomObserver = SpawnSkeletalObserverHandle(EUiModelUseWay.VisionInRoleView);
		}
	}

	public SkeletalObserverHandle GetPhantomObserver()
	{
		if (PhantomObserver == null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)16, "[PhantomObserver]未初始化", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return PhantomObserver;
	}

	public void DestroyPhantomObserver()
	{
		if (PhantomObserver != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(PhantomObserver);
			PhantomObserver = null;
		}
	}

	public SkeletalObserverHandle InitHuluObserver()
	{
		HuluObserver = Instance.SpawnSkeletalObserverHandle(EUiModelUseWay.HuluInSkinView);
		return HuluObserver;
	}

	public SkeletalObserverHandle? GetHuluObserver()
	{
		if (HuluObserver == null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)16, "[HuluObserver]未初始化", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return HuluObserver;
	}

	public void DestroyHuluObserver()
	{
		if (HuluObserver != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(HuluObserver);
			HuluObserver = null;
		}
	}

	public void InitHandBookObserver()
	{
		if (HandBookObserver != null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)16, "[HandBookObserver]重复初始化", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			HandBookObserver = SpawnSkeletalObserverHandle(EUiModelUseWay.VisionInRoleView);
		}
	}

	public SkeletalObserverHandle GetHandBookObserver()
	{
		if (HandBookObserver == null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)16, "[HandBookObserver]未初始化", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return HandBookObserver;
	}

	public void DestroyHandBookObserver()
	{
		if (HandBookObserver != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(HandBookObserver);
			HandBookObserver = null;
		}
	}

	public TsUiSceneRoleActor InitRoleSystemRoleActor(EUiModelUseWay useWay)
	{
		RoleSystemActorStack.Peek()?.SetMoveOutActor();
		TsUiSceneRoleActor tsUiSceneRoleActor = UiSceneRoleActorManager.Instance.CreateUiSceneRoleActor(useWay);
		RoleSystemActorStack.Push(tsUiSceneRoleActor);
		return tsUiSceneRoleActor;
	}

	public TsUiSceneRoleActor? GetRoleSystemRoleActor()
	{
		if (RoleSystemActorStack.Empty)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)16, "[RoleSystemActorStack]为空", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return RoleSystemActorStack.Peek();
	}

	public bool HasRoleSystemRoleActor()
	{
		return !RoleSystemActorStack.Empty;
	}

	public void HideRoleSystemRoleActor()
	{
		if (!RoleSystemActorStack.Empty)
		{
			UiModelBase model = RoleSystemActorStack.Peek().Model;
			UiModelUtil.Instance.SetVisible(model, visible: false);
		}
	}

	public void ShowRoleSystemRoleActor()
	{
		if (!RoleSystemActorStack.Empty)
		{
			UiModelBase model = RoleSystemActorStack.Peek().Model;
			UiModelUtil.Instance.SetVisible(model, visible: true);
		}
	}

	public bool DestroyRoleSystemRoleActor(TsUiSceneRoleActor roleActor)
	{
		bool result = false;
		bool flag = false;
		if (!RoleSystemActorStack.Empty)
		{
			flag = RoleSystemActorStack.Peek() == roleActor;
			RoleSystemActorStack.Delete(roleActor);
			int roleActorIndex = roleActor.GetRoleActorIndex();
			result = UiSceneRoleActorManager.Instance.DestroyUiSceneRoleActor(roleActorIndex);
		}
		if (!RoleSystemActorStack.Empty & flag)
		{
			RoleSystemActorStack.Peek().SetMoveInActor();
		}
		return result;
	}

	public void DestroyAllRoleSystemRoleActor()
	{
		while (!RoleSystemActorStack.Empty)
		{
			int roleActorIndex = RoleSystemActorStack.Pop().GetRoleActorIndex();
			UiSceneRoleActorManager.Instance.DestroyUiSceneRoleActor(roleActorIndex);
		}
	}

	public TsUiSceneRoleActor InitRoleFormationActor(EUiModelUseWay useWay)
	{
		TsUiSceneRoleActor tsUiSceneRoleActor = UiSceneRoleActorManager.Instance.CreateUiSceneRoleActor(useWay);
		RoleFormationActorList.Add(tsUiSceneRoleActor);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ActorIndex", tsUiSceneRoleActor.GetRoleActorIndex());
		buffer[1] = ("UseWay", useWay);
		instance.Info((ELogModule)126, (ELogAuthor)59, "InitRoleFormationRoleActor", (ReadOnlySpan<(string, object)>)buffer);
		return tsUiSceneRoleActor;
	}

	public bool DestroyRoleFormationActor(TsUiSceneRoleActor roleActor)
	{
		int num = RoleFormationActorList.IndexOf(roleActor);
		if (num != -1)
		{
			RoleFormationActorList.RemoveAt(num);
		}
		Log.Instance.Info((ELogModule)126, (ELogAuthor)59, "DestroyRoleFormationRoleActor", new ReadOnlySpan<(string, object)>(("ActorIndex", (object)num)));
		return UiSceneRoleActorManager.Instance.DestroyUiSceneRoleActor(roleActor.GetRoleActorIndex());
	}

	public TsUiSceneRoleActor? GetCurrentSelectFormationRoleActor()
	{
		if (SelectFormationPosition == -1)
		{
			return null;
		}
		return GetRoleFormationActor(SelectFormationPosition);
	}

	public TsUiSceneRoleActor? GetRoleFormationActor(int position)
	{
		for (int num = RoleFormationActorList.Count - 1; num >= 0; num--)
		{
			TsUiSceneRoleActor tsUiSceneRoleActor = RoleFormationActorList[num];
			UiFormationRoleDataComponent uiFormationRoleDataComponent = tsUiSceneRoleActor.Model.CheckGetComponent<UiFormationRoleDataComponent>();
			if (uiFormationRoleDataComponent != null && uiFormationRoleDataComponent.Position == position)
			{
				return tsUiSceneRoleActor;
			}
		}
		return null;
	}

	public void SetRoleFormationActorsVisibleExcept(int exceptPosition, bool othersVisible)
	{
		foreach (TsUiSceneRoleActor roleFormationActor in RoleFormationActorList)
		{
			bool visible = (roleFormationActor.Model?.CheckGetComponent<UiFormationRoleDataComponent>()?.Position == exceptPosition) | othersVisible;
			if (roleFormationActor.Model != null)
			{
				UiModelUtil.Instance.SetVisible(roleFormationActor.Model, visible);
			}
		}
	}

	private void DestroyAllRoleFormationActor()
	{
		foreach (TsUiSceneRoleActor roleFormationActor in RoleFormationActorList)
		{
			int roleActorIndex = roleFormationActor.GetRoleActorIndex();
			UiSceneRoleActorManager.Instance.DestroyUiSceneRoleActor(roleActorIndex);
		}
		RoleFormationActorList.Clear();
	}

	public void InitGachaItemObserver()
	{
		if (GachaItemObserver != null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)16, "[GachaItemObserver]重复初始化", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			GachaItemObserver = SpawnSkeletalObserverHandle(EUiModelUseWay.WeaponInWeaponView);
		}
	}

	public SkeletalObserverHandle GetGachaItemObserver()
	{
		SkeletalObserverHandle gachaItemObserver = GachaItemObserver;
		if (gachaItemObserver == null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)16, "[GachaItemObserver]未初始化", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return gachaItemObserver;
	}

	public void DestroyGachaItemObserver()
	{
		if (GachaItemObserver != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(GachaItemObserver);
			GachaItemObserver = null;
		}
	}

	public void InitDreamLinkRoleSkeletalHandle()
	{
		if (DreamLinkRoleSkeletalHandle != null)
		{
			Log.Instance.Warn((ELogModule)252, (ELogAuthor)35, "[DreamLinkRoleSkeletalHandle]重复初始化", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			DreamLinkRoleSkeletalHandle = SpawnSkeletalObserverHandle(EUiModelUseWay.RoleInDreamLinkView);
		}
	}

	public SkeletalObserverHandle GetDreamLinkRoleSkeletalHandle()
	{
		if (DreamLinkRoleSkeletalHandle == null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)35, "[DreamLinkRoleSkeletalHandle]未初始化", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return DreamLinkRoleSkeletalHandle;
	}

	public bool HasDreamLinkRoleSkeletalHandle()
	{
		return DreamLinkRoleSkeletalHandle != null;
	}

	public void DestroyDreamLinkRoleSkeletalHandle()
	{
		if (DreamLinkRoleSkeletalHandle != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(DreamLinkRoleSkeletalHandle);
			DreamLinkRoleSkeletalHandle = null;
		}
	}

	public SkeletalObserverHandle InitDreamLinkWeaponSkeletalHandle()
	{
		SkeletalObserverHandle skeletalObserverHandle = SpawnSkeletalObserverHandle(EUiModelUseWay.WeaponInDreamLinkView);
		DreamLinkWeaponSkeletalHandleStack.Add(skeletalObserverHandle);
		return skeletalObserverHandle;
	}

	public bool HasDreamLinkWeaponSkeletalHandle()
	{
		return DreamLinkWeaponSkeletalHandleStack.Count > 0;
	}

	public void DestroyAllDreamLinkWeaponSkeletalHandle()
	{
		foreach (SkeletalObserverHandle item in DreamLinkWeaponSkeletalHandleStack)
		{
			SkeletalObserverManager.DestroySkeletalObserver(item);
		}
		DreamLinkWeaponSkeletalHandleStack.Clear();
	}

	public void CreateHandBookVision(UClass csClass)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		BP_KposeBase_C bP_KposeBase_C = ActorSystem.Instance.Spawn<BP_KposeBase_C>(csClass.ClassStackOnlyPtr, new FTransformDouble(), (AActor)null);
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("MonsterCase").Value, (ECollectActorType)1);
		TArray<UActorComponent> val = ((bP_KposeBase_C != null) ? ((AActor)bP_KposeBase_C).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass())) : null);
		if (val != null)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				val.Get(i).SetTickableWhenPaused(true);
			}
		}
		TArray<UActorComponent> val2 = ((bP_KposeBase_C != null) ? ((AActor)bP_KposeBase_C).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass())) : null);
		if (val2 != null)
		{
			for (int j = 0; j < val2.Num(); j++)
			{
				val2.Get(j).SetTickableWhenPaused(true);
			}
		}
		FVectorDouble val3 = actorWithTag.D_K2_GetActorLocation();
		FRotator val4 = actorWithTag.K2_GetActorRotation();
		((AActor)bP_KposeBase_C).D_K2_SetActorLocationAndRotation(val3, val4, false, ref WorldGlobal.SweepHitResult, false);
		if (HandBookVision != null)
		{
			DestroyHandBookVision();
		}
		HandBookVision = bP_KposeBase_C;
		HideHandBookVision();
	}

	public BP_KposeBase_C? GetHandBookVision()
	{
		return HandBookVision;
	}

	public void ShowHandBookVision()
	{
		SetHandBookVisionVisible(visible: true);
	}

	public void HideHandBookVision()
	{
		SetHandBookVisionVisible(visible: false);
	}

	private void SetHandBookVisionVisible(bool visible)
	{
		if (HandBookVision != null)
		{
			if (visible)
			{
				SetActorAndComponentTickEnabled((AActor)(object)HandBookVision, enabled: true);
				((AActor)HandBookVision).SetActorHiddenInGame(false);
			}
			else
			{
				((AActor)HandBookVision).SetActorHiddenInGame(true);
				SetActorAndComponentTickEnabled((AActor)(object)HandBookVision, enabled: false);
			}
		}
	}

	private static void SetActorAndComponentTickEnabled(AActor actor, bool enabled)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		actor.SetActorTickEnabled(enabled);
		TArray<UActorComponent> val = actor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UActorComponent.StaticClass()));
		for (int i = 0; i < val.Num(); i++)
		{
			val.Get(i).SetComponentTickEnabled(enabled);
		}
	}

	public AActor? GetHandBookCaseActor()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("MonsterCase").Value, (ECollectActorType)1);
	}

	public void DestroyHandBookVision()
	{
		if (HandBookVision != null)
		{
			HandBookVision.PlayEnd();
			ActorSystem.Instance.Put("UiSceneManager.DestroyHandBookVision", (AActor)(object)HandBookVision, (TClearFunction)null);
			HandBookVision = null;
		}
	}

	public void InitVisionSkeletalHandle()
	{
		if (VisionSkeletalHandle != null)
		{
			Log.Instance.Warn((ELogModule)61, (ELogAuthor)16, "[VisionSkeletalHandle]重复初始化", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			VisionSkeletalHandle = SpawnSkeletalObserverHandle(EUiModelUseWay.VisionInRoleView);
		}
	}

	public bool HasVisionSkeletalHandle()
	{
		return VisionSkeletalHandle != null;
	}

	public SkeletalObserverHandle? GetVisionSkeletalHandle()
	{
		SkeletalObserverHandle visionSkeletalHandle = VisionSkeletalHandle;
		if (visionSkeletalHandle == null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)16, "[VisionSkeletalHandle]未初始化", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return visionSkeletalHandle;
	}

	public void DestroyVisionSkeletalHandle()
	{
		if (VisionSkeletalHandle != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(VisionSkeletalHandle);
			VisionSkeletalHandle = null;
		}
	}

	public void InitAbyssDangoObserver()
	{
		if (AbyssDangoObserver != null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)28, "[AbyssDangoObserver]重复初始化", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			AbyssDangoObserver = SpawnSkeletalObserverHandle(EUiModelUseWay.AbyssDango);
		}
	}

	public SkeletalObserverHandle? GetAbyssDangoObserver()
	{
		SkeletalObserverHandle abyssDangoObserver = AbyssDangoObserver;
		if (abyssDangoObserver == null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)28, "[AbyssDangoObserver]未初始化", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return abyssDangoObserver;
	}

	public void DestroyAbyssDangoObserver()
	{
		if (AbyssDangoObserver != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(AbyssDangoObserver);
			AbyssDangoObserver = null;
		}
	}

	public void InitLordSkeletalHandle()
	{
		if (LordSkeletalHandle != null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)44, "[LordSkeletalHandle]重复初始化", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			LordSkeletalHandle = SpawnSkeletalObserverHandle(EUiModelUseWay.VisionInLordGymView);
		}
	}

	public bool HasLordSkeletalHandle()
	{
		return LordSkeletalHandle != null;
	}

	public SkeletalObserverHandle? GetLordSkeletalHandle()
	{
		SkeletalObserverHandle lordSkeletalHandle = LordSkeletalHandle;
		if (lordSkeletalHandle == null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)44, "[LordSkeletalHandle]未初始化", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return lordSkeletalHandle;
	}

	public void DestroyLordSkeletalHandle()
	{
		if (LordSkeletalHandle != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(LordSkeletalHandle);
			LordSkeletalHandle = null;
		}
	}

	public void InitAdamSmasherSkeletalHandle()
	{
		if (AdamSmasherSkeletalHandle != null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)100, "[AdamSmasherSkeletalHandle]重复初始化", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			AdamSmasherSkeletalHandle = SpawnSkeletalObserverHandle(EUiModelUseWay.AdamSmasher);
		}
	}

	public bool HasAdamSmasherSkeletalHandle()
	{
		return AdamSmasherSkeletalHandle != null;
	}

	public SkeletalObserverHandle? GetAdamSmasherSkeletalHandle()
	{
		SkeletalObserverHandle adamSmasherSkeletalHandle = AdamSmasherSkeletalHandle;
		if (adamSmasherSkeletalHandle == null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)100, "[AdamSmasherSkeletalHandle]未初始化", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return adamSmasherSkeletalHandle;
	}

	public void DestroyAdamSmasherSkeletalHandle()
	{
		if (AdamSmasherSkeletalHandle != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(AdamSmasherSkeletalHandle);
			AdamSmasherSkeletalHandle = null;
		}
	}

	public TsUiSceneDangoActor InitDangoActor(EUiModelUseWay useWay)
	{
		return UiSceneDangoActorManager.CreateUiSceneDangoActor(useWay);
	}

	public void DestroyDangoActor(TsUiSceneDangoActor dango)
	{
		UiSceneDangoActorManager.DestroyUiSceneDangoActor(dango.GetActorIndex());
	}

	public TsUiSceneDangoActor? RayTraceDangoActor(FVector viewportPosition)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return null;
		}
		FVector val = new FVector();
		FVector val2 = new FVector();
		ScreenPosition.Set(viewportPosition.X, viewportPosition.Y);
		if (!UGameplayStatics.DeprojectScreenToWorld((APlayerController)(object)characterController, ref ScreenPosition, ref val, ref val2))
		{
			return null;
		}
		FVector val3 = val;
		FVector val4 = val2;
		Vector locationOffset = LocationOffset;
		FVector val5 = ((AController)characterController).GetViewTarget().K2_GetActorLocation();
		FVectorDouble val6 = FVectorDouble.op_Implicit(ref val5);
		locationOffset.DeepCopy(ref val6);
		CameraController.Instance.MainModel.CameraLocation.Subtraction(LocationOffset, LocationOffset);
		Vector commonStartLocation = TraceElementModel.Instance.CommonStartLocation;
		val6 = FVectorDouble.op_Implicit(ref val3);
		commonStartLocation.DeepCopy(ref val6);
		commonStartLocation.Addition(LocationOffset, commonStartLocation);
		Vector commonEndLocation = TraceElementModel.Instance.CommonEndLocation;
		val5 = (ref val4) * 5000f;
		val3 = (ref val3) + (ref val5);
		val6 = FVectorDouble.op_Implicit(ref val3);
		commonEndLocation.DeepCopy(ref val6);
		commonEndLocation.Addition(LocationOffset, commonEndLocation);
		UTraceLineElement lineTrace = TraceElementModel.Instance.GetLineTrace();
		((UTraceBaseElement)lineTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)lineTrace).ActorsToIgnore.Empty(true);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)commonStartLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)commonEndLocation);
		if (!TraceElementCommon.Instance.LineTrace(lineTrace, "RayTraceDangoActor"))
		{
			((UTraceBaseElement)lineTrace).ClearCacheData(false);
			return null;
		}
		if (((UTraceBaseElement)lineTrace).HitResult.Actors.Get(0).Get() is TsUiSceneDangoActor result)
		{
			return result;
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CLoadDangoActorList_003Ed__115))]
	public UniTask<List<TsUiSceneDangoActor>> LoadDangoActorList(List<IRacingBetsDangoActorData> dangoOddsList, Action<TsUiSceneDangoActor> createCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDangoActorList_003Ed__115 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<TsUiSceneDangoActor>>.Create();
		obj._003C_003E4__this = this;
		obj.dangoOddsList = dangoOddsList;
		obj.createCallback = createCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDangoActorList_003Ed__115>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InitGliderSkeletalHandle()
	{
		if (GliderSkeletalHandle != null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)44, "[GliderSkeletalHandle]重复初始化", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			GliderSkeletalHandle = SpawnSkeletalObserverHandle(EUiModelUseWay.GliderInSkinView);
		}
	}

	public bool HasGliderSkeletalHandle()
	{
		return GliderSkeletalHandle != null;
	}

	public SkeletalObserverHandle GetGliderSkeletalHandle()
	{
		SkeletalObserverHandle gliderSkeletalHandle = GliderSkeletalHandle;
		if (gliderSkeletalHandle == null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)44, "[GliderSkeletalHandle]未初始化", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return gliderSkeletalHandle;
	}

	public void DestroyGliderSkeletalHandle()
	{
		if (GliderSkeletalHandle != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(GliderSkeletalHandle);
			GliderSkeletalHandle = null;
		}
	}

	public void InitSpecialItemSummonSkeletalHandle()
	{
		if (SpecialItemSummonSkeletalHandle != null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)44, "[SpecialItemSummonSkeletalHandle]重复初始化", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			SpecialItemSummonSkeletalHandle = SpawnSkeletalObserverHandle(EUiModelUseWay.SpecialItemSummonInSkinView);
		}
	}

	public bool HasSpecialItemSummonSkeletalHandle()
	{
		return SpecialItemSummonSkeletalHandle != null;
	}

	public SkeletalObserverHandle? GetSpecialItemSummonSkeletalHandle()
	{
		SkeletalObserverHandle specialItemSummonSkeletalHandle = SpecialItemSummonSkeletalHandle;
		if (specialItemSummonSkeletalHandle == null)
		{
			Log.Instance.Warn((ELogModule)126, (ELogAuthor)44, "[SpecialItemSummonSkeletalHandle]未初始化", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return specialItemSummonSkeletalHandle;
	}

	public void DestroySpecialItemSummonSkeletalHandle()
	{
		if (SpecialItemSummonSkeletalHandle != null)
		{
			SkeletalObserverManager.DestroySkeletalObserver(SpecialItemSummonSkeletalHandle);
			SpecialItemSummonSkeletalHandle = null;
		}
	}

	public bool InitMotorSkeletalHandle(ref SkeletalObserverHandle? handle, EUiModelUseWay useWay = EUiModelUseWay.MotorInMotorView)
	{
		return InitVehicleSkeletalHandle(ref handle, useWay);
	}

	public bool InitMechaSkeletalHandle(ref SkeletalObserverHandle? handle, EUiModelUseWay useWay = EUiModelUseWay.MechaInMechaView)
	{
		return InitVehicleSkeletalHandle(ref handle, useWay);
	}

	private SkeletalObserverHandle? InitVehicleSkeletalHandle(EUiModelUseWay useWay)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		SkeletalObserverHandle skeletalObserverHandle = null;
		foreach (SkeletalObserverHandle item in VehicleModelStack)
		{
			UiModelBase? model = item.Model;
			if (model != null && model.UseWay == useWay)
			{
				skeletalObserverHandle = item;
				break;
			}
		}
		if (skeletalObserverHandle == null)
		{
			skeletalObserverHandle = SpawnSkeletalObserverHandle(useWay);
		}
		if (skeletalObserverHandle?.Model == null)
		{
			if (skeletalObserverHandle != null)
			{
				SkeletalObserverManager.DestroySkeletalObserver(skeletalObserverHandle);
			}
			return null;
		}
		if (VehicleModelStack.Peek() != skeletalObserverHandle)
		{
			AActor? obj = VehicleModelStack.Peek()?.Model?.CheckGetComponent<UiModelActorComponent>()?.Actor;
			if (obj != null)
			{
				obj.D_K2_SetActorLocation(FVectorDouble.ZeroVector, false, ref WorldGlobal.SweepHitResult, false);
			}
			VehicleModelStack.Delete(skeletalObserverHandle);
			VehicleModelStack.Push(skeletalObserverHandle);
		}
		skeletalObserverHandle.ReferenceCount++;
		return skeletalObserverHandle;
	}

	private bool InitVehicleSkeletalHandle(ref SkeletalObserverHandle? handle, EUiModelUseWay useWay)
	{
		SkeletalObserverHandle skeletalObserverHandle = InitVehicleSkeletalHandle(useWay);
		if (skeletalObserverHandle == null)
		{
			return false;
		}
		DestroyVehicleSkeletalHandle(handle);
		handle = skeletalObserverHandle;
		return true;
	}

	public void DestroyMotorSkeletalHandle(SkeletalObserverHandle? handle)
	{
		DestroyVehicleSkeletalHandle(handle);
	}

	public void DestroyMechaSkeletalHandle(SkeletalObserverHandle? handle)
	{
		DestroyVehicleSkeletalHandle(handle);
	}

	private void DestroyVehicleSkeletalHandle(SkeletalObserverHandle? handle)
	{
		if (handle == null || handle.ReferenceCount <= 0)
		{
			return;
		}
		bool flag = false;
		foreach (SkeletalObserverHandle item in VehicleModelStack)
		{
			if (item == handle)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			handle.ReferenceCount--;
			if (handle.ReferenceCount == 0)
			{
				VehicleModelStack.Delete(handle);
				SkeletalObserverManager.DestroySkeletalObserver(handle);
			}
		}
	}

	private void ClearVehicleModels()
	{
		while (!VehicleModelStack.Empty)
		{
			SkeletalObserverManager.DestroySkeletalObserver(VehicleModelStack.Pop());
		}
	}

	public void AddUiShowRoomShowActor(AActor? actor, bool includeFromChildActors)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicFName = FNameUtil.GetDynamicFName("BP_UIShowRoom");
		BP_UIShowRoom_C bP_UIShowRoom_C = ((!dynamicFName.HasValue) ? null : (UKuroCollectActorComponent.GetActorWithTag(dynamicFName.Value, (ECollectActorType)1) as BP_UIShowRoom_C));
		if (bP_UIShowRoom_C == null)
		{
			Log.Instance.Error((ELogModule)126, (ELogAuthor)10, "当前场景找不到反射地板蓝图类BP_UIShowRoom", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			bP_UIShowRoom_C.AddShowActor(ref actor, includeFromChildActors);
		}
	}

	public void SetUiShowRoomFloorReflection(bool enable)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicFName = FNameUtil.GetDynamicFName("BP_UIShowRoom");
		BP_UIShowRoom_C bP_UIShowRoom_C = ((!dynamicFName.HasValue) ? null : (UKuroCollectActorComponent.GetActorWithTag(dynamicFName.Value, (ECollectActorType)1) as BP_UIShowRoom_C));
		if (bP_UIShowRoom_C == null)
		{
			Log.Instance.Error((ELogModule)126, (ELogAuthor)108, "当前场景找不到反射地板蓝图类BP_UIShowRoom", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UPlanarReflectionComponent planarReflection = bP_UIShowRoom_C.PlanarReflection;
		UStaticMeshComponent floorMesh = bP_UIShowRoom_C.FloorMesh;
		if (planarReflection != null && floorMesh != null)
		{
			if (enable)
			{
				((USceneCaptureComponent)planarReflection).ClearHiddenComponents();
			}
			else
			{
				((USceneCaptureComponent)planarReflection).HideComponent((UPrimitiveComponent)(object)floorMesh);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadScene_003Ed__138))]
	public UniTask LoadScene(string sceneId, Action callBack)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadScene_003Ed__138 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sceneId = sceneId;
		obj.callBack = callBack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadScene_003Ed__138>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExitScene_003Ed__139))]
	public UniTask ExitScene()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExitScene_003Ed__139 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitScene_003Ed__139>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RecordAndLandscapeValue()
	{
		LastHideLandscapeValue = UKismetSystemLibrary.GetConsoleVariableIntValue("r.Kuro.HideLandscape");
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.HideLandscape 0", (APlayerController)null);
	}

	private void ResetLandscapeValue()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Kuro.HideLandscape {LastHideLandscapeValue}", (APlayerController)null);
	}

	private void SetEnterSceneCamera()
	{
		if (GlobalData.World != null)
		{
			CameraController.Instance.ExitCameraMode(ECustomCameraMode.Widget, 0f, (EViewTargetBlendFunction)2);
			CameraController.Instance.EnterCameraMode(ECustomCameraMode.Widget, 0f, (EViewTargetBlendFunction)2);
		}
	}

	public void SetUiStartSequenceFrame(int startSequenceFrame)
	{
		if (StartSequenceFrame == 0)
		{
			StartSequenceFrame = startSequenceFrame;
		}
	}

	public void SetUiEndSequenceFrame(int endSequenceFrame)
	{
		if (EndSequenceFrame == 0)
		{
			EndSequenceFrame = endSequenceFrame;
		}
	}

	public void ClearUiSequenceFrame()
	{
		StartSequenceFrame = 0;
		EndSequenceFrame = 0;
	}

	public int GetUiStartSequenceFrame()
	{
		return StartSequenceFrame;
	}

	public int GetUiEndSequenceFrame()
	{
		return EndSequenceFrame;
	}

	public void HideObserver(SkeletalObserverHandle observer, string effectId)
	{
		if (observer != null)
		{
			UiModelBase model = observer.Model;
			if (UiModelUtil.Instance.SetVisible(model, visible: false))
			{
				UiModelUtil.Instance.PlayEffectOnRoot(model, effectId);
			}
		}
	}

	public void HideObserverWithCallback(SkeletalObserverHandle observer, string effectId, Action<SkeletalObserverHandle> callback)
	{
		if (observer == null)
		{
			return;
		}
		UiModelBase model = observer.Model;
		if (UiModelUtil.Instance.SetVisible(model, visible: false))
		{
			UiModelUtil.Instance.PlayEffectOnRootWithCallback(model, effectId, (int _) =>
			{
				callback(observer);
			});
		}
	}

	public AActor? GetActorByTag(string tag)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicFName = FNameUtil.GetDynamicFName(tag);
		if (!dynamicFName.HasValue)
		{
			return null;
		}
		return UKuroCollectActorComponent.GetActorWithTag(dynamicFName.Value, (ECollectActorType)1);
	}

	public void Clear()
	{
		ClearVehicleModels();
		SkeletalObserverManager.ClearAllSkeletalObserver();
		UiSceneRoleActorManager.Instance.ClearAllUiSceneRoleActor();
		UiSceneDangoActorManager.ClearAllUiSceneDangoActor();
		DangoAbyssActorManager.ClearAllDangoSkeletalObserverHandle();
		DestroyGachaItemObserver();
		DestroyHandBookObserver();
		DestroyHandBookVision();
		DestroyPhantomObserver();
		DestroyAllRoleSystemRoleActor();
		DestroyAllRoleFormationActor();
		DestroyAllWeaponObserver();
		DestroyAllWeaponScabbardObserver();
		DestroyHuluObserver();
		LastScreenPercentage = null;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiSceneManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiSceneManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public UiSceneManager()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
	}
}

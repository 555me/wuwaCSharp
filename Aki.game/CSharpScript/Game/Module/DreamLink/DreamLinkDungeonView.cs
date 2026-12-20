using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkDungeonView(UiViewInfo info) : UiTickViewBase(info)
{
	private class EDreamLinkDungeonViewDefine
	{
		public const int CaptionItem = 0;

		public const int SpriteProgress = 1;

		public const int PanelLayout = 2;

		public const int PanelRole = 3;

		public const int BtnPre = 4;

		public const int BtnNext = 5;

		public const int BtnEnter = 6;

		public const int BtnReward = 7;

		public const int CatProgress = 8;

		public const int PermanentReward = 9;

		public const int RewardLayout = 10;

		public const int RewardLayoutItem = 11;

		public const int BtnMask = 12;

		public const int TrailEffect = 13;

		public const int BurstEffect = 14;

		public const int TxtDungeonName = 15;

		public const int DungeonDonePanel = 16;

		public const int CausticPanel = 17;

		public const int LeftBtnRedDot = 18;

		public const int RightBtnRedDot = 19;
	}

	private enum EEnvironmentState
	{
		DreamLinkDungeon,
		Door
	}

	private enum EDreamLinkEnterButtonState
	{
		Blue,
		Red
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkDungeonView _003C_003E4__this;

		private Awaiter<(bool, bool, bool, bool, bool)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkDungeonView dreamLinkDungeonView = _003C_003E4__this;
			try
			{
				Awaiter<(bool, bool, bool, bool, bool)> val;
				if (num != 0)
				{
					DreamLinkDungeonView dreamLinkDungeonView2 = _003C_003E4__this;
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<UMaterialInterface>("/Game/Aki/Render/Shaders/PostProcess/WaterWave/M_WaterWave.M_WaterWave", (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
					{
						//IL_0018: Unknown result type (might be due to invalid IL or missing references)
						//IL_001e: Unknown result type (might be due to invalid IL or missing references)
						if (material != null)
						{
							dreamLinkDungeonView2.PostProcessMaterialDynamicInstance = UKismetMaterialLibrary.CreateDynamicMaterialInstance((UObject)(object)dreamLinkDungeonView2.RootActor, material, default(FName), (EMIDCreationFlags)0);
							dreamLinkDungeonView2.PostProcessHandleId = UKuroRenderingRuntimeBPPluginBPLibrary.AddPostprocessMaterial((UObject)(object)dreamLinkDungeonView2.RootActor, (UMaterialInterface)(object)dreamLinkDungeonView2.PostProcessMaterialDynamicInstance, 1f, true);
							customPromise.SetResult(true);
						}
					}), 100, dreamLinkDungeonView.MemoryTag);
					CustomPromise<bool> shakePromise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<ULevelSequence>("/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_UIMap_Roguelike_loop.Ani_UIMap_Roguelike_loop", (Action<ULevelSequence, string>)((ULevelSequence? levelSequenceObject, string _) =>
					{
						//IL_0012: Unknown result type (might be due to invalid IL or missing references)
						//IL_001e: Expected Obj, but got Unknown
						//IL_001f: Unknown result type (might be due to invalid IL or missing references)
						//IL_0025: Expected Obj, but got Unknown
						if (ObjectUtils.IsValid((UObject)(object)levelSequenceObject))
						{
							ALevelSequenceActor val2 = null;
							ULevelSequencePlayer.CreateLevelSequencePlayer((UObject)(object)GlobalData.World, levelSequenceObject, new FMovieSceneSequencePlaybackSettings(), ref val2);
							FMovieSceneSequencePlaybackSettings val3 = new FMovieSceneSequencePlaybackSettings();
							val3.bAutoPlay = false;
							val2.PlaybackSettings = val3;
							((AActor)val2).SetTickableWhenPaused(true);
							val2.SetSequence(levelSequenceObject);
							UKuroSequenceRuntimeFunctionLibrary.SetSequenceInUiScene((UMovieSceneSequence)(object)levelSequenceObject, true);
							dreamLinkDungeonView2.ShakeSequenceActor = val2;
							shakePromise.SetResult(true);
						}
					}), 100, dreamLinkDungeonView.MemoryTag);
					CustomPromise<bool> lockPromise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<ULevelSequence>("/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_UIMap_Roguelike_l.Ani_UIMap_Roguelike_l", (Action<ULevelSequence, string>)((ULevelSequence? levelSequenceObject, string _) =>
					{
						//IL_0018: Unknown result type (might be due to invalid IL or missing references)
						//IL_0024: Expected Obj, but got Unknown
						//IL_0025: Unknown result type (might be due to invalid IL or missing references)
						//IL_002b: Expected Obj, but got Unknown
						if (ObjectUtils.IsValid((UObject)(object)levelSequenceObject))
						{
							UKuroSequencePerformanceManager.OpenKuroPerformanceMode(levelSequenceObject);
							ALevelSequenceActor val2 = null;
							ULevelSequencePlayer.CreateLevelSequencePlayer((UObject)(object)GlobalData.World, levelSequenceObject, new FMovieSceneSequencePlaybackSettings(), ref val2);
							FMovieSceneSequencePlaybackSettings val3 = new FMovieSceneSequencePlaybackSettings();
							val3.bAutoPlay = false;
							val3.bPauseAtEnd = true;
							val2.PlaybackSettings = val3;
							((AActor)val2).SetTickableWhenPaused(true);
							val2.SetSequence(levelSequenceObject);
							UKuroSequenceRuntimeFunctionLibrary.SetSequenceInUiScene((UMovieSceneSequence)(object)levelSequenceObject, true);
							dreamLinkDungeonView2.LockSequenceActor = val2;
							lockPromise.SetResult(true);
						}
					}), 100, dreamLinkDungeonView.MemoryTag);
					CustomPromise<bool> unlockPromise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadAsync<ULevelSequence>("/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_UIMap_Roguelike_CamA.Ani_UIMap_Roguelike_CamA", (Action<ULevelSequence, string>)((ULevelSequence? levelSequenceObject, string _) =>
					{
						//IL_0018: Unknown result type (might be due to invalid IL or missing references)
						//IL_0024: Expected Obj, but got Unknown
						//IL_0025: Unknown result type (might be due to invalid IL or missing references)
						//IL_002b: Expected Obj, but got Unknown
						if (ObjectUtils.IsValid((UObject)(object)levelSequenceObject))
						{
							UKuroSequencePerformanceManager.OpenKuroPerformanceMode(levelSequenceObject);
							ALevelSequenceActor val2 = null;
							ULevelSequencePlayer.CreateLevelSequencePlayer((UObject)(object)GlobalData.World, levelSequenceObject, new FMovieSceneSequencePlaybackSettings(), ref val2);
							FMovieSceneSequencePlaybackSettings val3 = new FMovieSceneSequencePlaybackSettings();
							val3.bAutoPlay = false;
							val3.bPauseAtEnd = true;
							val2.PlaybackSettings = val3;
							((AActor)val2).SetTickableWhenPaused(true);
							val2.SetSequence(levelSequenceObject);
							UKuroSequenceRuntimeFunctionLibrary.SetSequenceInUiScene((UMovieSceneSequence)(object)levelSequenceObject, true);
							dreamLinkDungeonView2.UnlockSequenceActor = val2;
							unlockPromise.SetResult(true);
						}
					}), 100, dreamLinkDungeonView.MemoryTag);
					CustomPromise<bool> materialPromise = new CustomPromise<bool>();
					string effectPath = EffectUtil.GetEffectPath("DreamLinkLockMaterialController");
					ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(effectPath, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? material, string _) =>
					{
						if (material != null)
						{
							materialPromise.SetResult(true);
						}
					}), 100, dreamLinkDungeonView.MemoryTag);
					val = UniTask.WhenAll<bool, bool, bool, bool, bool>(lockPromise.Promise, materialPromise.Promise, unlockPromise.Promise, customPromise.Promise, shakePromise.Promise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, bool, bool, bool, bool)>, _003COnBeforeShowAsyncImplementImplement_003Ed__46>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkDungeonView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkDungeonView CS_0024_003C_003E8__locals31 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025e;
				}
				DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
				if (currentActivityData != null)
				{
					CS_0024_003C_003E8__locals31.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)CS_0024_003C_003E8__locals31.GetHorizontalLayout(10), () => new CommonItemSmallItemGrid());
					CS_0024_003C_003E8__locals31.EnterButtonLevelSequencePlayer = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)CS_0024_003C_003E8__locals31.GetButton(6)).RootUIComp));
					CS_0024_003C_003E8__locals31.CatProgressItem = new DreamLinkCatProgressItem();
					UniTask val2 = CS_0024_003C_003E8__locals31.CatProgressItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(8)).GetOwner());
					CS_0024_003C_003E8__locals31.AddChild(CS_0024_003C_003E8__locals31.CatProgressItem);
					CS_0024_003C_003E8__locals31.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals31.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals31.CloseMe();
					});
					CS_0024_003C_003E8__locals31.CaptionItem.SetHelpCallBack(() =>
					{
						HelpController.Instance.OpenHelpById(135);
					});
					UniTask val3 = CS_0024_003C_003E8__locals31.CaptionItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(0)).GetOwner());
					CS_0024_003C_003E8__locals31.AddChild(CS_0024_003C_003E8__locals31.CaptionItem);
					CS_0024_003C_003E8__locals31.DreamLinkDungeonRolePanel = new DreamLinkRoleInstancePanel();
					CS_0024_003C_003E8__locals31.OriginCameraActor = CameraModel.Instance.MainModel.CurrentCameraActor;
					UniTask val4 = CS_0024_003C_003E8__locals31.DreamLinkDungeonRolePanel.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(3)).GetOwner());
					CS_0024_003C_003E8__locals31.AddChild(CS_0024_003C_003E8__locals31.DreamLinkDungeonRolePanel);
					CS_0024_003C_003E8__locals31.RewardItem = new DreamLinkScoreRewardItem(currentActivityData);
					UniTask val5 = CS_0024_003C_003E8__locals31.RewardItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(9)).GetOwner());
					CS_0024_003C_003E8__locals31.AddChild(CS_0024_003C_003E8__locals31.RewardItem);
					if (!UiSceneManager.Instance.HasDreamLinkRoleSkeletalHandle())
					{
						UiSceneManager.Instance.InitDreamLinkRoleSkeletalHandle();
					}
					CS_0024_003C_003E8__locals31.RoleHandle = UiSceneManager.Instance.GetDreamLinkRoleSkeletalHandle();
					UniTask val6 = UniTask.WhenAll(new UniTask[4] { val5, val4, val3, val2 });
					val = val6.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_025e;
				}
				Log.Instance.Error((ELogModule)252, (ELogAuthor)35, "DreamLinkDungeonView.OnBeforeStartAsync data is null", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_025e:
				val.GetResult();
				CS_0024_003C_003E8__locals31.InitDefaultSelectIndex();
				CS_0024_003C_003E8__locals31.LoopStartFrame.FrameNumber.Value = 10;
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
	private struct _003CPlayBlackScreen_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string reason;

		public Action callback;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = BlackScreenController.Instance.AddBlackScreenAsync("Start", reason);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBlackScreen_003Ed__64>(ref val2, ref this);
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
				callback();
				BlackScreenController.Instance.RemoveBlackScreen("Close", reason);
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
	private struct _003CPlayDoorSequence_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkDungeonView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkDungeonView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals4.PlayBlackScreen(() =>
					{
						CameraController.Instance.SetViewTarget(CS_0024_003C_003E8__locals4.DoorCameraActor, "DreamLinkDungeonView.PlayDoorSequence", 0f, (EViewTargetBlendFunction)0);
					}, "DreamLinkDungeonView.PlayDoorSequence");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDoorSequence_003Ed__63>(ref val2, ref this);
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
				DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
				if (currentActivityData != null)
				{
					RogueWhiteCat activityConfig = currentActivityData.GetActivityConfig();
					if (InstanceDungeonEntranceModel.Instance.CheckInstanceFinished(activityConfig.FirstWhiteCatDungeonId))
					{
						CS_0024_003C_003E8__locals4.PlaySceneLevelSequence("/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_Door_close.Ani_Door_close", isPauseOnEnd: true, isRestoreState: true);
					}
					else
					{
						CS_0024_003C_003E8__locals4.PlaySceneLevelSequence("/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_Door.Ani_Door", isPauseOnEnd: true, isRestoreState: true);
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

	private const int PER_PAGE_COUNT = 3;

	private const int MAX_PAGE_COUNT = 2;

	private const string DOOR_OPEN_SEQUENCE_PATH = "/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_Door.Ani_Door";

	private const string DOOR_CLOSE_SEQUENCE_PATH = "/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_Door_close.Ani_Door_close";

	private const string RED_WEATHER_SEQUENCE_PATH = "/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_UIMap_Roguelike_rad.Ani_UIMap_Roguelike_rad";

	private const string BLUE_WEATHER_SEQUENCE_PATH = "/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_UIMap_Roguelike.Ani_UIMap_Roguelike";

	private const string SELECT_WAVE_EFFECT_PATH = "/Game/Aki/Render/Shaders/PostProcess/WaterWave/M_WaterWave.M_WaterWave";

	private const string SHAKE_CAMERA_SEQUENCE = "/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_UIMap_Roguelike_loop.Ani_UIMap_Roguelike_loop";

	private const string SWITCH_SEQUENCE = "/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_UIMap_Roguelike_l.Ani_UIMap_Roguelike_l";

	private const string UNLICK_SEQUNECE = "/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_UIMap_Roguelike_CamA.Ani_UIMap_Roguelike_CamA";

	private const int DREAMLINK_DUNGEON_HELP_ID = 135;

	private PopupCaptionItem? CaptionItem;

	private SkeletalObserverHandle? RoleHandle;

	private DreamLinkRoleInstancePanel? DreamLinkDungeonRolePanel;

	private ULevelSequencePlayer? ShowSequencePlayer;

	private ALevelSequenceActor? ShowSequenceActor;

	private ALevelSequenceActor? ShakeSequenceActor;

	private ALevelSequenceActor? LockSequenceActor;

	private ALevelSequenceActor? UnlockSequenceActor;

	private int SelectInstIndex;

	private int CurrentPageIndex;

	private AActor? OriginCameraActor;

	private AActor? DoorCameraActor;

	private UMaterialInstanceDynamic? PostProcessMaterialDynamicInstance;

	private int PostProcessHandleId;

	private EEnvironmentState? CurrentEnvironmentState;

	private SkeletalObserverHandle[] ItemModelHandleList = new SkeletalObserverHandle[0];

	private AActor? SequenceCameraActor;

	private DreamLinkScoreRewardItem? RewardItem;

	private DreamLinkCatProgressItem? CatProgressItem;

	private LevelSequencePlayer? EnterButtonLevelSequencePlayer;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private bool FirstIn = true;

	private Nullable EffectStartPosition;

	private Nullable EffectEndPosition;

	private ULTweener? MoveTweener;

	private EDreamLinkEnterButtonState? CurrentEnterButtonState;

	private readonly FFrameTime LoopStartFrame = new FFrameTime();

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUINiagara));
		num2++;
		span[num2] = (14, typeof(UUINiagara));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnBtnPre));
		num++;
		span2[num] = (5, new Action(OnBtnNext));
		num++;
		span2[num] = (6, new Action(OnBtnEnter));
		num++;
		span2[num] = (7, new Action<EToggleState>(OnBtnReward));
		num++;
		span2[num] = (12, new Action(OnBtnMask));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnSelectRoleDreamDungeon, (Delegate)new Action<int>(OnSelectRoleDungeon));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSelectRoleDreamDungeon, (Delegate)new Action<int>(OnSelectRoleDungeon));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__45))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__46))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		ShakeSequenceActor.bOverrideInstanceData = true;
		UObject defaultInstanceData = ShakeSequenceActor.DefaultInstanceData;
		UDefaultLevelSequenceInstanceData val = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("KuroUiSceneRoot").Value, (ECollectActorType)1);
		LockSequenceActor.bOverrideInstanceData = true;
		UObject defaultInstanceData2 = LockSequenceActor.DefaultInstanceData;
		UDefaultLevelSequenceInstanceData val2 = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData2 is UDefaultLevelSequenceInstanceData) ? defaultInstanceData2 : null);
		UnlockSequenceActor.bOverrideInstanceData = true;
		UObject defaultInstanceData3 = UnlockSequenceActor.DefaultInstanceData;
		UObject obj = ((defaultInstanceData3 is UDefaultLevelSequenceInstanceData) ? defaultInstanceData3 : null);
		FTransform transformOrigin = (val.TransformOrigin = (val2.TransformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(actorWithTag.D_GetTransform())));
		((UDefaultLevelSequenceInstanceData)obj).TransformOrigin = transformOrigin;
		SequenceCameraActor = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("SequenceCamera").Value, (ECollectActorType)1);
		DoorCameraActor = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("DoorCamera").Value, (ECollectActorType)1);
		RefreshView();
		RefreshEnvironment(isForce: true);
		RefreshRoleList();
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		RogueRoleInstData? roleInstDataByIndex = currentActivityData.GetRoleInstDataByIndex(SelectInstIndex);
		if (roleInstDataByIndex != null && roleInstDataByIndex.IsFinish)
		{
			ALevelSequenceActor? unlockSequenceActor = UnlockSequenceActor;
			if (unlockSequenceActor != null)
			{
				ULevelSequencePlayer sequencePlayer = unlockSequenceActor.SequencePlayer;
				if (sequencePlayer != null)
				{
					((UMovieSceneSequencePlayer)sequencePlayer).Play();
				}
			}
			if (!FirstIn)
			{
				ALevelSequenceActor? unlockSequenceActor2 = UnlockSequenceActor;
				if (unlockSequenceActor2 != null)
				{
					ULevelSequencePlayer sequencePlayer2 = unlockSequenceActor2.SequencePlayer;
					if (sequencePlayer2 != null)
					{
						((UMovieSceneSequencePlayer)sequencePlayer2).JumpToFrame(((UMovieSceneSequencePlayer)UnlockSequenceActor.SequencePlayer).GetEndTime().Time);
					}
				}
			}
		}
		else
		{
			ALevelSequenceActor? lockSequenceActor = LockSequenceActor;
			if (lockSequenceActor != null)
			{
				ULevelSequencePlayer sequencePlayer3 = lockSequenceActor.SequencePlayer;
				if (sequencePlayer3 != null)
				{
					((UMovieSceneSequencePlayer)sequencePlayer3).Play();
				}
			}
			if (!FirstIn)
			{
				ALevelSequenceActor? lockSequenceActor2 = LockSequenceActor;
				if (lockSequenceActor2 != null)
				{
					ULevelSequencePlayer sequencePlayer4 = lockSequenceActor2.SequencePlayer;
					if (sequencePlayer4 != null)
					{
						((UMovieSceneSequencePlayer)sequencePlayer4).JumpToFrame(((UMovieSceneSequencePlayer)LockSequenceActor.SequencePlayer).GetEndTime().Time);
					}
				}
			}
		}
		FirstIn = false;
	}

	protected override void OnAfterShow()
	{
		InitProgressAnim();
	}

	protected override void OnAfterHide()
	{
		if (ShowSequencePlayer != null && ((UnrealObject)ShowSequencePlayer).IsValid())
		{
			((UMovieSceneSequencePlayer)ShowSequencePlayer).Stop();
			ShowSequencePlayer = null;
		}
		if (MoveTweener != null && ((UnrealObject)MoveTweener).IsValid())
		{
			MoveTweener.Kill(false);
			MoveTweener = null;
		}
		if (LockSequenceActor != null && ((UnrealObject)LockSequenceActor).IsValid())
		{
			((UMovieSceneSequencePlayer)LockSequenceActor.SequencePlayer).Stop();
			((AActor)LockSequenceActor).K2_DestroyActor();
			LockSequenceActor = null;
		}
		if (ShakeSequenceActor != null && ((UnrealObject)ShakeSequenceActor).IsValid())
		{
			((UMovieSceneSequencePlayer)ShakeSequenceActor.SequencePlayer).Stop();
			((AActor)ShakeSequenceActor).K2_DestroyActor();
			ShakeSequenceActor = null;
		}
		if (ShowSequenceActor != null && ((UnrealObject)ShowSequenceActor).IsValid())
		{
			((AActor)ShowSequenceActor).K2_DestroyActor();
			ShowSequenceActor = null;
		}
		ClearWaveEffect();
		UKuroRenderingRuntimeBPPluginBPLibrary.RemovePostprocessMaterial((UObject)(object)RootActor, PostProcessHandleId);
		PostProcessMaterialDynamicInstance = null;
		CameraController.Instance.SetViewTarget(OriginCameraActor, "DreamLinkDungeonView.OnBeforeDestroy", 0f, (EViewTargetBlendFunction)0);
	}

	protected override void OnBeforeDestroy()
	{
		UiModelActorComponent uiModelActorComponent = RoleHandle?.Model?.CheckGetComponent<UiModelActorComponent>();
		if (uiModelActorComponent != null && uiModelActorComponent.MainMeshComponent != null && ((UnrealObject)uiModelActorComponent.MainMeshComponent).IsValid())
		{
			((USkinnedMeshComponent)uiModelActorComponent.MainMeshComponent).ForcedLodModel = 0;
		}
		SkeletalObserverHandle[] itemModelHandleList = ItemModelHandleList;
		for (int i = 0; i < itemModelHandleList.Length; i++)
		{
			UiModelActorComponent uiModelActorComponent2 = itemModelHandleList[i].Model?.CheckGetComponent<UiModelActorComponent>();
			if (uiModelActorComponent2 != null && uiModelActorComponent2.MainMeshComponent != null && ((UnrealObject)uiModelActorComponent2.MainMeshComponent).IsValid())
			{
				((USkinnedMeshComponent)uiModelActorComponent2.MainMeshComponent).ForcedLodModel = 0;
			}
		}
		UiSceneManager.Instance.DestroyDreamLinkRoleSkeletalHandle();
		RoleHandle = null;
		ItemModelHandleList = new SkeletalObserverHandle[0];
		UiSceneManager.Instance.DestroyAllDreamLinkWeaponSkeletalHandle();
		CameraController.Instance.SetViewTarget(OriginCameraActor, "DreamLinkDungeonView.OnBeforeDestroy", 0f, (EViewTargetBlendFunction)0);
		UKuroSequencePerformanceManager.CloseKuroPerformanceMode();
	}

	protected void LoadModel(int roleId, string animationPath, int dungeonId)
	{
		UiRoleDataComponent uiRoleDataComponent = RoleHandle.Model?.CheckGetComponent<UiRoleDataComponent>();
		if (uiRoleDataComponent != null && uiRoleDataComponent.RoleConfigId == roleId)
		{
			return;
		}
		SkeletalObserverHandle[] itemModelHandleList = ItemModelHandleList;
		for (int i = 0; i < itemModelHandleList.Length; i++)
		{
			(itemModelHandleList[i].Model?.CheckGetComponent<UiModelDataComponent>())?.SetVisible(visible: false);
		}
		ResourceSystem.Instance.LoadAsync<UAnimationAsset>(animationPath, (Action<UAnimationAsset, string>)((UAnimationAsset? asset, string _) =>
		{
			if (asset != null && (uiRoleDataComponent == null || uiRoleDataComponent.RoleConfigId != roleId))
			{
				(RoleHandle.Model?.CheckGetComponent<UiRoleLoadComponent>())?.LoadModelByRoleConfigId(roleId, -1, waitMeshStreaming: true, () =>
				{
					(RoleHandle.Model?.CheckGetComponent<UiModelAnimationComponent>())?.PlayAnimation(asset);
					UiModelActorComponent uiModelActorComponent = RoleHandle.Model?.CheckGetComponent<UiModelActorComponent>();
					if (uiModelActorComponent != null)
					{
						uiModelActorComponent.SetTransformByTag("RoleCase");
						if (uiModelActorComponent.MainMeshComponent != null && ((UnrealObject)uiModelActorComponent.MainMeshComponent).IsValid())
						{
							((USkinnedMeshComponent)uiModelActorComponent.MainMeshComponent).ForcedLodModel = 1;
						}
					}
					UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = RoleHandle.Model?.CheckGetComponent<UiModelRenderingMaterialComponent>();
					string effectPath = EffectUtil.GetEffectPath("ChangeRoleMaterialController");
					PD_CharacterControllerData_C loadedAsset = ResourceSystem.Instance.GetLoadedAsset<PD_CharacterControllerData_C>(effectPath);
					if (uiModelRenderingMaterialComponent != null && loadedAsset != null)
					{
						uiModelRenderingMaterialComponent.AddRenderingMaterialByData(loadedAsset);
					}
					UiModelUtil.Instance.PlayEffectOnRoot(RoleHandle.Model, "ChangeRoleEffect");
					DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
					if (currentActivityData != null)
					{
						if (!currentActivityData.GetRoleInstDataByIndex(SelectInstIndex).IsFinish)
						{
							string effectPath2 = EffectUtil.GetEffectPath("DreamLinkLockMaterialController");
							PD_CharacterControllerData_C loadedAsset2 = ResourceSystem.Instance.GetLoadedAsset<PD_CharacterControllerData_C>(effectPath2);
							if (uiModelRenderingMaterialComponent != null && loadedAsset2 != null)
							{
								uiModelRenderingMaterialComponent.AddRenderingMaterialByData(loadedAsset2);
							}
						}
						LoadItemModel(dungeonId);
					}
				});
			}
		}), 100, MemoryTag);
	}

	protected void RefreshView()
	{
		RefreshPreNextButton();
		RefreshDoorState();
		RefreshEnterButton();
		RefreshReward();
	}

	protected void RefreshReward()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		RogueRoleInstData currentSelectInst = currentActivityData.GetRoleInstDataByIndex(SelectInstIndex);
		if (currentSelectInst == null)
		{
			return;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(currentSelectInst.InstId);
		if (!config.HasValue)
		{
			return;
		}
		ExchangeRewardConfig instance = ExchangeRewardConfig.Instance;
		InstanceDungeon value = config.Value;
		List<TItem> exchangeRewardPreviewRewardList = instance.GetExchangeRewardPreviewRewardList(value.FirstRewardId);
		RewardLayout?.RefreshByData(exchangeRewardPreviewRewardList, () =>
		{
			foreach (CommonItemSmallItemGrid item in RewardLayout?.GetLayoutItemMap().Values)
			{
				item.SetReceivedVisible(currentSelectInst.IsFinish);
			}
		});
	}

	protected void RefreshEnterButton()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		EDreamLinkEnterButtonState eDreamLinkEnterButtonState = ((currentActivityData.GetInstStage() != EDreamLinkStage.First) ? EDreamLinkEnterButtonState.Red : EDreamLinkEnterButtonState.Blue);
		if (CurrentEnterButtonState != eDreamLinkEnterButtonState)
		{
			if (eDreamLinkEnterButtonState == EDreamLinkEnterButtonState.Blue)
			{
				CurrentEnterButtonState = EDreamLinkEnterButtonState.Blue;
				EnterButtonLevelSequencePlayer?.PlayLevelSequenceByName("Blue");
			}
			else
			{
				CurrentEnterButtonState = EDreamLinkEnterButtonState.Red;
				EnterButtonLevelSequencePlayer?.PlayLevelSequenceByName("Red");
			}
		}
		if (CurrentEnvironmentState == EEnvironmentState.Door)
		{
			UUIButtonComponent? button = GetButton(6);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!currentActivityData.IsDreamLinkFunctionUnlock(8));
			}
			GetItem(16).SetUIActive(false);
			GetText(15).SetText("", true);
			return;
		}
		RogueRoleInstData roleInstDataByIndex = currentActivityData.GetRoleInstDataByIndex(SelectInstIndex);
		if (roleInstDataByIndex == null)
		{
			return;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(roleInstDataByIndex.InstId);
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(15);
			InstanceDungeon value = config.Value;
			instance.SetLocalTextNew(text, value.MapName);
			UUIButtonComponent? button2 = GetButton(6);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!roleInstDataByIndex.IsFinish);
			}
			GetItem(16).SetUIActive(false);
			GetItem(18).SetUIActive(currentActivityData.CheckDungeonRedDotStateByPage(CurrentPageIndex - 1, 3));
			GetItem(19).SetUIActive(currentActivityData.CheckDungeonRedDotStateByPage(CurrentPageIndex + 1, 3));
		}
	}

	protected void RefreshEnvironment(bool isForce = false)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentEnvironmentState == EEnvironmentState.DreamLinkDungeon && !isForce)
		{
			RefreshRoleList();
			return;
		}
		DreamLinkData dreamLinkData = DreamLinkController.Instance.GetCurrentActivityData();
		if (dreamLinkData != null && CurrentPageIndex < 2)
		{
			bool flag = CurrentEnvironmentState == EEnvironmentState.Door;
			CurrentEnvironmentState = EEnvironmentState.DreamLinkDungeon;
			if (flag)
			{
				PlayBlackScreen(playEnvironmentSequence, "DreamLinkDungeonView.RefreshEnvironment");
			}
			else
			{
				playEnvironmentSequence();
			}
		}
		void playEnvironmentSequence()
		{
			if (ShowSequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)ShowSequencePlayer).Stop();
				ShowSequencePlayer = null;
			}
			if (dreamLinkData.GetFinishInstCount() >= 3)
			{
				PlaySceneLevelSequence("/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_UIMap_Roguelike_rad.Ani_UIMap_Roguelike_rad");
			}
			else
			{
				PlaySceneLevelSequence("/Game/Aki/Map/UISceneLevel/UI_Scene/LevelSequence/Ani_UIMap_Roguelike.Ani_UIMap_Roguelike");
			}
			RefreshRoleList();
			UUIItem? item = GetItem(17);
			if (item != null)
			{
				item.SetAlpha(1f);
			}
			CameraController.Instance.SetViewTarget(SequenceCameraActor, "DreamLinkDungeonView.RefreshEnvironment", 0f, (EViewTargetBlendFunction)0);
		}
	}

	protected void RefreshPreNextButton()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(CurrentPageIndex > 0);
		}
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (CurrentPageIndex == 1)
		{
			UUIButtonComponent? button2 = GetButton(5);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(currentActivityData.IsAllInstFinished());
			}
			return;
		}
		int finishInstCount = currentActivityData.GetFinishInstCount();
		int lastUnlockInst = currentActivityData.GetLastUnlockInst();
		UUIButtonComponent? button3 = GetButton(5);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive((CurrentPageIndex + 1) * 3 <= finishInstCount && CurrentPageIndex * 3 <= lastUnlockInst && CurrentPageIndex < 2);
		}
	}

	protected void RefreshRoleList(bool isInit = true)
	{
		if (CurrentEnvironmentState == EEnvironmentState.Door)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		List<RogueRoleInstData> instListByPages = currentActivityData.GetInstListByPages(CurrentPageIndex, 3);
		if (instListByPages.Count > 0)
		{
			DreamLinkDungeonRolePanel.Refresh(instListByPages.ToArray(), isInit ? (SelectInstIndex % 3) : 0);
			PlaySelectWaveEffect();
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
	}

	protected void RefreshDoorState()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentPageIndex >= 2 && DreamLinkController.Instance.GetCurrentActivityData() != null)
		{
			UUIItem? item = GetItem(17);
			if (item != null)
			{
				item.SetAlpha(0f);
			}
			RefreshRoleList();
			CurrentEnvironmentState = EEnvironmentState.Door;
			ClearWaveEffect();
			PlayDoorSequence();
		}
	}

	protected void InitDefaultSelectIndex()
	{
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (currentActivityData != null)
		{
			int num = ((currentActivityData.DungeonProgressRecord == currentActivityData.GetCurrentCatProgress()) ? currentActivityData.GetLastUnlockInst() : currentActivityData.GetLastFinishInst());
			CurrentPageIndex = num / 3;
			SelectInstIndex = num;
			if (CurrentPageIndex >= 2)
			{
				CurrentEnvironmentState = EEnvironmentState.Door;
			}
			else
			{
				CurrentEnvironmentState = EEnvironmentState.DreamLinkDungeon;
				SelectInstIndex = num;
			}
			if (CurrentPageIndex >= 2)
			{
				CurrentEnvironmentState = EEnvironmentState.Door;
			}
			else
			{
				CurrentEnvironmentState = EEnvironmentState.DreamLinkDungeon;
			}
		}
	}

	protected void InitProgressAnim()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null || currentActivityData.DungeonProgressRecord == currentActivityData.GetCurrentCatProgress())
		{
			return;
		}
		int index = currentActivityData.GetLastFinishInst() % 3;
		UUIItem item = GetItem(8);
		EffectStartPosition = DreamLinkDungeonRolePanel.GetLocationByIndex(index);
		FHitResult val = new FHitResult();
		((USceneComponent)GetUiNiagara(13)).D_K2_SetWorldLocation(EffectStartPosition.Value, false, ref val, false);
		FTransformDouble val2 = ((USceneComponent)item).D_GetRelativeTransform();
		FVectorDouble location = val2.GetLocation();
		FVectorDouble val3 = new FVectorDouble((double)(item.Width / 2f), (double)((0f - item.Height) / 2f), 0.0);
		EffectEndPosition = (ref location) + (ref val3);
		UUINiagara? uiNiagara = GetUiNiagara(13);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(true);
		}
		FVector val4 = UKismetMathLibrary.Conv_VectorDoubleToVector(EffectEndPosition.Value);
		MoveTweener = ULTweenBPLibrary.LocalPositionTo((USceneComponent)(object)GetUiNiagara(13), val4, 1f, 0f, (LTweenEase)4);
		ULTweener? moveTweener = MoveTweener;
		if (moveTweener == null)
		{
			return;
		}
		moveTweener.OnCompleteCallBack.Bind((Action)(() =>
		{
			UUINiagara? uiNiagara2 = GetUiNiagara(13);
			if (uiNiagara2 != null)
			{
				((UUIItem)uiNiagara2).SetUIActive(false);
			}
			UUINiagara? uiNiagara3 = GetUiNiagara(14);
			if (uiNiagara3 != null)
			{
				((UUIItem)uiNiagara3).SetUIActive(true);
			}
			CatProgressItem?.PlayAddProgressAnim();
		}));
	}

	protected void LoadItemModel(int dungeonId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = DreamLinkConfig.Instance.GetDreamLinkRoleDungeonConfig(dungeonId);
		if (!roleConfig.HasValue)
		{
			return;
		}
		int num = 0;
		DreamLinkRoleDungeon value = roleConfig.Value;
		foreach (KeyValuePair<string, string> item in value.WeaponShowConfig())
		{
			string value2 = item.Value;
			string modelId = item.Key;
			if (ItemModelHandleList.Length <= num)
			{
				SkeletalObserverHandle[] array = new SkeletalObserverHandle[ItemModelHandleList.Length + 1];
				ItemModelHandleList.CopyTo(array, 0);
				array[ItemModelHandleList.Length] = UiSceneManager.Instance.InitDreamLinkWeaponSkeletalHandle();
				ItemModelHandleList = array;
			}
			SkeletalObserverHandle handle = ItemModelHandleList[num];
			num++;
			ResourceSystem.Instance.LoadAsync<UAnimationAsset>(value2, (Action<UAnimationAsset, string>)((UAnimationAsset? asset, string _) =>
			{
				if (asset != null)
				{
					(handle.Model?.CheckGetComponent<UiModelLoadComponent>())?.LoadModelByModelId(int.Parse(modelId), waitMeshStreaming: true, () =>
					{
						//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
						//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
						//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
						//IL_0102: Unknown result type (might be due to invalid IL or missing references)
						//IL_011b: Unknown result type (might be due to invalid IL or missing references)
						(handle.Model?.CheckGetComponent<UiModelAnimationComponent>())?.PlayAnimation(asset);
						UiModelActorComponent uiModelActorComponent = handle.Model?.CheckGetComponent<UiModelActorComponent>();
						UiModelActorComponent uiModelActorComponent2 = RoleHandle?.Model?.CheckGetComponent<UiModelActorComponent>();
						if (uiModelActorComponent?.MainMeshComponent != null && ((UnrealObject)uiModelActorComponent.MainMeshComponent).IsValid())
						{
							((USkinnedMeshComponent)uiModelActorComponent.MainMeshComponent).ForcedLodModel = 1;
						}
						if (uiModelActorComponent != null && uiModelActorComponent2 != null)
						{
							DreamLinkRoleDungeon value3 = roleConfig.Value;
							if (value3.WeaponShowCase().ContainsKey(modelId))
							{
								AActor? actor = uiModelActorComponent.Actor;
								if (actor != null)
								{
									USkeletalMeshComponent? mainMeshComponent = uiModelActorComponent2.MainMeshComponent;
									value3 = roleConfig.Value;
									actor.K2_AttachToComponent((USceneComponent)(object)mainMeshComponent, new FName(value3.WeaponShowCase()[modelId]), (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
								}
								FHitResult val = null;
								AActor? actor2 = uiModelActorComponent.Actor;
								if (actor2 != null)
								{
									actor2.K2_SetActorRelativeTransform(ref MathUtils.Instance.DefaultTransform, false, ref val, false);
								}
							}
							else
							{
								uiModelActorComponent.SetTransformByTag("RoleCase");
							}
						}
						(handle.Model?.CheckGetComponent<UiModelDataComponent>())?.SetVisible(visible: true);
						UiModelUtil.Instance.PlayEffectOnRoot(handle.Model, "ChangeRoleEffect");
						DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
						if (currentActivityData != null)
						{
							UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = handle.Model?.CheckGetComponent<UiModelRenderingMaterialComponent>();
							if (!currentActivityData.GetRoleInstDataByIndex(SelectInstIndex).IsFinish)
							{
								string effectPath = EffectUtil.GetEffectPath("DreamLinkLockMaterialController");
								PD_CharacterControllerData_C loadedAsset = ResourceSystem.Instance.GetLoadedAsset<PD_CharacterControllerData_C>(effectPath);
								if (uiModelRenderingMaterialComponent != null && loadedAsset != null)
								{
									uiModelRenderingMaterialComponent.AddRenderingMaterialByData(loadedAsset);
								}
							}
						}
					});
				}
			}), 100, MemoryTag);
		}
	}

	protected void OnSelectRoleDungeon(int dungeonId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentEnvironmentState == EEnvironmentState.Door)
		{
			return;
		}
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		SelectInstIndex = currentActivityData.GetRoleInstDataIndex(dungeonId);
		Nullable dreamLinkRoleDungeonConfig = DreamLinkConfig.Instance.GetDreamLinkRoleDungeonConfig(dungeonId);
		DreamLinkRoleDungeon value = dreamLinkRoleDungeonConfig.Value;
		int roleId = value.RoleId;
		value = dreamLinkRoleDungeonConfig.Value;
		LoadModel(roleId, value.AnimationPath, dungeonId);
		PlaySelectWaveEffect();
		RefreshReward();
		RefreshEnterButton();
		RogueRoleInstData? roleInstDataByIndex = currentActivityData.GetRoleInstDataByIndex(SelectInstIndex);
		if (roleInstDataByIndex == null || !roleInstDataByIndex.IsFinish)
		{
			ALevelSequenceActor? unlockSequenceActor = UnlockSequenceActor;
			if (unlockSequenceActor != null)
			{
				ULevelSequencePlayer sequencePlayer = unlockSequenceActor.SequencePlayer;
				if (sequencePlayer != null)
				{
					((UMovieSceneSequencePlayer)sequencePlayer).Stop();
				}
			}
			ALevelSequenceActor? lockSequenceActor = LockSequenceActor;
			if (lockSequenceActor != null)
			{
				ULevelSequencePlayer sequencePlayer2 = lockSequenceActor.SequencePlayer;
				if (sequencePlayer2 != null)
				{
					((UMovieSceneSequencePlayer)sequencePlayer2).Play();
				}
			}
			return;
		}
		ALevelSequenceActor? lockSequenceActor2 = LockSequenceActor;
		if (lockSequenceActor2 != null)
		{
			ULevelSequencePlayer sequencePlayer3 = lockSequenceActor2.SequencePlayer;
			if (sequencePlayer3 != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer3).Stop();
			}
		}
		ALevelSequenceActor? unlockSequenceActor2 = UnlockSequenceActor;
		if (unlockSequenceActor2 != null)
		{
			ULevelSequencePlayer sequencePlayer4 = unlockSequenceActor2.SequencePlayer;
			if (sequencePlayer4 != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer4).Play();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayDoorSequence_003Ed__63))]
	protected UniTask PlayDoorSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDoorSequence_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDoorSequence_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayBlackScreen_003Ed__64))]
	protected UniTask PlayBlackScreen(Action callback, string reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBlackScreen_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.callback = callback;
		obj.reason = reason;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBlackScreen_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void PlaySceneLevelSequence(string levelSequencePath, bool isPauseOnEnd = false, bool isRestoreState = false, bool isOffset = true)
	{
		if (ShowSequencePlayer != null)
		{
			((UMovieSceneSequencePlayer)ShowSequencePlayer).Stop();
			ShowSequencePlayer = null;
		}
		ResourceSystem.Instance.LoadAsync<ULevelSequence>(levelSequencePath, (Action<ULevelSequence, string>)((ULevelSequence? levelSequenceObject, string _) =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected Obj, but got Unknown
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			if (ObjectUtils.IsValid((UObject)(object)levelSequenceObject))
			{
				UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroSceneInteractionActorSystem.StaticClass()));
				UWorldSubsystem obj = ((subsystem is UKuroSceneInteractionActorSystem) ? subsystem : null);
				ALevelSequenceActor val = null;
				ULevelSequencePlayer.CreateLevelSequencePlayer((UObject)(object)GlobalData.World, levelSequenceObject, new FMovieSceneSequencePlaybackSettings(), ref val);
				FMovieSceneSequencePlaybackSettings val2 = new FMovieSceneSequencePlaybackSettings();
				val2.bRestoreState = isRestoreState;
				val2.bPauseAtEnd = isPauseOnEnd;
				val.PlaybackSettings = val2;
				((AActor)val).SetTickableWhenPaused(true);
				val.SetSequence(levelSequenceObject);
				((UKuroSceneInteractionActorSystem)obj).SetSequenceWithTargetLevelActor(val, levelSequenceObject, DoorCameraActor);
				UKuroSequenceRuntimeFunctionLibrary.SetSequenceInUiScene((UMovieSceneSequence)(object)levelSequenceObject, true);
				ALevelSequenceActor? shakeSequenceActor = ShakeSequenceActor;
				if (shakeSequenceActor != null)
				{
					ULevelSequencePlayer sequencePlayer = shakeSequenceActor.SequencePlayer;
					if (sequencePlayer != null)
					{
						((UMovieSceneSequencePlayer)sequencePlayer).PlayLooping(-1);
					}
				}
				ULevelSequencePlayer sequencePlayer2 = val.SequencePlayer;
				if (sequencePlayer2 != null)
				{
					((UMovieSceneSequencePlayer)sequencePlayer2).Play();
				}
				if (isOffset)
				{
					val.bOverrideInstanceData = true;
					UObject defaultInstanceData = val.DefaultInstanceData;
					UObject obj2 = ((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
					FTransform transformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("KuroUiSceneRoot").Value, (ECollectActorType)1).D_GetTransform());
					((UDefaultLevelSequenceInstanceData)obj2).TransformOrigin = transformOrigin;
				}
				ShowSequencePlayer = val.SequencePlayer;
				ShowSequenceActor = val;
			}
		}), 100, MemoryTag);
	}

	public void PlaySelectWaveEffect()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		Nullable screenPositionByIndex = DreamLinkDungeonRolePanel.GetScreenPositionByIndex(SelectInstIndex % 3);
		if (screenPositionByIndex.HasValue)
		{
			TsCharacterController? characterController = Global.CharacterController;
			int num = 0;
			int num2 = 0;
			((APlayerController)characterController).GetViewportSize(ref num, ref num2);
			Vector2D val = Vector2D.Create((double)num, (double)num2);
			FVector2D val2 = UKismetMathLibrary.Divide_Vector2DVector2D(screenPositionByIndex.Value, val.ToUeVector2D(false));
			UMaterialInstanceDynamic? postProcessMaterialDynamicInstance = PostProcessMaterialDynamicInstance;
			if (postProcessMaterialDynamicInstance != null)
			{
				postProcessMaterialDynamicInstance.SetScalarParameterValue(FNameUtil.GetDynamicFName("Center1X").Value, val2.X);
			}
			UMaterialInstanceDynamic? postProcessMaterialDynamicInstance2 = PostProcessMaterialDynamicInstance;
			if (postProcessMaterialDynamicInstance2 != null)
			{
				postProcessMaterialDynamicInstance2.SetScalarParameterValue(FNameUtil.GetDynamicFName("Center1Y").Value, val2.Y);
			}
			UMaterialInstanceDynamic? postProcessMaterialDynamicInstance3 = PostProcessMaterialDynamicInstance;
			if (postProcessMaterialDynamicInstance3 != null)
			{
				postProcessMaterialDynamicInstance3.SetScalarParameterValue(FNameUtil.GetDynamicFName("CommonStrength").Value, 0.05f);
			}
		}
	}

	public void ClearWaveEffect()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		UMaterialInstanceDynamic? postProcessMaterialDynamicInstance = PostProcessMaterialDynamicInstance;
		if (postProcessMaterialDynamicInstance != null)
		{
			postProcessMaterialDynamicInstance.SetScalarParameterValue(FNameUtil.GetDynamicFName("CommonStrength").Value, 0f);
		}
		UMaterialInstanceDynamic? postProcessMaterialDynamicInstance2 = PostProcessMaterialDynamicInstance;
		if (postProcessMaterialDynamicInstance2 != null)
		{
			postProcessMaterialDynamicInstance2.SetScalarParameterValue(FNameUtil.GetDynamicFName("ClickStrength").Value, 0f);
		}
	}

	private void OnBtnMask()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(7);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, true, false, false);
		}
	}

	private void OnBtnReward(EToggleState _)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(7);
		bool flag = extendToggle != null && (int)extendToggle.GetToggleState() == 1;
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			RefreshReward();
		}
		UUIButtonComponent? button = GetButton(12);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
	}

	private void OnBtnPre()
	{
		CurrentPageIndex--;
		CurrentPageIndex = Math.Max(0, CurrentPageIndex);
		SelectInstIndex = CurrentPageIndex * 3;
		RefreshView();
		RefreshEnvironment();
	}

	private void OnBtnNext()
	{
		CurrentPageIndex++;
		CurrentPageIndex = Math.Min(2, CurrentPageIndex);
		SelectInstIndex = CurrentPageIndex * 3;
		RefreshView();
		RefreshEnvironment();
	}

	private void OnBtnEnter()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		if (CurrentEnvironmentState == EEnvironmentState.Door)
		{
			RogueWhiteCat activityConfig = currentActivityData.GetActivityConfig();
			if (!currentActivityData.IsDreamLinkFunctionUnlock(3))
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, activityConfig.FirstWhiteCatQuestId);
			}
			return;
		}
		RogueRoleInstData roleInstDataByIndex = currentActivityData.GetRoleInstDataByIndex(SelectInstIndex);
		if (roleInstDataByIndex != null)
		{
			if (!roleInstDataByIndex.IsUnlock)
			{
				ScrollingTipsController.Instance.ShowTipsById("DreamLinkDungeonUnlockTips");
				return;
			}
			if (roleInstDataByIndex.IsFinish)
			{
				ScrollingTipsController.Instance.ShowTipsById("DreamLinkDungeonFinishedTips");
				return;
			}
			UiViewSequence?.PlaySequencePurely("FadeOut", blockClick: true);
			DreamLinkController.Instance.RoguelikeRoleInstStartRequest(SelectInstIndex);
		}
	}
}

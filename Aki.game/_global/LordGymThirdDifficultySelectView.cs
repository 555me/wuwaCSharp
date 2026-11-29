using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LordGymThirdDifficultySelectView : LordGymDifficultySelectView
{
	private class EComponent
	{
		public const int BackBtn = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHandlePostLoadSceneAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isSceneLoad;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_006b;
				}
				if (isSceneLoad)
				{
					UniTask val2 = LordGymModel.Instance.EnterLordGymThirdBossScene(isStart: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePostLoadSceneAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_006b;
				}
				goto end_IL_0007;
				IL_006b:
				val.GetResult();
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
	private struct _003COnHandlePreReleaseSceneAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isSceneRelease;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (isSceneRelease)
					{
						LordGymModel.Instance.ExitLordGymThirdBossScene();
						LordGymModel.Instance.DestroyLordGymThirdBossSequenceActor();
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePreReleaseSceneAsync_003Ed__12>(ref val, ref this);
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

	private const int CLICK_CHALLENGE_BUTTON_CD = 500;

	protected InstanceDungeonEntranceFlowLordGym? Flow;

	private LevelSequencePlayer? LevelSequencePlayer;

	private double NextCanClickButtonTime;

	protected int LastHideLandscapeValue;

	public LordGymThirdDifficultySelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override LordGymDifficultyItem CreateItem()
	{
		return new LordGymThirdLevelItem
		{
			OnToggleClick = OnLordDifficultyToggleClick,
			CanExecuteChangeCallBack = CanLordDifficultyToggleChange
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		CaptionItem?.SetHomeBtnShowState(state: true);
		((FScriptDelegate)GetButton(14).OnClickCallBack).Unbind();
		GetButton(14).OnClickCallBack.Bind((Action)OnClickClose);
		AddHomeBtnExitDungeonCallback();
		ILordGymDifficultySelectViewParam obj = OpenParam as ILordGymDifficultySelectViewParam;
		if (obj != null && obj.IsPlaySpecialSequence)
		{
			UiViewSequence.StartSequenceName = "StartZ";
			AudioSystem.Instance.PostEvent("play_ui_daoguan_3_1_efx_boss");
		}
		else
		{
			UiViewSequence.StartSequenceName = "Start01";
		}
	}

	protected override void OnStartChallenge()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		if (NextCanClickButtonTime > serverTimeStamp)
		{
			return;
		}
		NextCanClickButtonTime = serverTimeStamp + 500.0;
		int selectedGridIndex = LordDifficultyScrollView.GetSelectedGridIndex();
		int entryChallengeId = LordList[selectedGridIndex];
		LordGymModel.Instance.EntryChallengeId = entryChallengeId;
		Nullable config = ConfigLordGymEntranceSetById.GetConfig(LordEntranceSetId, true);
		if (config.HasValue)
		{
			InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
			LordGymEntranceSet value = config.Value;
			instance.InstanceId = value.DungeonId;
			if (LordGymController.Instance.IsInLordGymDungeon())
			{
				InstanceDungeonEntranceController.Instance.RestartEntranceFlow();
			}
			InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
		}
	}

	public override void RefreshDetail()
	{
		base.RefreshDetail();
		if (LevelSequencePlayer?.GetCurrentSequence() == "Switch")
		{
			LevelSequencePlayer.ReplaySequenceByKey("Switch");
		}
		else
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
		}
	}

	[AsyncStateMachine(typeof(_003COnHandlePostLoadSceneAsync_003Ed__11))]
	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePostLoadSceneAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.isSceneLoad = isSceneLoad;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePostLoadSceneAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHandlePreReleaseSceneAsync_003Ed__12))]
	protected override UniTask OnHandlePreReleaseSceneAsync(bool isSceneRelease)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePreReleaseSceneAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.isSceneRelease = isSceneRelease;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePreReleaseSceneAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandleLoadScene()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UiSceneManager.Instance.InitLordSkeletalHandle();
		LordGymController.Instance.CreateLordModelByEntranceId();
		LordGymController.Instance.LoadLordModelByEntranceId(LordEntranceId, autoPlayMaterialAnimation: true, playBossAudio: true);
	}

	private void AddHomeBtnExitDungeonCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__14_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__14_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__14_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	private void OnClickClose()
	{
		LordGymLordEntranceSelectViewParam param = new LordGymLordEntranceSelectViewParam
		{
			EntranceSetId = LordEntranceSetId,
			IsPlaySpecialSequence = false,
			NeedBlackScreenAnim = true
		};
		ALevelSequenceActor lordGymThirdBossSequenceActor = LordGymModel.Instance.GetLordGymThirdBossSequenceActor();
		if (lordGymThirdBossSequenceActor != null)
		{
			ULevelSequencePlayer sequencePlayer = lordGymThirdBossSequenceActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).PlayReverse();
			}
		}
		UiManager.Instance.OpenView(EUiViewName.LordGymThirdBossSelectView, param, (bool _, int _) =>
		{
			UiManager.Instance.CloseView(EUiViewName.LordGymThirdDifficultySelectView);
		});
	}
}

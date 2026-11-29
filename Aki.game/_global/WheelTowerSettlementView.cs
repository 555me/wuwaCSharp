using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Scene.NewGacha.BP;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerSettlementView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSettlementView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSettlementView CS_0024_003C_003E8__locals47 = _003C_003E4__this;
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
						goto IL_03ff;
					}
					Log.Instance.Info((ELogModule)315, (ELogAuthor)59, "WheelTowerSettlement Stop Current Skill", default(ReadOnlySpan<(string, object)>));
					List<EntityHandle>.Enumerator enumerator = SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							WorldEntity? entity = enumerator.Current.Entity;
							if (entity != null)
							{
								((Entity)entity).GetComponent<CharacterSkillComponent>()?.StopAllSkills("WheelTowerSettlementStop");
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (CameraController.Instance.IsSequenceCameraInCinematic())
					{
						SequenceCamera? sequenceCamera = CameraController.Instance.MainModel.SequenceCamera;
						((sequenceCamera != null) ? ((Entity)sequenceCamera).GetComponent<SequenceCameraPlayerComponent>() : null)?.StopSequence();
					}
					CS_0024_003C_003E8__locals47.DataInternal = CS_0024_003C_003E8__locals47.OpenParam as IWheelTowerSettlementViewData;
					CS_0024_003C_003E8__locals47.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals47.ModeTitleItem = new WheelTowerModeSettlementTitleItem();
					CS_0024_003C_003E8__locals47.RoundPanel = new WheelTowerSettlementRoundPanel();
					CS_0024_003C_003E8__locals47.ScorePanel = new WheelTowerSettlementScorePanel();
					CS_0024_003C_003E8__locals47.BossResultPanel = new WheelTowerSettlementBossResultPanel();
					CS_0024_003C_003E8__locals47.ShareBtnItem = new ShareBtnItem();
					UUIVerticalLayout? verticalLayout = CS_0024_003C_003E8__locals47.GetVerticalLayout(6);
					Func<WheelTowerSettlementRoleItem> gridProxyCreateFunction = () => new WheelTowerSettlementRoleItem();
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(7)).GetOwner();
					CS_0024_003C_003E8__locals47.RoleLayout = new GenericLayout<WheelTowerSettlementRoleItem, RoleDataWithBranch>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					CS_0024_003C_003E8__locals47.ReBattleBtnItem = new ButtonItem();
					CS_0024_003C_003E8__locals47.BackBtnItem = new ButtonItem();
					CS_0024_003C_003E8__locals47.ContinueBtnItem = new ButtonItem();
					val2 = UniTask.WhenAll(new UniTask[9]
					{
						CS_0024_003C_003E8__locals47.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals47.ModeTitleItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals47.RoundPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals47.ScorePanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals47.BossResultPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(4)).GetOwner()),
						CS_0024_003C_003E8__locals47.ReBattleBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(8)).GetOwner()),
						CS_0024_003C_003E8__locals47.BackBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(9)).GetOwner()),
						CS_0024_003C_003E8__locals47.ContinueBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(10)).GetOwner()),
						CS_0024_003C_003E8__locals47.ShareBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals47.GetItem(12)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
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
				CS_0024_003C_003E8__locals47.ReBattleBtnItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals47.OnBtnReBattleClick();
				});
				CS_0024_003C_003E8__locals47.BackBtnItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals47.OnBtnBackClick();
				});
				CS_0024_003C_003E8__locals47.ContinueBtnItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals47.OnBtnContinueClick();
				});
				if (CS_0024_003C_003E8__locals47.DataInternal != null && CS_0024_003C_003E8__locals47.DataInternal.RoleList.Count > 0)
				{
					CS_0024_003C_003E8__locals47.SequenceRoleId = RoleConfig.Instance.GetBaseRoleId(CS_0024_003C_003E8__locals47.DataInternal.RoleList[0].RoleId);
					val2 = CS_0024_003C_003E8__locals47.GachaSequence.PreLoadLevelSequence(CS_0024_003C_003E8__locals47.SequenceRoleId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_03ff;
				}
				goto IL_0406;
				IL_03ff:
				val.GetResult();
				goto IL_0406;
				IL_0406:
				CS_0024_003C_003E8__locals47.BindTween();
				CS_0024_003C_003E8__locals47.UpdateSettlementInfo();
				CS_0024_003C_003E8__locals47.UpdateShareBtnItem();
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

	private PopupCaptionItem? CaptionItem;

	private WheelTowerModeSettlementTitleItem? ModeTitleItem;

	private WheelTowerSettlementRoundPanel? RoundPanel;

	private WheelTowerSettlementScorePanel? ScorePanel;

	private WheelTowerSettlementBossResultPanel? BossResultPanel;

	private GenericLayout<WheelTowerSettlementRoleItem, RoleDataWithBranch>? RoleLayout;

	private ButtonItem? ReBattleBtnItem;

	private ButtonItem? BackBtnItem;

	private ButtonItem? ContinueBtnItem;

	private IWheelTowerSettlementViewData? DataInternal;

	private UiBehaviorGachaSequence GachaSequence;

	private AActor? SceneSequenceCamera;

	private BP_UpdateInteract_C? UpdateInteractBp;

	private bool IsPlayingRoleSequence;

	private int SequenceRoleId;

	private LguiIntTween TotalScoreTween;

	private int LastScoreLevel = -1;

	private ShareBtnItem ShareBtnItem;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		GachaSequence = new UiBehaviorGachaSequence();
		AddUiBehavior(GachaSequence);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateShareBtnItem()
	{
		if (DataInternal == null || ShareBtnItem == null)
		{
			return;
		}
		ShareBtnItem?.SetUiActive(DataInternal.EndlessMode);
		if (DataInternal.EndlessMode)
		{
			ShareBtnItem.SetShareActionId(EShareActionId.WheelTowerRoundScore);
			ShareBtnItem.SetClickCallBack(() =>
			{
				PhotoSaveViewParam param = new PhotoSaveViewParam
				{
					ScreenShot = false,
					IsHiddenBattleView = false,
					ShareId = 12,
					WheelTowerSettlementViewData = DataInternal
				};
				UiManager.Instance.OpenView(EUiViewName.PhotoSaveView, param);
			});
		}
	}

	protected override void OnHandleLoadScene()
	{
		BindGachaSequenceSceneActors();
	}

	protected override void OnBeforeShow()
	{
		TryPlayRoleSequence();
		UiViewSequence?.PlaySequence("Start01");
	}

	protected override void OnBeforeDestroy()
	{
		TotalScoreTween?.Destroy();
	}

	private void TryPlayRoleSequence()
	{
		if (!IsPlayingRoleSequence)
		{
			if (SceneSequenceCamera == null)
			{
				BindGachaSequenceSceneActors();
			}
			if (SceneSequenceCamera != null)
			{
				IsPlayingRoleSequence = true;
				GachaSequence.PlayRoleSequence(SequenceRoleId);
			}
		}
	}

	private void BindGachaSequenceSceneActors()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (SceneSequenceCamera == null)
		{
			SceneSequenceCamera = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("SceneCamera1").Value, (ECollectActorType)0);
			if (SceneSequenceCamera != null)
			{
				GachaSequence.BindSceneSequenceCamera(SceneSequenceCamera);
			}
		}
		if (UpdateInteractBp == null)
		{
			UpdateInteractBp = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("UpdateInteractBP").Value, (ECollectActorType)0) as BP_UpdateInteract_C;
			if (UpdateInteractBp != null)
			{
				((AActor)UpdateInteractBp).SetTickableWhenPaused(true);
				GachaSequence.BindUpdateInteractBp(UpdateInteractBp);
			}
		}
	}

	private void BindTween()
	{
		TotalScoreTween = new LguiIntTween();
		TotalScoreTween.UpdateTween = (int value) =>
		{
			int totalScoreLevel = (int)WheelTowerModel.Instance.GetTotalScoreLevel(value);
			if (totalScoreLevel != LastScoreLevel)
			{
				LastScoreLevel = totalScoreLevel;
				UiViewSequence?.PlaySequence("LevelUp");
				ScorePanel?.RefreshScoreLevel(totalScoreLevel);
			}
			ScorePanel?.RefreshTotalScore(value);
		};
		UiViewSequence?.AddSequenceFinishEvent("Start01", OnSequenceStartFinish);
	}

	private (int, int) GetBossRoundAndWave(List<IBossItemData> bossInfoList)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		int item = 0;
		foreach (IBossItemData bossInfo in bossInfoList)
		{
			if (bossInfo.BossInfo.Round > num)
			{
				num = bossInfo.BossInfo.Round;
			}
			Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(bossInfo.BossInfo.WaveConfigId);
			if (waveConfigById.HasValue)
			{
				NewTowerWave value = waveConfigById.Value;
				item = value.Wave;
			}
		}
		return (num, item);
	}

	private void UpdateSettlementInfo()
	{
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		if (DataInternal == null)
		{
			return;
		}
		(int, int) bossRoundAndWave = GetBossRoundAndWave(DataInternal.BossInfoList);
		int item = bossRoundAndWave.Item1;
		int num = bossRoundAndWave.Item2 % DataInternal.MaxBossWaveNum;
		int curBossWave = ((num != 0) ? num : DataInternal.MaxBossWaveNum);
		EScoreLevel totalScoreLevel = WheelTowerModel.Instance.GetTotalScoreLevel(0);
		ModeTitleItem?.Refresh(DataInternal.EndlessMode);
		RoundPanel?.RefreshRoundScore(DataInternal.CurrentScore);
		ScorePanel?.RefreshTotalScore(0);
		ScorePanel?.RefreshScoreLevel((int)totalScoreLevel);
		ScorePanel?.RefreshRoundWave(DataInternal.EndlessMode, item, curBossWave, DataInternal.MaxBossWaveNum);
		BossResultPanel?.Refresh(DataInternal.BossInfoList);
		RoleLayout?.RefreshByData(DataInternal.RoleList);
		ReBattleBtnItem?.SetUiActive(DataInternal.CenterButtonData != null);
		BackBtnItem?.SetUiActive(DataInternal.LeftButtonData != null);
		ContinueBtnItem?.SetUiActive(DataInternal.RightButtonData != null);
		if (DataInternal.CenterButtonData != null)
		{
			ReBattleBtnItem?.SetLocalTextNew(DataInternal.CenterButtonData.Name);
		}
		if (DataInternal.LeftButtonData != null)
		{
			BackBtnItem?.SetLocalTextNew(DataInternal.LeftButtonData.Name);
		}
		if (DataInternal.RightButtonData != null)
		{
			ContinueBtnItem?.SetLocalTextNew(DataInternal.RightButtonData.Name);
		}
		List<int> finishedSeasonTaskIds = DataInternal.FinishedSeasonTaskIds;
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(finishedSeasonTaskIds.Count > 0);
		}
		if (finishedSeasonTaskIds.Count <= 0)
		{
			return;
		}
		Nullable seasonTaskRewardConfig = WheelTowerConfig.Instance.GetSeasonTaskRewardConfig(finishedSeasonTaskIds[0]);
		if (seasonTaskRewardConfig.HasValue)
		{
			NewTowerSeasonAward value;
			if (finishedSeasonTaskIds.Count > 1)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(5);
				object[] array = new object[2];
				value = seasonTaskRewardConfig.Value;
				array[0] = ConfigMultiTextLang.GetLocalTextNew(value.Desc, (string)null);
				array[1] = finishedSeasonTaskIds.Count;
				instance.SetLocalTextNew(text, "WheelTower_Settlement_SeasonTask", new _003C_003Ez__ReadOnlyArray<object>(array));
			}
			else
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(5);
				value = seasonTaskRewardConfig.Value;
				instance2.SetLocalTextNew(text2, value.Desc);
			}
		}
	}

	private void OnSequenceStartFinish(string name)
	{
		if (DataInternal != null)
		{
			TotalScoreTween.PlayTween(0, DataInternal.TotalScore, 0.4f);
		}
	}

	private void OnBtnReBattleClick()
	{
		HandleButtonClick(DataInternal?.CenterButtonData);
	}

	private void OnBtnBackClick()
	{
		HandleButtonClick(DataInternal?.LeftButtonData);
	}

	private void OnBtnContinueClick()
	{
		HandleButtonClick(DataInternal?.RightButtonData);
	}

	private void HandleButtonClick(IWheelTowerSettlementViewButtonData? buttonData)
	{
		if (buttonData == null)
		{
			return;
		}
		if (buttonData.ConfirmBoxId.HasValue)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(buttonData.ConfirmBoxId.Value);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				buttonData.OnClick();
				CloseMe();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			buttonData.OnClick();
			CloseMe();
		}
	}
}

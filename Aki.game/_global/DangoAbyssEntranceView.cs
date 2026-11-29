using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssEntranceView : UiTickViewBase, IUiViewCameraBehavior
{
	private enum EComponent
	{
		CloseBtn,
		WorldEntranceBtn,
		WorldProgressText,
		AbyssInsEntranceBtn,
		AbyssInsProgressText,
		LimitRewardItem,
		ActivityRewardItem,
		DangoUpItem,
		ShopItem,
		GoalScroller,
		GoalItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssEntranceView dangoAbyssEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoAbyssEntranceView.CurrentData = dangoAbyssEntranceView.OpenParam as DangoAbyssEntraceViewData;
					List<UniTask> list = new List<UniTask>();
					dangoAbyssEntranceView.LimitRewadItem = new AbyssButtonItem();
					list.Add(dangoAbyssEntranceView.LimitRewadItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssEntranceView.GetItem(5)).GetOwner()));
					dangoAbyssEntranceView.LimitRewadItem.BindClickCallBack(() =>
					{
						DangoAbyssController.Instance.OpenAbyssLimitRewardView();
					});
					dangoAbyssEntranceView.ActivityRewardItem = new AbyssButtonItem();
					list.Add(dangoAbyssEntranceView.ActivityRewardItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssEntranceView.GetItem(6)).GetOwner()));
					dangoAbyssEntranceView.ActivityRewardItem.BindClickCallBack(() =>
					{
						DangoAbyssController.Instance.OpenAbyssRewardView();
					});
					dangoAbyssEntranceView.DangoUpItem = new AbyssButtonItem();
					list.Add(dangoAbyssEntranceView.DangoUpItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssEntranceView.GetItem(7)).GetOwner()));
					dangoAbyssEntranceView.DangoUpItem.BindClickCallBack(dangoAbyssEntranceView.OnClickDangoUp);
					dangoAbyssEntranceView.ShopItem = new AbyssButtonItem();
					list.Add(dangoAbyssEntranceView.ShopItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssEntranceView.GetItem(8)).GetOwner()));
					dangoAbyssEntranceView.ShopItem.BindClickCallBack(dangoAbyssEntranceView.OnClickShop);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				dangoAbyssEntranceView.DangoWorldQuestItem = new DangoWorldQuestItem();
				dangoAbyssEntranceView.DangoWorldQuestItem.Init(dangoAbyssEntranceView.GetScrollViewWithScrollbar(9), dangoAbyssEntranceView.GetItem(10));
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

	private DangoAbyssEntraceViewData? CurrentData;

	private AbyssButtonItem? LimitRewadItem;

	private AbyssButtonItem? ActivityRewardItem;

	private AbyssButtonItem? DangoUpItem;

	private AbyssButtonItem? ShopItem;

	private ULevelSequencePlayer? SequencePlayer;

	private ALevelSequenceActor? SequenceActor;

	private DangoWorldQuestItem? DangoWorldQuestItem;

	private const string STARTCAMERAPOS = "DangoAbyssStart";

	private const string ENTRANCELOOP = "DangoAbyssLoop";

	public DangoAbyssEntranceView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnAbyssInsEntranceBtnClick));
		num++;
		span2[num] = (1, new Action(OnWorldEntranceBtnClick));
		num++;
		span2[num] = (0, new Action(OnCloseBtnClick));
		BtnBindInfo = list2;
	}

	public override bool GetBgmSwitch()
	{
		return !DangoAbyssModel.Instance.CheckIfInSmallWorldInstance();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseBtnClick()
	{
		int instanceId = CreatureModel.Instance.GetInstanceId();
		IReadOnlyList<int> smallWorldInsIdList = DangoAbyssConfig.Instance.GetSmallWorldInsIdList();
		bool? flag = null;
		if (smallWorldInsIdList != null)
		{
			flag = false;
			for (int i = 0; i < smallWorldInsIdList.Count; i++)
			{
				if (smallWorldInsIdList[i] == instanceId)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag != true)
		{
			CloseMe();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DangoQuitWorld);
		confirmBoxDataNew.FunctionMap.Add(2, callBack);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		static void callBack()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.Mission, bVisible: true);
			BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.Formation, bVisible: true);
			BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.GamepadFormation, bVisible: true);
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		}
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PushCameraHandleByOpenView((EUiViewName)"DangoAbyssStart", viewId, operationType);
		UiCameraModel.Instance.PushCameraHandleByHandleName("DangoAbyssLoop", blend: true, playSequence: true, "1001");
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PopCameraHandleByCloseView((EUiViewName)"DangoAbyssStart", nextViewName, closeViewId, operationType);
	}

	protected override void OnHandleLoadScene()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("Ani_Tuanzi_Start0");
		PlaySceneLevelSequence(resourcePath, needLoop: false, () =>
		{
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("Ani_Tuanzi_Loop");
			PlaySceneLevelSequence(resourcePath2, needLoop: true);
		});
	}

	private void OnWorldEntranceBtnClick()
	{
		if (DangoAbyssModel.Instance.CheckIfInSmallWorldInstance())
		{
			CloseMe();
			return;
		}
		if (GameModeController.Instance.IsInInstance())
		{
			CloseMe();
			return;
		}
		int? teleportId = DangoAbyssConfig.Instance.GetWorldTeleportId();
		if (!teleportId.HasValue || teleportId == 0)
		{
			return;
		}
		if (QuestNewModel.Instance.IsInFocusMode())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CloseFocusQuestTips);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				TeleportMisc.SendTeleportTransferRequest(teleportId.Value);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			TeleportMisc.SendTeleportTransferRequest(teleportId.Value);
		}
	}

	private void OnAbyssInsEntranceBtnClick()
	{
		int activityId = CurrentData.ActivityId;
		DangoAbyssController.Instance.OpenAbyssSelectViewByActivityId(activityId);
	}

	protected override void OnBeforeShow()
	{
		PushCameraHandleByOpenView((EUiViewName)"DangoAbyssLoop", GetViewId(), EUiCameraHandleOperationType.Blend);
		DangoAbyssActivityData activityData = GetActivityData();
		RefreshSceneNiagaraByCurrentChallenge(activityData);
		RefreshView();
		RefreshRedDot();
		RefreshDangaoShowState(activityData);
		RefreshBtns();
	}

	private void RefreshBtns()
	{
		bool dangoUpAvailable = DangoAbyssModel.Instance.GetDangoUpAvailable();
		DangoUpItem.SetUiActive(dangoUpAvailable);
		bool shopAvailable = DangoAbyssModel.Instance.GetShopAvailable();
		ShopItem.SetUiActive(shopAvailable);
	}

	public void RefreshRedDot()
	{
		LimitRewadItem?.BindRedDot(ERedDotName.RedDotDangoLimitReward, CurrentData?.ActivityId);
		ActivityRewardItem?.BindRedDot(ERedDotName.RedDotDangoCommonReward, CurrentData?.ActivityId);
		ShopItem?.BindRedDot(ERedDotName.RedDotDangoPayShop);
		DangoUpItem?.BindRedDot(ERedDotName.RedDotDangoDevelop);
	}

	private void UnbindRedDot()
	{
		LimitRewadItem?.UnBindRedDot();
		ActivityRewardItem?.UnBindRedDot();
		ShopItem?.UnBindRedDot();
		DangoUpItem?.UnBindRedDot();
	}

	private void PlaySceneLevelSequence(string levelSequencePath, bool needLoop, Action? finishCallBack = null)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		AbyssActivity value = DangoAbyssConfig.Instance.GetAbyssActivityData(CurrentData.ActivityId).Value;
		string[] sceneActors = value.SceneActor.Split(',');
		ResourceSystem.Instance.LoadAsync<ULevelSequence>(levelSequencePath, (Action<ULevelSequence, string>)((ULevelSequence? levelSequence, string? _) =>
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Expected Obj, but got Unknown
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			if (ObjectUtils.IsValid((UObject)(object)levelSequence))
			{
				if (SequenceActor == null)
				{
					AActor val = ActorSystem.Instance.Spawn(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null);
					ALevelSequenceActor sequenceActor = (ALevelSequenceActor)(object)((val is ALevelSequenceActor) ? val : null);
					SequenceActor = sequenceActor;
				}
				SequenceActor.SetSequence(levelSequence);
				string[] array = sceneActors;
				for (int i = 0; i < array.Length; i++)
				{
					FName value2 = FNameUtil.GetDynamicFName(array[i]).Value;
					AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(value2, (ECollectActorType)1);
					if (actorWithTag != null)
					{
						ALevelSequenceActor? sequenceActor2 = SequenceActor;
						if (sequenceActor2 != null)
						{
							sequenceActor2.AddBindingByTag(value2, actorWithTag, false, false);
						}
					}
				}
				FMovieSceneSequencePlaybackSettings val2 = new FMovieSceneSequencePlaybackSettings();
				val2.bRestoreState = true;
				val2.bPauseAtEnd = true;
				SequenceActor.PlaybackSettings = val2;
				((AActor)SequenceActor).SetTickableWhenPaused(true);
				UKuroSequenceRuntimeFunctionLibrary.SetSequenceInUiScene((UMovieSceneSequence)(object)levelSequence, true);
				SequencePlayer = SequenceActor.SequencePlayer;
				SequenceActor.bOverrideInstanceData = true;
				UObject defaultInstanceData = SequenceActor.DefaultInstanceData;
				UObject obj = ((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
				FTransform transformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(RenderModuleController.Instance.GetKuroCurrentUiSceneTransform().Value);
				((UDefaultLevelSequenceInstanceData)obj).TransformOrigin = transformOrigin;
				((UMovieSceneSequencePlayer)SequencePlayer).OnFinished.Add((Action)(() =>
				{
					finishCallBack?.Invoke();
				}));
				if (needLoop)
				{
					((UMovieSceneSequencePlayer)SequencePlayer).PlayLooping(-1);
				}
				else
				{
					((UMovieSceneSequencePlayer)SequencePlayer).Play();
				}
			}
		}), 100, MemoryTag);
	}

	protected override void OnBeforeHide()
	{
		UnbindRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		ULevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid())
		{
			ULevelSequencePlayer? sequencePlayer2 = SequencePlayer;
			if (sequencePlayer2 != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer2).Stop();
			}
			SequencePlayer = null;
		}
		ALevelSequenceActor? sequenceActor = SequenceActor;
		if (sequenceActor != null && ((UnrealObject)sequenceActor).IsValid())
		{
			ALevelSequenceActor? sequenceActor2 = SequenceActor;
			if (sequenceActor2 != null)
			{
				((AActor)sequenceActor2).K2_DestroyActor();
			}
			SequenceActor = null;
		}
		DangoWorldQuestItem?.Clear();
	}

	private void RefreshView()
	{
		DangoWorldQuestItem?.Refresh();
		DangoAbyssActivityData activityData = GetActivityData();
		RefreshCurrentTargetText(activityData);
		RefreshWorldProgressText(activityData);
		RefreshAbyssInsProgressText(activityData);
		RefreshLimitItemShowState(activityData);
		RefreshRewardProgressText(activityData);
	}

	private void RefreshDangaoShowState(DangoAbyssActivityData data)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		int currentLastFinishChallengeId = data.GetCurrentLastFinishChallengeId();
		if (currentLastFinishChallengeId == 0)
		{
			return;
		}
		AbyssInst value = DangoAbyssConfig.Instance.GetDangoAbyssInstById(currentLastFinishChallengeId).Value;
		string[] array = value.AbyssShowCake.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(array[i]).Value, (ECollectActorType)1);
			if (actorWithTag != null && ((UnrealObject)actorWithTag).IsValid())
			{
				actorWithTag.SetActorHiddenInGame(false);
			}
		}
	}

	private DangoAbyssActivityData GetActivityData()
	{
		return ActivityModel.Instance.GetActivityById(CurrentData.ActivityId) as DangoAbyssActivityData;
	}

	private void RefreshSceneNiagaraByCurrentChallenge(DangoAbyssActivityData data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("shenyuan").Value, (ECollectActorType)1);
		if (actorWithTag != null && ((UnrealObject)actorWithTag).IsValid())
		{
			int firstUnlockChallengeId = data.GetFirstUnlockChallengeId();
			if (firstUnlockChallengeId != 0)
			{
				AbyssInst value = DangoAbyssConfig.Instance.GetDangoAbyssInstById(firstUnlockChallengeId).Value;
				FColor val = FColor.FromHex(value.AbyssColor);
				FLinearColor val2 = FLinearColor.FromSRGBColor(ref val);
				UActorComponent componentByClass = actorWithTag.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UNiagaraComponent.StaticClass()));
				((UNiagaraComponent)((componentByClass is UNiagaraComponent) ? componentByClass : null)).SetNiagaraVariableLinearColor("Color", ref val2);
			}
		}
	}

	private void RefreshLimitItemShowState(DangoAbyssActivityData data)
	{
		bool flag = data.CheckInLimitTime();
		GetItem(5).SetUIActive(flag);
		if (flag)
		{
			string remainTimeText = data.GetRemainTimeText();
			LimitRewadItem?.SetNumText(remainTimeText);
		}
	}

	private void RefreshCurrentTargetText(DangoAbyssActivityData data)
	{
	}

	private void RefreshWorldProgressText(DangoAbyssActivityData data)
	{
		string abyssWorldProgressText = data.GetAbyssWorldProgressText();
		GetText(2).SetText(abyssWorldProgressText, true);
	}

	private void RefreshAbyssInsProgressText(DangoAbyssActivityData data)
	{
		string abyssProgressText = data.GetAbyssProgressText();
		GetText(4).SetText(abyssProgressText, true);
	}

	private void RefreshRewardProgressText(DangoAbyssActivityData data)
	{
		string rewardFinishProgressText = data.GetRewardFinishProgressText();
		ActivityRewardItem?.SetNumText(rewardFinishProgressText);
	}

	private void OnClickDangoUp()
	{
		if (DangoAbyssModel.Instance.GetDangoUpAvailable())
		{
			DangoAbyssActivityController.Instance.OpenCurrentRoleUpView();
		}
	}

	private void OnClickShop()
	{
		if (DangoAbyssModel.Instance.GetShopAvailable())
		{
			UiManager.Instance.OpenView(EUiViewName.DangoAbyssShopView);
		}
	}

	protected override void OnTick(float delta)
	{
		DangoWorldQuestItem?.Tick();
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Kpose.Blueprint;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CalabashCollectTabView : UiTabViewBase
{
	private enum ECompDefine
	{
		LoopScroll,
		LoopScrollItem,
		FilterEntrance,
		SortEntrance,
		DetailItem,
		ScheduleText,
		EmptyItem,
		DragItem,
		LeftItem,
		BackButton,
		EmptySkinItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashCollectTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashCollectTabView calabashCollectTabView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner;
				switch (num)
				{
				default:
					calabashCollectTabView.IsInternal = false;
					calabashCollectTabView.LevelSequencePlayer = new LevelSequencePlayer(calabashCollectTabView.GetRootItem());
					calabashCollectTabView.VisionCameraInputItem = new VisionCameraInputItem();
					val2 = calabashCollectTabView.VisionCameraInputItem.OnlyCreateByActorAsync(((UActorComponent)calabashCollectTabView.GetItem(7)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00ae;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ae;
				case 1:
					try
					{
						if (num != 1)
						{
							val2 = calabashCollectTabView.LoadingItem.CreateThenShowByResourceIdAsync("UiItem_Loading_Prefab", UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pop));
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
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
					}
					finally
					{
						if (num < 0)
						{
							calabashCollectTabView.LoadingItem.SetLoadingActive(value: false);
						}
					}
					calabashCollectTabView.FilterEntrance = new FilterEntrance<CalabashDevelopRewardData>(calabashCollectTabView.GetItem(2), calabashCollectTabView.UpdateDataList);
					calabashCollectTabView.SortEntrance = new SortEntrance<CalabashDevelopRewardData>(calabashCollectTabView.GetItem(3), calabashCollectTabView.UpdateDataList);
					if (calabashCollectTabView.ExtraParams is ICalabashCollectViewData calabashCollectViewData)
					{
						calabashCollectTabView.WaitToSelectMonsterId = calabashCollectViewData.MonsterId;
						calabashCollectTabView.IsOnlyShow = calabashCollectViewData.OnlyShow == true;
						if (calabashCollectTabView.IsOnlyShow)
						{
							calabashCollectTabView.ShowMonsterId = calabashCollectViewData.MonsterId;
						}
					}
					calabashCollectTabView.InitScheduleText();
					calabashCollectTabView.DetailItem = new CalabashCollectDetailItem();
					calabashCollectTabView.DetailItem.OnLookOverBtnClick = calabashCollectTabView.EnterInternalView;
					calabashCollectTabView.DetailItem.OnMonsterSkinBtnClickCallBack = calabashCollectTabView.ChangeMonsterSkin;
					val2 = calabashCollectTabView.DetailItem.CreateThenShowByActorAsync(((UActorComponent)calabashCollectTabView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
						return;
					}
					break;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00ae:
					val.GetResult();
					calabashCollectTabView.AddChild(calabashCollectTabView.VisionCameraInputItem);
					loopScrollViewComponent = calabashCollectTabView.GetLoopScrollViewComponent(0);
					owner = ((UActorComponent)calabashCollectTabView.GetItem(1)).GetOwner();
					calabashCollectTabView.LoopScroll = new LoopScrollView<CalabashCollectGridItem, CalabashDevelopRewardData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), calabashCollectTabView.CreateProxy, isAsync: true);
					calabashCollectTabView.LoadingItem = new RoleModelLoadingItem();
					goto case 1;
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

	private FilterEntrance<CalabashDevelopRewardData>? FilterEntrance;

	private SortEntrance<CalabashDevelopRewardData>? SortEntrance;

	private CalabashCollectDetailItem? DetailItem;

	private LoopScrollView<CalabashCollectGridItem, CalabashDevelopRewardData>? LoopScroll;

	private CalabashDevelopRewardData[]? DataList;

	private VisionCameraInputItem? VisionCameraInputItem;

	private RoleModelLoadingItem? LoadingItem;

	private int WaitToSelectMonsterId;

	private int CurrentSelectedMonsterId;

	private int BpHandle = -1;

	private int MeshStreamTaskId = -1;

	private bool IsInternal;

	private LevelSequencePlayer? LevelSequencePlayer;

	private int ShowMonsterId;

	private bool IsOnlyShow;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnBackButtonClick)) };
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ChangeCalabashCollectSimplyState, (Action)OnSimplyStateChange);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ChangeCalabashCollectSimplyState, (Action)OnSimplyStateChange);
	}

	private void OnSimplyStateChange()
	{
		if (CalabashModel.Instance.GetIfSimpleState())
		{
			DetailItem.PlayDetailShowSequence();
		}
		else
		{
			DetailItem.PlayDetailHideSequence();
		}
	}

	private void OnBackButtonClick()
	{
		if (IsOnlyShow)
		{
			UiManager.Instance.CloseView(EUiViewName.CalabashRootView);
		}
		else
		{
			QuitInternalView();
		}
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

	protected override void OnStart()
	{
		if (IsOnlyShow)
		{
			StopPlayingUiTabSequence();
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		FilterEntrance.UpdateData(EFilterSortGroupId.CalabashCollect, new List<CalabashDevelopRewardData>(CalabashModel.Instance.GetCalabashDevelopRewardSortData()));
		int uniqueIdByGroupId = FilterEntrance.GetUniqueIdByGroupId(EFilterSortGroupId.CalabashCollect);
		SortEntrance.SetFilterUniqueId(uniqueIdByGroupId);
		SortEntrance.UpdateData(EFilterSortGroupId.CalabashCollect, new List<CalabashDevelopRewardData>(CalabashModel.Instance.GetCalabashDevelopRewardSortData()));
		int uniqueIdByGroupId2 = SortEntrance.GetUniqueIdByGroupId(EFilterSortGroupId.CalabashCollect);
		FilterEntrance.SetSortUniqueId(uniqueIdByGroupId2);
		DetailItem.RefreshDetailState();
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(IsInternal);
	}

	protected override void OnBeforeHide()
	{
		WaitToSelectMonsterId = CurrentSelectedMonsterId;
		LoadingItem.SetLoadingActive(value: false);
		CancelSelect();
	}

	protected override void OnBeforeDestroy()
	{
		DestroyVision();
		LoadingItem.Destroy();
	}

	private CalabashCollectGridItem CreateProxy()
	{
		return new CalabashCollectGridItem
		{
			OnToggleClick = OnToggleClick,
			CanToggleChange = CanToggleChange
		};
	}

	private void OnToggleClick(int gridIndex)
	{
		LoopScroll.SelectGridProxy(gridIndex);
		OnPhantomSelectChange();
	}

	private bool CanToggleChange(int gridIndex)
	{
		LoopScrollView<CalabashCollectGridItem, CalabashDevelopRewardData>? loopScroll = LoopScroll;
		if (loopScroll == null)
		{
			return true;
		}
		return loopScroll.GetSelectedGridIndex() != gridIndex;
	}

	private void UpdateDataList(List<CalabashDevelopRewardData> list, bool isOutSideChange, EFilterSortType operationType)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		DataList = list.ToArray();
		LoopScroll.RefreshByData(DataList, keepContentPosition: false, AfterLoopScrollRefresh, playGridAnim: true);
		if (DataList.Length != 0 && operationType == EFilterSortType.Sort)
		{
			CalabashDevelopReward developRewardData = DataList[0].DevelopRewardData;
			CurrentSelectedMonsterId = developRewardData.MonsterId;
		}
	}

	private void AfterLoopScrollRefresh()
	{
		int toSelectId = 0;
		if (WaitToSelectMonsterId > 0)
		{
			toSelectId = WaitToSelectMonsterId;
			WaitToSelectMonsterId = 0;
		}
		else if (CurrentSelectedMonsterId > 0)
		{
			toSelectId = CurrentSelectedMonsterId;
		}
		int num = 0;
		if (toSelectId > 0 && DataList != null)
		{
			num = Array.FindIndex(DataList, (CalabashDevelopRewardData data) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				CalabashDevelopReward developRewardData = data.DevelopRewardData;
				return developRewardData.MonsterId == toSelectId;
			});
			if (num < 0)
			{
				int? parentMonsterId = PhantomBattleModel.Instance.GetMonsterSkinMonsterIdMapByMonsterId(toSelectId);
				if (parentMonsterId.HasValue)
				{
					num = Array.FindIndex(DataList, (CalabashDevelopRewardData data) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						CalabashDevelopReward developRewardData = data.DevelopRewardData;
						return developRewardData.MonsterId == parentMonsterId.Value;
					});
				}
			}
		}
		num = Math.Max(0, num);
		LoopScroll.SelectGridProxy(num);
		LoopScroll.ScrollToGridIndex(num);
		OnPhantomSelectChange();
	}

	private void OnPhantomSelectChange()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int selectedGridIndex = LoopScroll.GetSelectedGridIndex();
		CalabashDevelopRewardData calabashDevelopRewardData = DataList[selectedGridIndex];
		DetailItem.Update(calabashDevelopRewardData);
		CalabashDevelopReward developRewardData = calabashDevelopRewardData.DevelopRewardData;
		CurrentSelectedMonsterId = developRewardData.MonsterId;
		DestroyVision();
		if (IsOnlyShow)
		{
			CurrentSelectedMonsterId = ShowMonsterId;
			SetEmptyState(isSkin: true, isEmpty: false);
			LoadVision();
			StopPlayingUiTabSequence();
			EnterInternalView(skipUiAnim: true);
			BlackScreenController.Instance.RemoveBlackScreen("Close", "CalabashCollectOnlyShow");
		}
		else
		{
			SetEmptyState(isSkin: false, !calabashDevelopRewardData.UnlockData);
			if (calabashDevelopRewardData.UnlockData)
			{
				LoadVision();
			}
		}
	}

	private void EnterInternalView()
	{
		EnterInternalView(skipUiAnim: false);
	}

	private void EnterInternalView(bool skipUiAnim)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (IsInternal)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)44, "重复进入声骸图鉴的内部界面", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IsInternal = true;
		LevelSequencePlayer?.PlayLevelSequenceByName("Enter", blockClick: true, null, skipUiAnim);
		UiCamera orCreateCamera = UiCameraModel.Instance.GetOrCreateCamera();
		UiCameraBlendComponent blendComponent = orCreateCamera.GetUiCameraComponent<UiCameraBlendComponent>();
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(CurrentSelectedMonsterId);
		MonsterInfoConfig instance = MonsterInfoConfig.Instance;
		CalabashDevelopReward value = calabashDevelopRewardByMonsterId.Value;
		Nullable bodyTypeConfig = instance.GetMonsterBodyTypeConfig(value.MonsterBodyType);
		ResourceSystem instance2 = ResourceSystem.Instance;
		MonsterBodyTypeConfig value2 = bodyTypeConfig.Value;
		instance2.LoadAsync<UCurveFloat>(value2.MoveForwardCurvePath, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			if (curve != null)
			{
				UiCameraBlendComponent uiCameraBlendComponent = blendComponent;
				if (uiCameraBlendComponent != null)
				{
					MonsterBodyTypeConfig value3 = bodyTypeConfig.Value;
					float distance = value3.MoveForwardDistance;
					value3 = bodyTypeConfig.Value;
					uiCameraBlendComponent.DoMoveForward(distance, value3.MoveForwardDuration, curve);
				}
			}
		}), 100, MemoryTag);
		VisionCameraInputItem.CanPitchInput = true;
		EventSystem.Instance.Emit(EEventName.CalabashEnterInternalView);
	}

	private void StopPlayingUiTabSequence()
	{
		(GetTabBehavior<UiTabSequence>()?.GetLevelSequencePlayer())?.StopPlayingSequence();
	}

	private void ChangeMonsterSkin(int monsterSkinId, bool isLock)
	{
		DetailItem.UpdateSkinInfo(monsterSkinId);
		CurrentSelectedMonsterId = monsterSkinId;
		DestroyVision();
		SetEmptyState(isSkin: true, isLock);
		if (!isLock)
		{
			LoadVision();
		}
	}

	private void QuitInternalView()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInternal)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)44, "重复退出声骸图鉴的内部界面", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IsInternal = false;
		LevelSequencePlayer?.PlayLevelSequenceByName("Back", blockClick: true);
		UiCamera orCreateCamera = UiCameraModel.Instance.GetOrCreateCamera();
		UiCameraLogicComponent logicComponent = orCreateCamera.GetUiCameraComponent<UiCameraLogicComponent>();
		UiCameraBlendComponent blendComponent = orCreateCamera.GetUiCameraComponent<UiCameraBlendComponent>();
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(CurrentSelectedMonsterId);
		MonsterInfoConfig instance = MonsterInfoConfig.Instance;
		CalabashDevelopReward value = calabashDevelopRewardByMonsterId.Value;
		Nullable bodyTypeConfig = instance.GetMonsterBodyTypeConfig(value.MonsterBodyType);
		ResourceSystem instance2 = ResourceSystem.Instance;
		MonsterBodyTypeConfig value2 = bodyTypeConfig.Value;
		instance2.LoadAsync<UCurveFloat>(value2.MoveForwardCurvePath, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			if (curve != null)
			{
				BP_KposeBase_C handBookVision = UiSceneManager.Instance.GetHandBookVision();
				if (handBookVision != null && ((UnrealObject)handBookVision).IsValid())
				{
					logicComponent?.SetArmLength(handBookVision.CameraArmLength);
					logicComponent?.SetArmRotationByDefaultCamera();
					UiCameraBlendComponent uiCameraBlendComponent = blendComponent;
					if (uiCameraBlendComponent != null)
					{
						MonsterBodyTypeConfig value3 = bodyTypeConfig.Value;
						uiCameraBlendComponent.StartFade(value3.MoveForwardDuration, curve);
					}
				}
			}
		}), 100, MemoryTag);
		VisionCameraInputItem.CanPitchInput = false;
		EventSystem.Instance.Emit(EEventName.CalabashQuitInternalView);
	}

	private void LoadVision()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (BpHandle != -1 || UiSceneManager.Instance.GetHandBookVision() != null)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)44, "声骸模型重复加载", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LoadingItem.SetLoadingActive(value: true);
		int monsterId = CurrentSelectedMonsterId;
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(monsterId);
		ResourceSystem instance = ResourceSystem.Instance;
		CalabashDevelopReward value = calabashDevelopRewardByMonsterId.Value;
		BpHandle = instance.LoadAsync<UClass>(value.HandBookBp + "_C", (Action<UClass, string>)((UClass? csClass, string _) =>
		{
			SetVisionInfo(monsterId, csClass);
		}), 100, MemoryTag);
	}

	private void SetVisionInfo(int monsterId, UClass csClass)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		UiSceneManager.Instance.CreateHandBookVision(csClass);
		BP_KposeBase_C? handBookVision = UiSceneManager.Instance.GetHandBookVision();
		UiSceneManager.Instance.HideHandBookVision();
		TArray<USkeletalMesh> val = new TArray<USkeletalMesh>();
		TArray<UStaticMesh> val2 = new TArray<UStaticMesh>();
		TArray<UActorComponent> val3 = ((AActor)handBookVision).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		TArray<UActorComponent> val4 = ((AActor)handBookVision).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
		if (val3 != null)
		{
			for (int i = 0; i < val3.Num(); i++)
			{
				UActorComponent val5 = val3.Get(i);
				USkeletalMeshComponent val6 = (USkeletalMeshComponent)(object)((val5 is USkeletalMeshComponent) ? val5 : null);
				((USkinnedMeshComponent)val6).SetForcedLOD(1);
				val.Add(((USkinnedMeshComponent)val6).SkeletalMesh);
			}
		}
		if (val4 != null)
		{
			for (int j = 0; j < val4.Num(); j++)
			{
				UActorComponent val7 = val4.Get(j);
				UStaticMeshComponent val8 = (UStaticMeshComponent)(object)((val7 is UStaticMeshComponent) ? val7 : null);
				val8.SetForcedLodModel(1);
				val2.Add(val8.StaticMesh);
			}
		}
		MeshStreamTaskContext meshStreamTaskContext = new MeshStreamTaskContext();
		meshStreamTaskContext.SkeletalMeshes = val;
		meshStreamTaskContext.StaticMeshes = val2;
		meshStreamTaskContext.OnTaskFinish = () =>
		{
			OnLoadFinish(monsterId);
		};
		MeshStreamTaskId = MeshStreamController.Instance.AddMeshStreamTask(meshStreamTaskContext);
	}

	private void OnLoadFinish(int monsterId)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		UiCameraLogicComponent uiCameraComponent = UiCameraModel.Instance.GetOrCreateCamera().GetUiCameraComponent<UiCameraLogicComponent>();
		BP_KposeBase_C handBookVision = UiSceneManager.Instance.GetHandBookVision();
		if (handBookVision == null)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)44, "声骸模型为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (handBookVision.CameraArmLength <= 0)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)44, "相机臂长配置为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(monsterId);
		UiCameraModel instance = UiCameraModel.Instance;
		CalabashDevelopReward value = calabashDevelopRewardByMonsterId.Value;
		instance.PushCameraHandleByHandleName(value.HandBookCamera, blend: false, playSequence: false);
		uiCameraComponent?.SetArmLength(handBookVision.CameraArmLength);
		UiSceneManager.Instance.ShowHandBookVision();
		handBookVision?.PlayStart();
		LoadingItem?.SetLoadingActive(value: false);
	}

	private void DestroyVision()
	{
		if (BpHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(BpHandle);
			BpHandle = -1;
		}
		if (MeshStreamTaskId != -1)
		{
			MeshStreamController.Instance.RemoveMeshStreamTask(MeshStreamTaskId);
			MeshStreamTaskId = -1;
		}
		if (UiSceneManager.Instance.GetHandBookVision() != null)
		{
			UiSceneManager.Instance.DestroyHandBookVision();
		}
	}

	private void InitScheduleText()
	{
		int calabashAllSchedule = CalabashModel.Instance.GetCalabashAllSchedule();
		int calabashOwnSchedule = CalabashModel.Instance.GetCalabashOwnSchedule();
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "Illustration_Progress_Iteration", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { calabashOwnSchedule, calabashAllSchedule }));
	}

	private void CancelSelect()
	{
		CurrentSelectedMonsterId = 0;
		LoopScroll?.DeselectCurrentGridProxy();
		DestroyVision();
	}

	private void SetEmptyState(bool isSkin, bool isEmpty)
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(!isSkin & isEmpty);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(isSkin & isEmpty);
		}
	}
}

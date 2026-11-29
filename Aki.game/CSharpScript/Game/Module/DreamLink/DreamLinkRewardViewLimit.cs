using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkRewardViewLimit(UiViewInfo info) : UiTickViewBase(info)
{
	private class EComponents
	{
		public const int CommonTabComponent = 0;

		public const int Layout = 1;

		public const int TxtTime = 2;

		public const int PanelSpecial = 3;

		public const int WeaponAttributeItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkRewardViewLimit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkRewardViewLimit CS_0024_003C_003E8__locals24 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals24.ActivityDataBase = DreamLinkController.Instance.GetCurrentActivityData();
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals24.TaskLayout = new GenericScrollViewNew<DreamLinkRewardLimitTimeItem, DreamLinkRewardData>(CS_0024_003C_003E8__locals24.GetScrollViewWithScrollbar(1), CS_0024_003C_003E8__locals24.CreateTaskItem);
					CS_0024_003C_003E8__locals24.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(data: new CommonTabComponentData<CommonTabItem>(CS_0024_003C_003E8__locals24.ProxyCreateTabItem, CS_0024_003C_003E8__locals24.OnTypeButtonClicked, CS_0024_003C_003E8__locals24.GetCommonData), uiItem: CS_0024_003C_003E8__locals24.GetItem(0), closeCallBack: () =>
					{
						CS_0024_003C_003E8__locals24.CloseMe();
					});
					CommonTabItemData[] tabItemData = CS_0024_003C_003E8__locals24.GetTabItemData();
					list.Add(CS_0024_003C_003E8__locals24.TabComponent.RefreshTabItemAsync(new List<CommonTabItemData>(tabItemData)));
					List<DreamLinkRewardData> limitTimeRewardListByTabId = CS_0024_003C_003E8__locals24.ActivityDataBase.GetLimitTimeRewardListByTabId(5);
					CS_0024_003C_003E8__locals24.SpecialRewardItem = new DreamLinkRewardSpecialItem(limitTimeRewardListByTabId[0]);
					list.Add(CS_0024_003C_003E8__locals24.SpecialRewardItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(3)).GetOwner()));
					CS_0024_003C_003E8__locals24.AddChild(CS_0024_003C_003E8__locals24.SpecialRewardItem);
					CS_0024_003C_003E8__locals24.WeaponItem = new ActivityWeaponDescribeComponent();
					list.Add(CS_0024_003C_003E8__locals24.WeaponItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(4)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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
				for (int num2 = 0; num2 < CS_0024_003C_003E8__locals24.ActivityDataBase.GetLimitTimeRewardTypeLength(); num2++)
				{
					CS_0024_003C_003E8__locals24.RefreshTabViewRedDot(num2);
				}
				CS_0024_003C_003E8__locals24.TabComponent.SelectToggleByIndex(0, bIgnored: true);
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
	private struct _003CRefreshLayout_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkRewardViewLimit _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkRewardViewLimit dreamLinkRewardViewLimit = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dreamLinkRewardViewLimit.CurrentTabIndex = index;
					List<DreamLinkRewardData> limitTimeRewardListByTabId = dreamLinkRewardViewLimit.ActivityDataBase.GetLimitTimeRewardListByTabId(index + 1);
					UniTask val = dreamLinkRewardViewLimit.TaskLayout.RefreshByDataAsync(limitTimeRewardListByTabId, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshLayout_003Ed__30>(ref val2, ref this);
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

	private DreamLinkData? ActivityDataBase;

	private bool LimitTimeRewardOn = true;

	private string RemainTimeText = "";

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private GenericScrollViewNew<DreamLinkRewardLimitTimeItem, DreamLinkRewardData>? TaskLayout;

	private int CurrentTabIndex;

	private DreamLinkRewardSpecialItem? SpecialRewardItem;

	private ActivityWeaponDescribeComponent? WeaponItem;

	private ULevelSequencePlayer? SequencePlayer;

	private ALevelSequenceActor? SequenceActor;

	private AActor? OriginCameraActor;

	private AActor? SceneCameraActor;

	private DreamLinkWeaponModelHandle? WeaponHandle;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RemainTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		int previewWeaponId = ActivityDataBase.GetPreviewWeaponId();
		WeaponTrialData weaponTrialData = new WeaponTrialData();
		weaponTrialData.SetTrialId(previewWeaponId);
		WeaponItem.Refresh(weaponTrialData.GetItemId());
		WeaponItem.SetLookButtonVisible(bVisible: true);
		WeaponItem.BindWeaponPreviewFunction(new int[1] { previewWeaponId });
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.DreamLinkLimitRewardRefresh, (Action)RefreshCurrentView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DreamLinkLimitRewardRefresh, (Action)RefreshCurrentView);
	}

	protected override void OnTick(float delta)
	{
		OnRefreshTime();
		WeaponHandle?.Tick(delta);
	}

	protected override void OnHandleLoadScene()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		OriginCameraActor = CameraModel.Instance.MainModel.CurrentCameraActor;
		SceneCameraActor = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("DoorCamera").Value, (ECollectActorType)1);
		CameraController.Instance.SetViewTarget(SceneCameraActor, "DreamLinkRewardViewLimit.OpenAndStartSequence", 0f, (EViewTargetBlendFunction)0);
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("Weapon1").Value, (ECollectActorType)1);
		AActor actorWithTag2 = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("Weapon2").Value, (ECollectActorType)1);
		AActor[] array = new AActor[2] { actorWithTag, actorWithTag2 };
		for (int i = 0; i < array.Length; i++)
		{
			UActorComponent componentByClass = array[i].GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
			UActorComponent obj = ((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
			obj.SetTickableWhenPaused(true);
			((USkinnedMeshComponent)obj).SetForcedLOD(1);
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("Sequence_DreamLinkRewardStart");
		PlaySceneLevelSequence(resourcePath, PlayAutoRotate);
	}

	protected override void OnBeforeDestroy()
	{
		CameraController.Instance.SetViewTarget(OriginCameraActor, "DreamLinkRewardViewLimit.OnBeforeDestroy", 0f, (EViewTargetBlendFunction)0);
		OriginCameraActor = null;
		SceneCameraActor = null;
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
		WeaponHandle?.StopRotate();
		WeaponHandle?.Destroy();
	}

	private void RefreshCurrentView()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RefreshTabViewRedDot(CurrentTabIndex);
		UniTaskExtensions.Forget(RefreshLayout(CurrentTabIndex));
		SpecialRewardItem.Refresh();
	}

	private CommonTabItemData[] GetTabItemData()
	{
		return TabComponent.CreateTabItemDataByLength(ActivityDataBase.GetLimitTimeRewardTypeLength()).ToArray();
	}

	private CommonTabItem ProxyCreateTabItem(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void RefreshTabViewRedDot(int index)
	{
		int tabId = index + 1;
		TabComponent.GetTabItemByIndex(index).SetRedDotState(ActivityDataBase.CheckHasLimitTimeTabReward(tabId));
	}

	private void OnTypeButtonClicked(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshLayout(index));
	}

	private CommonTabData GetCommonData(int index)
	{
		var (textId, icon) = ActivityDataBase.GetTypeInfoByTabId(index + 1);
		return new CommonTabData(icon, new CommonTabTitleData(textId));
	}

	private DreamLinkRewardLimitTimeItem CreateTaskItem()
	{
		return new DreamLinkRewardLimitTimeItem();
	}

	[AsyncStateMachine(typeof(_003CRefreshLayout_003Ed__30))]
	private UniTask RefreshLayout(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshLayout_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshLayout_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRefreshTime()
	{
		if (LimitTimeRewardOn)
		{
			long limitTimeEndTime = ActivityDataBase.GetLimitTimeEndTime();
			double serverTime = TimeUtil.Instance.GetServerTime();
			if ((double)limitTimeEndTime - serverTime < 0.0)
			{
				LimitTimeRewardOn = false;
				ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
			}
			else
			{
				string remainTimeText = ActivityModel.Instance.GetRemainTimeText(limitTimeEndTime, RemainTimeText);
				GetText(2).SetText(remainTimeText, true);
			}
		}
	}

	protected void PlaySceneLevelSequence(string levelSequencePath, Action? startCallback = null)
	{
		if (SequencePlayer != null)
		{
			((UMovieSceneSequencePlayer)SequencePlayer).Stop();
			SequencePlayer = null;
		}
		ResourceSystem.Instance.LoadAsync<ULevelSequence>(levelSequencePath, (Action<ULevelSequence, string>)((ULevelSequence? levelSequence, string _) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Expected Obj, but got Unknown
			if (ObjectUtils.IsValid((UObject)(object)levelSequence))
			{
				AActor val = ActorSystem.Instance.Spawn(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null);
				ALevelSequenceActor val2 = (ALevelSequenceActor)(object)((val is ALevelSequenceActor) ? val : null);
				val2.SetSequence(levelSequence);
				FMovieSceneSequencePlaybackSettings val3 = new FMovieSceneSequencePlaybackSettings();
				val3.bRestoreState = false;
				val3.bPauseAtEnd = true;
				val2.PlaybackSettings = val3;
				((AActor)val2).SetTickableWhenPaused(true);
				UKuroSequenceRuntimeFunctionLibrary.SetSequenceInUiScene((UMovieSceneSequence)(object)levelSequence, true);
				SequenceActor = val2;
				SequencePlayer = val2.SequencePlayer;
				SequenceActor.bOverrideInstanceData = true;
				UObject defaultInstanceData = SequenceActor.DefaultInstanceData;
				UObject obj = ((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
				FTransform transformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(RenderModuleController.Instance.GetKuroCurrentUiSceneTransform().Value);
				((UDefaultLevelSequenceInstanceData)obj).TransformOrigin = transformOrigin;
				((UMovieSceneSequencePlayer)SequencePlayer).PlayTo(new FMovieSceneSequencePlaybackParams
				{
					Frame = ((UMovieSceneSequencePlayer)SequencePlayer).GetEndTime().Time,
					MarkedFrame = "A",
					PositionType = (EMovieScenePositionType)2,
					UpdateMethod = (EUpdatePositionMethod)0
				});
				startCallback?.Invoke();
			}
		}), 100, MemoryTag);
	}

	private void PlayAutoRotate()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("WeaponRoot").Value, (ECollectActorType)1);
		WeaponHandle = new DreamLinkWeaponModelHandle(actorWithTag);
		int value = ConfigCommonParamById.GetIntConfig("DreamLinkModelRotateTime").Value;
		WeaponHandle.SetRotateParam(value);
		WeaponHandle.StartRotate();
	}
}

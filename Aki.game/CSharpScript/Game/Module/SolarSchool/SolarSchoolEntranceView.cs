using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEntranceView : UiTickViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int LimitTimeRewardBtn = 1;

		public const int NormalRewardBtn = 2;

		public const int ContinueBtn = 3;

		public const int StartBtn = 4;

		public const int LookBackBtn = 5;

		public const int GalleryBtn = 6;

		public const int MainSpine = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadMainSpineAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolEntranceView _003C_003E4__this;

		private USpineSkeletonAnimationComponent _003Cspine_003E5__2;

		private UUIItem _003CspineItem_003E5__3;

		private string _003CatlasPath_003E5__4;

		private string _003CskeletonDataPath_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolEntranceView solarSchoolEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0285;
				}
				_003Cspine_003E5__2 = solarSchoolEntranceView.GetSpine(7);
				if (_003Cspine_003E5__2 == null || !((UnrealObject)_003Cspine_003E5__2).IsValid())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("view", solarSchoolEntranceView.GetType().Name);
					buffer[1] = ("index", 7);
					instance.Error((ELogModule)352, (ELogAuthor)79, "第二索拉学院入口缺少 Spine 组件", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					((UActorComponent)_003Cspine_003E5__2).SetActive(false, false);
					AActor owner = ((UActorComponent)_003Cspine_003E5__2).GetOwner();
					UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
					_003CspineItem_003E5__3 = (UUIItem)(object)((obj is UUIItem) ? obj : null);
					if (_003CspineItem_003E5__3 == null || !((UnrealObject)_003CspineItem_003E5__3).IsValid())
					{
						Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "第二索拉学院入口 Spine 缺少 UI 节点", new ReadOnlySpan<(string, object)>(("view", (object)solarSchoolEntranceView.GetType().Name)));
					}
					else
					{
						_003CspineItem_003E5__3.SetUIActive(false);
						bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
						string text = (flag ? "SolarSchoolMainSpineMaleAtlas" : "SolarSchoolMainSpineFemaleAtlas");
						string text2 = (flag ? "SolarSchoolMainSpineMaleData" : "SolarSchoolMainSpineFemaleData");
						_003CatlasPath_003E5__4 = UiResourceConfig.Instance.GetResourcePath(text);
						_003CskeletonDataPath_003E5__5 = UiResourceConfig.Instance.GetResourcePath(text2);
						if (!string.IsNullOrEmpty(_003CatlasPath_003E5__4) && !string.IsNullOrEmpty(_003CskeletonDataPath_003E5__5))
						{
							UniTask val2 = solarSchoolEntranceView.SetSpineAssetByPath(_003CatlasPath_003E5__4, _003CskeletonDataPath_003E5__5, _003Cspine_003E5__2);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadMainSpineAsync_003Ed__23>(ref val, ref this);
								return;
							}
							goto IL_0285;
						}
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
						buffer2[0] = ("view", solarSchoolEntranceView.GetType().Name);
						buffer2[1] = ("atlasResourceId", text);
						buffer2[2] = ("skeletonDataResourceId", text2);
						instance2.Error((ELogModule)352, (ELogAuthor)79, "第二索拉学院入口 Spine 未配置资源", (ReadOnlySpan<(string, object)>)buffer2);
					}
				}
				goto end_IL_000e;
				IL_0285:
				val.GetResult();
				if (!solarSchoolEntranceView.WaitToDestroy && !solarSchoolEntranceView.IsDestroyOrDestroying && ((UnrealObject)_003Cspine_003E5__2).IsValid() && ((UnrealObject)_003CspineItem_003E5__3).IsValid())
				{
					if (((USpineSkeletonComponent)_003Cspine_003E5__2).Atlas == null || !((UnrealObject)((USpineSkeletonComponent)_003Cspine_003E5__2).Atlas).IsValid() || ((USpineSkeletonComponent)_003Cspine_003E5__2).SkeletonData == null || !((UnrealObject)((USpineSkeletonComponent)_003Cspine_003E5__2).SkeletonData).IsValid())
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
						buffer3[0] = ("view", solarSchoolEntranceView.GetType().Name);
						buffer3[1] = ("atlasPath", _003CatlasPath_003E5__4);
						buffer3[2] = ("skeletonDataPath", _003CskeletonDataPath_003E5__5);
						instance3.Error((ELogModule)352, (ELogAuthor)79, "第二索拉学院入口 Spine 资源加载失败", (ReadOnlySpan<(string, object)>)buffer3);
					}
					else if (!((USpineSkeletonComponent)_003Cspine_003E5__2).HasAnimation("idle"))
					{
						Log instance4 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
						buffer4[0] = ("view", solarSchoolEntranceView.GetType().Name);
						buffer4[1] = ("skeletonDataPath", _003CskeletonDataPath_003E5__5);
						buffer4[2] = ("animation", "idle");
						instance4.Error((ELogModule)352, (ELogAuthor)79, "第二索拉学院入口 Spine 缺少动画", (ReadOnlySpan<(string, object)>)buffer4);
					}
					else
					{
						_003Cspine_003E5__2.ClearTracks();
						((USpineSkeletonComponent)_003Cspine_003E5__2).SetToSetupPose();
						_003Cspine_003E5__2.SetAnimation(0, "idle", true);
						_003Cspine_003E5__2.SetTimeScale(1f);
						((UActorComponent)_003Cspine_003E5__2).SetActive(true, false);
						_003CspineItem_003E5__3.SetUIActive(true);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cspine_003E5__2 = null;
				_003CspineItem_003E5__3 = null;
				_003CatlasPath_003E5__4 = null;
				_003CskeletonDataPath_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cspine_003E5__2 = null;
			_003CspineItem_003E5__3 = null;
			_003CatlasPath_003E5__4 = null;
			_003CskeletonDataPath_003E5__5 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolEntranceView solarSchoolEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask> { solarSchoolEntranceView.LoadMainSpineAsync() };
					solarSchoolEntranceView.CaptionItem = new SolarSchoolCaptionItem();
					list.Add(solarSchoolEntranceView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolEntranceView.GetItem(0)).GetOwner()));
					solarSchoolEntranceView.CaptionItem.SetNavCallbacks(solarSchoolEntranceView.CloseSelf, solarSchoolEntranceView.CloseSelf);
					solarSchoolEntranceView.LimitTimeRewardButtonItem = new SolarSchoolEntranceBtnItem();
					list.Add(solarSchoolEntranceView.LimitTimeRewardButtonItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolEntranceView.GetItem(1)).GetOwner()));
					solarSchoolEntranceView.LimitTimeRewardButtonItem.SetClickCallback(solarSchoolEntranceView.LimitTimeRewardBtnClick);
					solarSchoolEntranceView.NormalRewardButtonItem = new SolarSchoolEntranceBtnItem();
					list.Add(solarSchoolEntranceView.NormalRewardButtonItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolEntranceView.GetItem(2)).GetOwner()));
					solarSchoolEntranceView.NormalRewardButtonItem.SetClickCallback(solarSchoolEntranceView.NormalRewardBtnClick);
					solarSchoolEntranceView.StartBtnItem = new SolarSchoolBtnItem();
					list.Add(solarSchoolEntranceView.StartBtnItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolEntranceView.GetItem(4)).GetOwner()));
					solarSchoolEntranceView.StartBtnItem.SetClickCallback(solarSchoolEntranceView.StartBtnClick);
					solarSchoolEntranceView.ContinueBtnItem = new SolarSchoolBtnItem();
					list.Add(solarSchoolEntranceView.ContinueBtnItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolEntranceView.GetItem(3)).GetOwner()));
					solarSchoolEntranceView.ContinueBtnItem.SetClickCallback(solarSchoolEntranceView.ContinueBtnClick);
					solarSchoolEntranceView.LookBackBtnItem = new SolarSchoolEntranceBtnItem();
					list.Add(solarSchoolEntranceView.LookBackBtnItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolEntranceView.GetItem(5)).GetOwner()));
					solarSchoolEntranceView.LookBackBtnItem.SetClickCallback(solarSchoolEntranceView.LookBackBtnClick);
					solarSchoolEntranceView.GalleryBtnItem = new SolarSchoolEntranceBtnItem();
					list.Add(solarSchoolEntranceView.GalleryBtnItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolEntranceView.GetItem(6)).GetOwner()));
					solarSchoolEntranceView.GalleryBtnItem.SetClickCallback(solarSchoolEntranceView.GalleryBtnClick);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val2, ref this);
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

	private const string MainSpineAnimation = "idle";

	private SolarSchoolActivityData? ActivityData;

	private SolarSchoolCaptionItem? CaptionItem;

	private SolarSchoolEntranceBtnItem? LimitTimeRewardButtonItem;

	private SolarSchoolEntranceBtnItem? NormalRewardButtonItem;

	private SolarSchoolBtnItem? StartBtnItem;

	private SolarSchoolEntranceBtnItem? GalleryBtnItem;

	private SolarSchoolEntranceBtnItem? LookBackBtnItem;

	private SolarSchoolBtnItem? ContinueBtnItem;

	private bool IsRequestingLoad;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(USpineSkeletonAnimationComponent))
		};
	}

	private void GalleryBtnClick()
	{
		if (!ActivityData.IsUnlockGallery)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchoolCollectionUnlocked");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolGalleryView);
		}
	}

	private void ContinueBtnClick()
	{
		if (ActivityData.GetSavePreview(0) == null)
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
		}
		else if (!IsEnteringGame())
		{
			IsRequestingLoad = true;
			SolarSchoolController.Instance.RequestLoad(ActivityData.Id, 0, OnLoadResopnse, () =>
			{
				SolarSchoolModel.Instance.OpenLoadingView();
			});
		}
	}

	private void OnLoadResopnse(bool success)
	{
		IsRequestingLoad = false;
		if (!success && SolarSchoolModel.Instance.IsLoadingViewOpen())
		{
			SolarSchoolModel.Instance.CloseLoadingView();
		}
	}

	private bool IsEnteringGame()
	{
		if (!IsRequestingLoad)
		{
			return SolarSchoolGamePlayModel.Instance.IsInGamePlay;
		}
		return true;
	}

	private void StartBtnClick()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
			return;
		}
		ActivityData.ClearStartBtnRedDot();
		StartBtnItem.SetRedDotVisible(bVisible: false);
		if (ActivityData.GetSavePreview(0) == null)
		{
			StartNewGame();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SolarSchoolNewGameOverwriteConfirm);
		confirmBoxDataNew.FunctionMap[2] = StartNewGame;
		if (!ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 新游戏覆盖存档确认框弹出失败，检查 ConfirmBox 配表", new ReadOnlySpan<(string, object)>(("configId", (object)713)));
		}
	}

	private void StartNewGame()
	{
		if (!IsEnteringGame())
		{
			SolarSchoolController.Instance.StartGame(ActivityData.Id);
		}
	}

	private void LookBackBtnClick()
	{
		SolarSchoolSaveViewParam param = new SolarSchoolSaveViewParam(ActivityData.Id, ESolarSchoolSaveViewMode.Load);
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolSaveView, param);
	}

	private void NormalRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolNormalRewardView, ActivityData);
	}

	private void LimitTimeRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolLimitTimeRewardView, ActivityData);
	}

	public SolarSchoolEntranceView(UiViewInfo info)
		: base(info)
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadMainSpineAsync_003Ed__23))]
	private UniTask LoadMainSpineAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMainSpineAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMainSpineAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ActivityData = SolarSchoolModel.Instance.GetCurrentActivityData();
		CaptionItem.SetCloseVisible(visible: true);
		SolarSchoolCaptionItem? captionItem = CaptionItem;
		Activity value = ActivityData.LocalConfig.Value;
		captionItem.SetHelpGroupId(value.HelpId);
	}

	protected override void OnBeforeShow()
	{
		ActivityData.ClearGoEntranceRedDot();
		RefreshReddot();
		RefreshContinueBtn();
		RefreshRewardBtnNum();
		RefreshGalleryBtnNum();
		RefreshTimeText();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolGalleryUpdate, (Action)OnGalleryUpdate);
		EventSystem.Instance.Add(EEventName.SolarSchoolRewardTaskUpdate, (Action)OnRewardTaskUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolGalleryUpdate, (Action)OnGalleryUpdate);
		EventSystem.Instance.Remove(EEventName.SolarSchoolRewardTaskUpdate, (Action)OnRewardTaskUpdate);
	}

	private void OnGalleryUpdate()
	{
		RefreshReddot();
		RefreshGalleryBtnNum();
	}

	private void OnRewardTaskUpdate()
	{
		RefreshReddot();
		RefreshRewardBtnNum();
	}

	private void RefreshContinueBtn()
	{
		bool flag = ActivityData.GetSavePreview(0) == null;
		ContinueBtnItem.SetUiActive(!flag);
	}

	private void RefreshRewardBtnNum()
	{
		SolarSchoolActivityData activityData = ActivityData;
		LimitTimeRewardButtonItem.SetNumText(activityData.GetAllFinishTaskNumTextByType((SolarSchoolTaskType)1));
		NormalRewardButtonItem.SetNumText(activityData.GetAllFinishTaskNumTextByType((SolarSchoolTaskType)0));
	}

	private void RefreshGalleryBtnNum()
	{
		GalleryBtnItem.SetNumText(ActivityData.GetAllGalleryNumTextByType(SolarSchoolGalleryType.Ending));
	}

	private void RefreshReddot()
	{
		LimitTimeRewardButtonItem.SetRedDotVisible(ActivityData.HasLimitTimeReward());
		NormalRewardButtonItem.SetRedDotVisible(ActivityData.GetTaskHasReward((SolarSchoolTaskType)0));
		GalleryBtnItem.SetRedDotVisible(ActivityData.HasAnyGalleryRedDot());
		StartBtnItem.SetRedDotVisible(ActivityData.GetStartBtnRedDotState());
		ContinueBtnItem.SetRedDotVisible(ActivityData.GetSavePreview(0) != null);
	}

	protected override void OnTick(float delta)
	{
		RefreshTimeText();
	}

	private void RefreshTimeText()
	{
		bool flag = ActivityData?.CheckIfInRewardTime() ?? false;
		LimitTimeRewardButtonItem?.SetUiActive(flag);
		if (flag)
		{
			var (flag2, timeText, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityData, "{0}");
			if (flag2)
			{
				LimitTimeRewardButtonItem?.SetTimeText(timeText);
			}
			LimitTimeRewardButtonItem?.SetTimeTextVisible(flag2);
		}
	}
}

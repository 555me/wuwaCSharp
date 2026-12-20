using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolActivityView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int ItemCommonInfo = 0;

		public const int GoGalleryBtn = 1;

		public const int GalleryText = 2;

		public const int GalleryNumText = 3;

		public const int GalleryLockPanel = 4;

		public const int LimitTimeRewardBtn = 5;

		public const int NormalRewardBtn = 6;

		public const int GalleryValueText = 7;

		public const int MainSpine = 8;

		public const int GoGalleryRedDot = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadMainSpineAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolActivityView _003C_003E4__this;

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
			SolarSchoolActivityView solarSchoolActivityView = _003C_003E4__this;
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
				_003Cspine_003E5__2 = solarSchoolActivityView.GetSpine(8);
				if (_003Cspine_003E5__2 == null || !((UnrealObject)_003Cspine_003E5__2).IsValid())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("view", solarSchoolActivityView.GetType().Name);
					buffer[1] = ("index", 8);
					instance.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院入口缺少 Spine 组件", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					((UActorComponent)_003Cspine_003E5__2).SetActive(false, false);
					AActor owner = ((UActorComponent)_003Cspine_003E5__2).GetOwner();
					UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
					_003CspineItem_003E5__3 = (UUIItem)(object)((obj is UUIItem) ? obj : null);
					if (_003CspineItem_003E5__3 == null || !((UnrealObject)_003CspineItem_003E5__3).IsValid())
					{
						Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院入口 Spine 缺少 UI 节点", new ReadOnlySpan<(string, object)>(("view", (object)solarSchoolActivityView.GetType().Name)));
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
							UniTask val2 = solarSchoolActivityView.SetSpineAssetByPath(_003CatlasPath_003E5__4, _003CskeletonDataPath_003E5__5, _003Cspine_003E5__2);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadMainSpineAsync_003Ed__14>(ref val, ref this);
								return;
							}
							goto IL_0285;
						}
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
						buffer2[0] = ("view", solarSchoolActivityView.GetType().Name);
						buffer2[1] = ("atlasResourceId", text);
						buffer2[2] = ("skeletonDataResourceId", text2);
						instance2.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院入口 Spine 未配置资源", (ReadOnlySpan<(string, object)>)buffer2);
					}
				}
				goto end_IL_000e;
				IL_0285:
				val.GetResult();
				if (!solarSchoolActivityView.WaitToDestroy && !solarSchoolActivityView.IsDestroyOrDestroying && ((UnrealObject)_003Cspine_003E5__2).IsValid() && ((UnrealObject)_003CspineItem_003E5__3).IsValid())
				{
					if (((USpineSkeletonComponent)_003Cspine_003E5__2).Atlas == null || !((UnrealObject)((USpineSkeletonComponent)_003Cspine_003E5__2).Atlas).IsValid() || ((USpineSkeletonComponent)_003Cspine_003E5__2).SkeletonData == null || !((UnrealObject)((USpineSkeletonComponent)_003Cspine_003E5__2).SkeletonData).IsValid())
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
						buffer3[0] = ("view", solarSchoolActivityView.GetType().Name);
						buffer3[1] = ("atlasPath", _003CatlasPath_003E5__4);
						buffer3[2] = ("skeletonDataPath", _003CskeletonDataPath_003E5__5);
						instance3.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院入口 Spine 资源加载失败", (ReadOnlySpan<(string, object)>)buffer3);
					}
					else if (!((USpineSkeletonComponent)_003Cspine_003E5__2).HasAnimation("start") || !((USpineSkeletonComponent)_003Cspine_003E5__2).HasAnimation("idle"))
					{
						Log instance4 = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
						buffer4[0] = ("view", solarSchoolActivityView.GetType().Name);
						buffer4[1] = ("skeletonDataPath", _003CskeletonDataPath_003E5__5);
						buffer4[2] = ("startAnimation", "start");
						buffer4[3] = ("idleAnimation", "idle");
						instance4.Error((ELogModule)355, (ELogAuthor)79, "第二索拉学院入口 Spine 缺少动画", (ReadOnlySpan<(string, object)>)buffer4);
					}
					else
					{
						solarSchoolActivityView.IsMainSpineReady = true;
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolActivityView solarSchoolActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask> { solarSchoolActivityView.LoadMainSpineAsync() };
					solarSchoolActivityView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					solarSchoolActivityView.CommonInfoPanel.SetData(solarSchoolActivityView.ActivityData);
					list.Add(solarSchoolActivityView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)solarSchoolActivityView.GetItem(0)).GetOwner()));
					solarSchoolActivityView.CommonInfoPanel.SetClickFunc(solarSchoolActivityView.OnConfirmBtnClick);
					solarSchoolActivityView.PanelGalleryLock = new FunctionalPanelConditionLock();
					list.Add(solarSchoolActivityView.PanelGalleryLock.CreateThenShowByActorAsync(((UActorComponent)solarSchoolActivityView.GetItem(4)).GetOwner()));
					solarSchoolActivityView.LimitTimeRewardButtonItem = new SolarSchoolEntranceBtnItem();
					list.Add(solarSchoolActivityView.LimitTimeRewardButtonItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolActivityView.GetItem(5)).GetOwner()));
					solarSchoolActivityView.LimitTimeRewardButtonItem.SetClickCallback(solarSchoolActivityView.LimitTimeRewardBtnClick);
					solarSchoolActivityView.NormalRewardButtonItem = new SolarSchoolEntranceBtnItem();
					list.Add(solarSchoolActivityView.NormalRewardButtonItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolActivityView.GetItem(6)).GetOwner()));
					solarSchoolActivityView.NormalRewardButtonItem.SetClickCallback(solarSchoolActivityView.NormalRewardBtnClick);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				solarSchoolActivityView.CommonInfoPanel.SetBtnText("SolarSchoolGo");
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

	private const string MainSpineStartAnimation = "start";

	private const string MainSpineIdleAnimation = "idle";

	private const string BGM_EVENT = "play_ui_music_solarschool_lobby";

	private SolarSchoolActivityData? ActivityData;

	private ActivitySubViewGeneralInfo? CommonInfoPanel;

	private FunctionalPanelConditionLock? PanelGalleryLock;

	private SolarSchoolEntranceBtnItem? LimitTimeRewardButtonItem;

	private SolarSchoolEntranceBtnItem? NormalRewardButtonItem;

	private bool IsMainSpineReady;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(GoGalleryBtnClick)) };
	}

	protected override void OnSetData()
	{
		ActivityData = (SolarSchoolActivityData)ActivityBaseData;
	}

	public override string GetBgm()
	{
		return "play_ui_music_solarschool_lobby";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadMainSpineAsync_003Ed__14))]
	private UniTask LoadMainSpineAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMainSpineAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMainSpineAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override UniTask OnBeforeShowSelfAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PlayMainSpineStartAnimation();
		return UniTask.CompletedTask;
	}

	private void PlayMainSpineStartAnimation()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (IsMainSpineReady)
		{
			USpineSkeletonAnimationComponent spine = GetSpine(8);
			object obj;
			if (spine == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)spine).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
			}
			UUIItem val = (UUIItem)((obj is UUIItem) ? obj : null);
			if (spine != null && ((UnrealObject)spine).IsValid() && val != null && ((UnrealObject)val).IsValid())
			{
				spine.ClearTracks();
				((USpineSkeletonComponent)spine).SetToSetupPose();
				spine.SetAnimation(0, "start", false);
				spine.AddAnimation(0, "idle", true, 0f);
				spine.SetTimeScale(1f);
				((UActorComponent)spine).SetActive(true, false);
				val.SetUIActive(true);
			}
		}
	}

	protected override void OnRefreshView()
	{
		RefreshCommonInfoPanel();
		RefreshGalleryLockPanel();
		RefreshReddot();
		RefreshRewardBtnNum();
	}

	private void NormalRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolNormalRewardView, ActivityData);
	}

	private void LimitTimeRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolLimitTimeRewardView, ActivityData);
	}

	private void GoGalleryBtnClick()
	{
		if (ActivityData.IsUnlockGallery)
		{
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolGalleryView);
		}
	}

	private void OnConfirmBtnClick(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityData, EUiViewName.SolarSchoolEntranceView);
	}

	private void RefreshCommonInfoPanel()
	{
		CommonInfoPanel?.RefreshView();
		CommonInfoPanel?.SetFunctionRedDotVisible(ActivityData.GetGoEntranceRedDotState());
	}

	private void RefreshRewardBtnNum()
	{
		SolarSchoolActivityData activityData = ActivityData;
		LimitTimeRewardButtonItem.SetNumText(activityData.GetAllFinishTaskNumTextByType((SolarSchoolTaskType)1));
		NormalRewardButtonItem.SetNumText(activityData.GetAllFinishTaskNumTextByType((SolarSchoolTaskType)0));
	}

	private void RefreshGalleryLockPanel()
	{
		if (PanelGalleryLock != null)
		{
			bool isUnlockGallery = ActivityData.IsUnlockGallery;
			PanelGalleryLock.SetActive(!isUnlockGallery);
			((UUISelectableComponent)GetButton(1)).SetSelfInteractive(isUnlockGallery);
			int galleryTotalNumByType = ActivityData.GetGalleryTotalNumByType(SolarSchoolGalleryType.Ending);
			int galleryUnlockNumByType = ActivityData.GetGalleryUnlockNumByType(SolarSchoolGalleryType.Ending);
			GetText(7).SetText(galleryTotalNumByType.ToString(), true);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(3), "SolarSchool_tujianNum0", new _003C_003Ez__ReadOnlySingleElementList<object>(galleryUnlockNumByType));
		}
	}

	private void RefreshReddot()
	{
		bool firstOpenRedDotState = ActivityData.GetFirstOpenRedDotState();
		LimitTimeRewardButtonItem.SetRedDotVisible(firstOpenRedDotState || ActivityData.HasLimitTimeReward());
		NormalRewardButtonItem.SetRedDotVisible(firstOpenRedDotState || ActivityData.GetTaskHasReward((SolarSchoolTaskType)0));
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(ActivityData.GetGalleryHasReward(SolarSchoolGalleryType.Ending));
		}
	}

	private void OnRefreshActivityRedDot(int id)
	{
		if (id == ActivityData.Id)
		{
			CommonInfoPanel?.SetFunctionRedDotVisible(ActivityData.GetGoEntranceRedDotState());
			RefreshGalleryLockPanel();
			RefreshReddot();
			RefreshRewardBtnNum();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshActivityRedDot));
	}

	protected override void OnBeforeHide()
	{
		ActivityData?.ClearFirstOpenRedDot();
	}

	protected override UniTask OnBeforeHideSelfAsync()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ActivityData?.ClearFirstOpenRedDot();
		return UniTask.CompletedTask;
	}

	protected override void OnTimer(float delta)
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

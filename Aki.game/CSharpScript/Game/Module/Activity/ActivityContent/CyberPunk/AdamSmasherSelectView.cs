using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class AdamSmasherSelectView : UiViewBase
{
	private enum EComponent
	{
		Caption,
		StageList,
		SpStageItem,
		RemainTimeText,
		BossNameText,
		BossLevelText,
		BuffTitleText,
		BuffDescScroll,
		BuffDescText,
		RecordTitleText,
		RecordValueText,
		RewardScroll,
		RewardItem,
		ChallengeButton,
		LockButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadStageModel_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdamSmasherSelectView _003C_003E4__this;

		public EdgeRunnerLordGym stageConfig;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Expected Obj, but got Unknown
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdamSmasherSelectView adamSmasherSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e2;
				}
				AdamSmasherSelectView adamSmasherSelectView2 = _003C_003E4__this;
				EdgeRunnerLordGym stageConfig = this.stageConfig;
				int meshId = stageConfig.MeshId;
				SkeletalObserverHandle adamSmasherSkeletalHandle = UiSceneManager.Instance.GetAdamSmasherSkeletalHandle();
				if (adamSmasherSkeletalHandle?.Model != null && meshId > 0)
				{
					UiModelBase model = adamSmasherSkeletalHandle.Model;
					UiModelDataComponent uiModelDataComponent = model.CheckGetComponent<UiModelDataComponent>();
					UiModelLoadComponent loadComponent = model.CheckGetComponent<UiModelLoadComponent>();
					UiModelActorComponent actorComponent = model.CheckGetComponent<UiModelActorComponent>();
					UiModelAnimationComponent animationComponent = model.CheckGetComponent<UiModelAnimationComponent>();
					if (uiModelDataComponent != null && loadComponent != null && actorComponent != null && animationComponent != null)
					{
						string materialControllerPath = stageConfig.MaterialController ?? "";
						if (uiModelDataComponent.ModelConfigId != meshId)
						{
							string standAnimPath = stageConfig.StandAnim ?? "";
							List<string> list = new List<string>();
							if (!StringUtils.IsBlank(standAnimPath))
							{
								list.Add(standAnimPath);
							}
							if (!StringUtils.IsBlank(materialControllerPath))
							{
								list.Add(materialControllerPath);
							}
							CustomPromise customPromise = new CustomPromise();
							loadComponent.LoadModelByModelId(meshId, waitMeshStreaming: true, () =>
							{
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								adamSmasherSelectView2.ApplyModelTransform(stageConfig, actorComponent);
								if (!StringUtils.IsBlank(standAnimPath))
								{
									UObject? loadedResource = loadComponent.GetLoadedResource(standAnimPath);
									UAnimationAsset val2 = (UAnimationAsset)(object)((loadedResource is UAnimationAsset) ? loadedResource : null);
									if (val2 != null)
									{
										animationComponent.PlayAnimation(val2);
									}
									else
									{
										Log instance = Log.Instance;
										_003C_003Ey__InlineArray2<(string, object)> buffer = default;
										buffer[0] = ("StageId", stageConfig.Id);
										buffer[1] = ("StandAnim", standAnimPath);
										instance.Error((ELogModule)199, (ELogAuthor)100, "[AdamSmasherSelectView] 待机动画预加载失败", (ReadOnlySpan<(string, object)>)buffer);
									}
								}
								adamSmasherSelectView2.ApplyModelMaterialController(materialControllerPath, loadComponent);
								customPromise.SetResult();
							}, list);
							UniTask promise = customPromise.Promise;
							val = promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadStageModel_003Ed__34>(ref val, ref this);
								return;
							}
							goto IL_01e2;
						}
						adamSmasherSelectView.ApplyModelTransform(stageConfig, actorComponent);
						adamSmasherSelectView.ApplyModelMaterialController(materialControllerPath, loadComponent);
					}
				}
				goto end_IL_000e;
				IL_01e2:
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdamSmasherSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdamSmasherSelectView adamSmasherSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					adamSmasherSelectView.CaptionItem = new PopupCaptionItem();
					adamSmasherSelectView.ChallengeButtonItem = new ButtonItem();
					adamSmasherSelectView.LockBtnItem = new AdamSmasherLockBtnPanel();
					adamSmasherSelectView.RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(adamSmasherSelectView.GetScrollViewWithScrollbar(11), adamSmasherSelectView.CreateRewardItem);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						adamSmasherSelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)adamSmasherSelectView.GetItem(0)).GetOwner()),
						adamSmasherSelectView.ChallengeButtonItem.CreateThenShowByActorAsync(((UActorComponent)((ULGUIBehaviour)adamSmasherSelectView.GetButton(13)).RootUIComp.Get()).GetOwner()),
						adamSmasherSelectView.LockBtnItem.CreateThenShowByActorAsync(((UActorComponent)adamSmasherSelectView.GetItem(14)).GetOwner())
					});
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
	private struct _003CRefreshStageScenePresentation_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdamSmasherSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdamSmasherSelectView adamSmasherSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				}
				Nullable selectedStageConfig = adamSmasherSelectView.GetSelectedStageConfig();
				if (selectedStageConfig.HasValue)
				{
					adamSmasherSelectView.RefreshSceneEffects(selectedStageConfig.Value);
					UniTask val2 = adamSmasherSelectView.LoadStageModel(selectedStageConfig.Value);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshStageScenePresentation_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_008f;
				}
				goto end_IL_000e;
				IL_008f:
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

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? ChallengeButtonItem;

	private AdamSmasherLockBtnPanel? LockBtnItem;

	private GenericLayout<AdamSmasherStageItem, IAdamSmasherStageItemData>? StageListLayout;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	private IReadOnlyList<EdgeRunnerLordGym> CachedStageList = Array.Empty<EdgeRunnerLordGym>();

	private int SelectedStageId = 1;

	private readonly List<int> SceneEffectHandleList = new List<int>();

	private readonly List<int> MaterialControllerHandleList = new List<int>();

	private readonly FTransformDouble CacheTransform;

	public AdamSmasherSelectView(UiViewInfo viewInfo)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		FRotator val = new FRotator(0f, 0f, 0f);
		FVectorDouble val2 = new FVectorDouble(0.0, 0.0, 0.0);
		FVectorDouble val3 = new FVectorDouble(1.0, 1.0, 1.0);
		FVector val4 = FVectorDouble.op_Implicit(ref val3);
		CacheTransform = new FTransformDouble(ref val, ref val2, ref val4);
		base._002Ector(viewInfo);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIScrollViewWithScrollbarComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIScrollViewWithScrollbarComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIItem))
		};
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

	protected override void OnStart()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		ActivityBaseData? activityBaseData = ActivityModel.Instance?.GetActivityById(CyberPunkController.Instance.CurrentActivityId);
		if (activityBaseData != null && activityBaseData.CheckIfClose() && AdamSmasherController.Instance.IsInAdamSmasherDungeon())
		{
			UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), (Action<bool>)((bool Result) =>
			{
				CloseMe();
			}));
		}
		CaptionItem.SetCloseCallBack(OnClickClose);
		CaptionItem.SetHelpCallBack(OnClickHelp);
		CaptionItem.SetHomeBtnShowState(state: true);
		ChallengeButtonItem.SetFunction(OnClickChallenge);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "AdamChallenge_Name");
		StageListLayout = new GenericLayout<AdamSmasherStageItem, IAdamSmasherStageItemData>((UUILayoutBase)(object)GetVerticalLayout(1), CreateStageItem);
		InitStageList();
		RefreshView();
		MarkBossEntranceFirstClicked();
	}

	private void MarkBossEntranceFirstClicked()
	{
		if (!LocalStorage.GetPlayer(ELocalStoragePlayerKey.CyberPunkBossEntranceFirstClicked, defaultValue: false))
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.CyberPunkBossEntranceFirstClicked, value: true);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, CyberPunkController.Instance.CurrentActivityId);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnBeforeDestroy()
	{
		ClearMaterialControllers();
		ClearSceneEffects("[AdamSmasherSelectView.OnBeforeDestroy]");
	}

	private void InitStageList()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		CachedStageList = CyberPunkConfig.Instance?.GetStageConfigList(CyberPunkController.Instance.CurrentActivityId) ?? Array.Empty<EdgeRunnerLordGym>();
		if (CachedStageList.Count == 0)
		{
			Log.Instance.Warn((ELogModule)199, (ELogAuthor)100, "[AdamSmasherSelectView] 关卡列表为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = 0;
		for (int num2 = CachedStageList.Count - 1; num2 >= 0; num2--)
		{
			EdgeRunnerLordGym val = CachedStageList[num2];
			if (AdamSmasherController.Instance.IsStageUnlocked(val.Id))
			{
				num = val.Id;
				break;
			}
		}
		if (num == 0 && CachedStageList.Count > 0)
		{
			EdgeRunnerLordGym val2 = CachedStageList[0];
			num = val2.Id;
		}
		SelectedStageId = num;
	}

	protected override void OnHandleLoadScene()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (!UiSceneManager.Instance.HasAdamSmasherSkeletalHandle())
		{
			UiSceneManager.Instance.InitAdamSmasherSkeletalHandle();
		}
		SkeletalObserverHandle adamSmasherSkeletalHandle = UiSceneManager.Instance.GetAdamSmasherSkeletalHandle();
		if (adamSmasherSkeletalHandle?.Model != null)
		{
			UiModelUtil.Instance.SetTransformByTag(adamSmasherSkeletalHandle.Model, "MonsterCase");
		}
		UniTaskExtensions.Forget(RefreshStageScenePresentation());
	}

	protected override void OnHandleReleaseScene()
	{
		ClearMaterialControllers();
		ClearSceneEffects("[AdamSmasherSelectView.OnHandleReleaseScene]");
		UiSceneManager.Instance.DestroyAdamSmasherSkeletalHandle();
	}

	private void RefreshView()
	{
		RefreshStageList();
		RefreshSelectedStage();
		RefreshRemainTime();
	}

	private void RefreshStageList()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		List<IAdamSmasherStageItemData> list = new List<IAdamSmasherStageItemData>();
		for (int i = 0; i < CachedStageList.Count; i++)
		{
			EdgeRunnerLordGym val = CachedStageList[i];
			list.Add(new AdamSmasherStageItemData
			{
				StageId = val.Id,
				IndexText = (i + 1).ToString(),
				Name = (val.Title ?? ""),
				IsUnlocked = AdamSmasherController.Instance.IsStageUnlocked(val.Id),
				IsHard = (val.IsHard == 1)
			});
		}
		StageListLayout.RefreshByData(list, () =>
		{
			RefreshAllStageToggleState();
		});
	}

	private void RefreshSelectedStage()
	{
		RefreshRightPanel();
	}

	private void RefreshRightPanel()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = CyberPunkConfig.Instance?.GetStageConfig(SelectedStageId);
		if (!val.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		EdgeRunnerLordGym value = val.Value;
		instance.SetLocalTextNew(text, "AdamChallenge_Level", new _003C_003Ez__ReadOnlySingleElementList<object>(value.Level));
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(6);
		value = val.Value;
		instance2.SetLocalTextNew(text2, value.Title);
		value = val.Value;
		if (value.BuffNumLength > 0)
		{
			value = val.Value;
			string[] array = new string[value.BuffNumLength];
			for (int i = 0; i < array.Length; i++)
			{
				int num = i;
				value = val.Value;
				array[num] = value.BuffNum(i);
			}
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(8);
			value = val.Value;
			instance3.SetLocalTextNew(text3, value.BuffDesc, array);
		}
		else
		{
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text4 = GetText(8);
			value = val.Value;
			instance4.SetLocalTextNew(text4, value.BuffDesc);
		}
		string stageRecordText = AdamSmasherController.Instance.GetStageRecordText(SelectedStageId);
		if (!string.IsNullOrEmpty(stageRecordText))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "AdamChallenge_BestScore");
			GetText(10).SetText(stageRecordText, true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "NoPassRecord");
			GetText(10).SetText("", true);
		}
		RefreshRewardList();
		RefreshChallengeButtonState();
	}

	private void RefreshRewardList()
	{
		List<TItem> selectedStageRewardPreview = AdamSmasherController.Instance.GetSelectedStageRewardPreview(SelectedStageId);
		if (selectedStageRewardPreview != null && selectedStageRewardPreview.Count > 0)
		{
			RewardScroll.RefreshByData(selectedStageRewardPreview);
		}
	}

	private void RefreshChallengeButtonState()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		bool flag = AdamSmasherController.Instance.IsStageUnlocked(SelectedStageId);
		ChallengeButtonItem?.SetEnableClick(flag);
		UUIButtonComponent? button = GetButton(13);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		LockBtnItem?.SetUiActive(!flag);
	}

	private void RefreshRemainTime()
	{
		string text = CyberPunkController.Instance?.GetTimeVisibleAndRemainTimeText();
		if (!string.IsNullOrEmpty(text))
		{
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
	}

	private void RefreshAllStageToggleState()
	{
		List<AdamSmasherStageItem> list = StageListLayout?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (AdamSmasherStageItem item in list)
		{
			item.SetToggleActive(item.GetStageId() == SelectedStageId);
		}
	}

	public void ChangeStageId(int stageId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		SelectedStageId = stageId;
		RefreshAllStageToggleState();
		RefreshSelectedStage();
		UniTaskExtensions.Forget(RefreshStageScenePresentation());
	}

	[AsyncStateMachine(typeof(_003CRefreshStageScenePresentation_003Ed__31))]
	private UniTask RefreshStageScenePresentation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshStageScenePresentation_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshStageScenePresentation_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private Nullable GetSelectedStageConfig()
	{
		return CyberPunkConfig.Instance?.GetStageConfig(SelectedStageId);
	}

	private void RefreshSceneEffects(EdgeRunnerLordGym stageConfig)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		string text = stageConfig.LordUISceneEffect ?? "";
		ClearSceneEffects("[AdamSmasherSelectView.RefreshSceneEffects]");
		if (!StringUtils.IsBlank(text))
		{
			SceneEffectHandleList.Add(EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(CacheTransform), text, "AdamSmasherSceneEffect", null, EEffectType.UiScene3D));
		}
	}

	[AsyncStateMachine(typeof(_003CLoadStageModel_003Ed__34))]
	private UniTask LoadStageModel(EdgeRunnerLordGym stageConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadStageModel_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.stageConfig = stageConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadStageModel_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyModelTransform(EdgeRunnerLordGym stageConfig, UiModelActorComponent actorComponent)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		float[] locationArray = stageConfig.GetLocationArray();
		float[] rotatorArray = stageConfig.GetRotatorArray();
		float[] zoomArray = stageConfig.GetZoomArray();
		if (locationArray != null && rotatorArray != null && zoomArray != null && locationArray.Length >= 3 && rotatorArray.Length >= 3 && zoomArray.Length >= 3)
		{
			FRotator val = new FRotator(rotatorArray[0], rotatorArray[1], rotatorArray[2]);
			FVector val2 = new FVector(locationArray[0], locationArray[1], locationArray[2]);
			FVector val3 = new FVector(zoomArray[0], zoomArray[1], zoomArray[2]);
			FTransform newTransform = new FTransform(ref val, ref val2, ref val3);
			FHitResult sweepHitResult = new FHitResult();
			actorComponent.SetAllMeshComponentRelativeTransform(newTransform, bSweep: false, ref sweepHitResult);
		}
	}

	private void ApplyModelMaterialController(string materialControllerPath, UiModelLoadComponent loadComponent)
	{
		ClearMaterialControllers();
		if (StringUtils.IsBlank(materialControllerPath))
		{
			return;
		}
		UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = UiSceneManager.Instance.GetAdamSmasherSkeletalHandle()?.Model?.CheckGetComponent<UiModelRenderingMaterialComponent>();
		if (!(loadComponent.GetLoadedResource(materialControllerPath) is PD_CharacterControllerData_C data))
		{
			Log.Instance.Warn((ELogModule)199, (ELogAuthor)100, "[AdamSmasherSelectView] 材质控制器加载失败", new ReadOnlySpan<(string, object)>(("MaterialController", (object)materialControllerPath)));
			return;
		}
		int? num = uiModelRenderingMaterialComponent?.AddRenderingMaterialByData(data);
		if (num.HasValue)
		{
			MaterialControllerHandleList.Add(num.Value);
		}
	}

	private void ClearSceneEffects(string reason)
	{
		foreach (int sceneEffectHandle in SceneEffectHandleList)
		{
			if (EffectSystem.Instance.IsValid(sceneEffectHandle))
			{
				EffectSystem.Instance.StopEffectById(sceneEffectHandle, reason, immediately: true);
			}
		}
		SceneEffectHandleList.Clear();
	}

	private void ClearMaterialControllers()
	{
		if (MaterialControllerHandleList.Count <= 0)
		{
			return;
		}
		UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = UiSceneManager.Instance.GetAdamSmasherSkeletalHandle()?.Model?.CheckGetComponent<UiModelRenderingMaterialComponent>();
		foreach (int materialControllerHandle in MaterialControllerHandleList)
		{
			uiModelRenderingMaterialComponent?.RemoveRenderingMaterial(materialControllerHandle);
		}
		MaterialControllerHandleList.Clear();
	}

	private void OnClickChallenge(int a)
	{
		UiManager.Instance.OpenView(EUiViewName.AdamSmasherFormationView, SelectedStageId);
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(0);
	}

	private void OnClickClose()
	{
		if (AdamSmasherController.Instance.IsInAdamSmasherDungeon())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CyberPunkExitDungeonConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), (Action<bool>)((bool Result) =>
				{
					CloseMe();
				}));
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			CloseMe();
		}
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (closeActivities.Contains(CyberPunkController.Instance.CurrentActivityId))
		{
			if (AdamSmasherController.Instance.IsInAdamSmasherDungeon())
			{
				UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
			}
			else
			{
				ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "BackToBattleViewBtn")
		{
			UActorComponent componentInChildren = ULGUIBPLibrary.GetComponentInChildren(GetRootActor(), TSubclassOf<UActorComponent>.op_Implicit(TsUiHomeHelper.StaticClass()), false);
			AActor val = ((componentInChildren != null) ? componentInChildren.GetOwner() : null);
			if (val == null)
			{
				return null;
			}
			UActorComponent componentInChildren2 = ULGUIBPLibrary.GetComponentInChildren(val, TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()), false);
			UActorComponent obj = ((componentInChildren2 is UUIButtonComponent) ? componentInChildren2 : null);
			UUIItem val2 = ((obj != null) ? ((ULGUIBehaviour)obj).GetRootComponent() : null);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		return null;
	}

	private AdamSmasherStageItem CreateStageItem()
	{
		return new AdamSmasherStageItem();
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => AdamSmasherController.Instance.IsStageCleared(SelectedStageId)
		};
	}
}

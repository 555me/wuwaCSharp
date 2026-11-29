using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueMainView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAllLevel_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainView survivorsRogueMainView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<int> allLevelId = survivorsRogueMainView.ActivityDataBase.GetAllLevelId();
					List<UniTask> list = new List<UniTask>();
					int[] array = new int[7] { 18, 17, 16, 15, 14, 13, 12 };
					UUIItem item = survivorsRogueMainView.GetItem(20);
					UUIItem item2 = survivorsRogueMainView.GetItem(25);
					item.SetUIActive(false);
					item2.SetUIActive(false);
					UUIItem item3 = survivorsRogueMainView.GetItem(19);
					for (int num2 = allLevelId.Count - 1; num2 >= 0; num2--)
					{
						int num3 = allLevelId[num2];
						SurvivorsLevel value = SurvivorsRogueConfig.Instance.GetSurvivorsLevel(num3).Value;
						UUIItem item4 = ((value.LevelInfoType == 0) ? item : item2);
						SurvivorsLevelInfoItem survivorsLevelInfoItem = new SurvivorsLevelInfoItem();
						UUIItem val = LguiUtil.Instance.CopyItem(item4, (USceneComponent?)(object)item3);
						list.Add(survivorsLevelInfoItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
						val.SetUIActive(true);
						survivorsRogueMainView.LevelInfoItemMap[num3] = survivorsLevelInfoItem;
						SurvivorsLevelItem survivorsLevelItem = new SurvivorsLevelItem
						{
							OnButtonClickedCallback = survivorsRogueMainView.OnButtonClickedCallback
						};
						UUIItem item5 = survivorsRogueMainView.GetItem(array[num2]);
						list.Add(survivorsLevelItem.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner()));
						survivorsRogueMainView.LevelItemMap[num3] = survivorsLevelItem;
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAllLevel_003Ed__63>(ref val3, ref this);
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
	private struct _003CLoadCurveFloat_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		public string resId;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath(resId), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurveFloat_003Ed__41>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<SurvivorsActivityDefine.SurvivorsLevelInfo?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainView survivorsRogueMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bc;
				}
				Awaiter<SurvivorsActivityDefine.SurvivorsLevelInfo> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021f;
				}
				SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
				if (activityData != null)
				{
					survivorsRogueMainView.ActivityDataBase = activityData;
					List<UniTask> list = new List<UniTask> { survivorsRogueMainView.InitAllLevel() };
					survivorsRogueMainView.CaptionItem = new PopupCaptionItem();
					list.Add(survivorsRogueMainView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueMainView.GetItem(0)).GetOwner()));
					survivorsRogueMainView.CaptionItem.SetCloseCallBack(survivorsRogueMainView.OnCloseBtnClicked);
					survivorsRogueMainView.CaptionItem.SetHelpCallBack(survivorsRogueMainView.OnHelpBtnClicked);
					survivorsRogueMainView.ButtonTalentTree = new SurvivorsFunctionButtonItem();
					list.Add(survivorsRogueMainView.ButtonTalentTree.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueMainView.GetItem(4)).GetOwner()));
					survivorsRogueMainView.ButtonTalentTree.SetFunction(survivorsRogueMainView.OnClickedBtnTalentTree);
					survivorsRogueMainView.ButtonHandbook = new SurvivorsFunctionButtonItem();
					list.Add(survivorsRogueMainView.ButtonHandbook.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueMainView.GetItem(5)).GetOwner()));
					survivorsRogueMainView.ButtonHandbook.SetFunction(survivorsRogueMainView.OnClickedBtnHandbook);
					survivorsRogueMainView.ButtonReward = new SurvivorsFunctionButtonItem();
					list.Add(survivorsRogueMainView.ButtonReward.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueMainView.GetItem(6)).GetOwner()));
					survivorsRogueMainView.ButtonReward.SetFunction(survivorsRogueMainView.OnClickedBtnReward);
					UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_01bc;
				}
				goto end_IL_000e;
				IL_021f:
				SurvivorsActivityDefine.SurvivorsLevelInfo result = val2.GetResult();
				if (result != null)
				{
					survivorsRogueMainView.LevelInfo = result;
					survivorsRogueMainView.InitParallaxItem();
					survivorsRogueMainView.InitScrollView();
					survivorsRogueMainView.InitDiffArea();
				}
				goto end_IL_000e;
				IL_01bc:
				val.GetResult();
				val2 = SurvivorsRogueController.Instance.RequestLastFile().GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SurvivorsActivityDefine.SurvivorsLevelInfo>, _003COnBeforeStartAsync_003Ed__34>(ref val2, ref this);
					return;
				}
				goto IL_021f;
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
	private struct _003COnCreateAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueMainView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueMainView survivorsRogueMainView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = survivorsRogueMainView.LoadCurveFloat("UiCurve_AreaMove").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003COnCreateAsync_003Ed__33>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				survivorsRogueMainView.UiCurveAreaMove = result;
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

	private readonly string[] diffIdToleSpineName = new string[3] { "Idle1", "Idle2", "Idle3" };

	private readonly string[] diffIdUnlockToSpineName = new string[3] { "None", "Idle1to2", "Idle2to3" };

	private const int CENTER_AREA_HALF_HEIGHT = 100;

	protected SurvivorsActivityData ActivityDataBase;

	protected UUIScrollViewWithScrollbarComponent ScrollViewComp;

	protected PopupCaptionItem? CaptionItem;

	protected SurvivorsFunctionButtonItem? ButtonTalentTree;

	protected SurvivorsFunctionButtonItem? ButtonHandbook;

	protected SurvivorsFunctionButtonItem? ButtonReward;

	protected readonly Dictionary<int, SurvivorsLevelInfoItem> LevelInfoItemMap = new Dictionary<int, SurvivorsLevelInfoItem>();

	protected readonly Dictionary<int, SurvivorsLevelItem> LevelItemMap = new Dictionary<int, SurvivorsLevelItem>();

	private SurvivorsActivityDefine.SurvivorsLevelInfo LevelInfo;

	private UCurveFloat? UiCurveAreaMove;

	private readonly List<SurvivorsRogueParallaxItem> ItemParallaxList = new List<SurvivorsRogueParallaxItem>();

	private float CenterPosY;

	private float CenterAreaHalfHeight;

	private float LastScrollValue = 0.001f;

	protected float ScrollContentInitPosY;

	protected float ScrollContentLastPosY;

	protected bool IsDragging;

	protected bool StartElasticMovement;

	protected readonly List<SurvivorsRogueDiffAreaInfo> DiffAreaUiInfoList = new List<SurvivorsRogueDiffAreaInfo>();

	protected int CurrentDiff = -1;

	protected int CurrentUnlockDiff = -1;

	private readonly float ChangeAreaDuration = ConfigCommonParamById.GetFloatConfig("SurvivorsRogueChangeAreaDuration").GetValueOrDefault();

	private readonly float AreaBottomScale = ConfigCommonParamById.GetFloatConfig("SurvivorsRogueAreaBottomScale").GetValueOrDefault();

	private readonly float BackgroundParallaxFactor = ConfigCommonParamById.GetFloatConfig("SurvivorsRogueBackgroundParallaxFactor").GetValueOrDefault();

	private readonly float AutoAttachVelocityY = ConfigCommonParamById.GetFloatConfig("SurvivorsRogueAutoAttachVelocityY").GetValueOrDefault();

	private readonly Vector2D TempVector2D = Vector2D.Create();

	private bool IsTweenerComplete = true;

	private bool IsBindTweenerComplete;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIExtendToggle)),
			(10, typeof(UUIExtendToggle)),
			(11, typeof(UUIExtendToggle)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIText)),
			(22, typeof(USpineSkeletonAnimationComponent)),
			(25, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnClickedBtnUp)),
			(8, new Action(OnClickedBtnDown))
		};
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__33))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		((ULGUIBehaviour)ScrollViewComp).OnLateUpdate.Bind((Action<float>)((float _) =>
		{
			InitCurSelectPos();
			((FScriptDelegate)((ULGUIBehaviour)ScrollViewComp).OnLateUpdate).Unbind();
		}));
	}

	protected override void OnBeforeShow()
	{
		SplashScreenController.Instance.FinishCurTask();
		RefreshFunctionButton();
		RefreshLevelInfo();
		UiLayer.Instance.SetShowNormalMaskLayer(show: true);
		SurvivorsActivityController.Instance.CheckIsActivityClose();
	}

	protected override void OnAfterShow()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(SurvivorsRogueController.Instance.TryOpenWeaponUnlockView(), (Action<bool>)((bool isOpen) =>
		{
			if (!isOpen)
			{
				StartLevelUnlockFlow();
			}
		}));
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.SurvivorsInstSettle, OnSurvivorsInstSettle);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
		EventSystem.Instance.Add(EEventName.ActivityCrossDayRefresh, (Action)OnActivityCrossDay);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnViewClose);
		EventSystem.Instance.Add<int>(EEventName.SurvivorsRogueTalentNodeUpdate, OnSurvivorsRogueTalentNodeUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SurvivorsInstSettle, (Delegate)new Action<bool>(OnSurvivorsInstSettle));
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshRedDot));
		EventSystem.Instance.Remove(EEventName.ActivityCrossDayRefresh, (Action)OnActivityCrossDay);
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnViewClose));
		EventSystem.Instance.Remove(EEventName.SurvivorsRogueTalentNodeUpdate, (Delegate)new Action<int>(OnSurvivorsRogueTalentNodeUpdate));
	}

	protected override void OnBeforeDestroy()
	{
		ItemParallaxList.Clear();
		((FScriptDelegate)((UUIScrollViewComponent)ScrollViewComp).OnScrollValueChange).Unbind();
		((FScriptDelegate)((UUIScrollViewComponent)ScrollViewComp).OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)((UUIScrollViewComponent)ScrollViewComp).OnPointerEndDragCallBack).Unbind();
		USpineSkeletonAnimationComponent? spine = GetSpine(22);
		if (spine != null)
		{
			spine.AnimationComplete.Remove((Action<UTrackEntry>)OnAnimationComplete);
		}
		UnBindTweenerComplete();
	}

	[AsyncStateMachine(typeof(_003CLoadCurveFloat_003Ed__41))]
	private UniTask<UCurveFloat> LoadCurveFloat(string resId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveFloat_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj.resId = resId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveFloat_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		foreach (SurvivorsLevelInfoItem value in LevelInfoItemMap.Values)
		{
			value.OnTick(delta);
		}
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (ActivityDataBase.Id == activityId)
		{
			RefreshFunctionButton();
		}
	}

	private void OnActivityCrossDay()
	{
		RefreshFunctionButton();
		List<int> allLevelId = ActivityDataBase.GetAllLevelId();
		for (int num = allLevelId.Count - 1; num >= 0; num--)
		{
			int num2 = allLevelId[num];
			ISurvivorsLevelInfo currentLevelInfoByLevelId = ActivityDataBase.GetCurrentLevelInfoByLevelId(num2);
			if (LevelItemMap.TryGetValue(num2, out SurvivorsLevelItem value) && LevelInfoItemMap.TryGetValue(num2, out SurvivorsLevelInfoItem value2) && currentLevelInfoByLevelId != null)
			{
				value.Refresh(num2, currentLevelInfoByLevelId.IsEndlessMode);
				value2.Refresh(currentLevelInfoByLevelId, isSelected: false, num);
			}
		}
	}

	private void OnViewClose(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.SurvivorsWeaponUnlockView))
		{
			StartLevelUnlockFlow();
		}
	}

	private void OnSurvivorsRogueTalentNodeUpdate(int nodeId)
	{
		RefreshFunctionButton();
	}

	private void InitScrollView()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		ScrollViewComp = GetScrollViewWithScrollbar(2);
		((UUIScrollViewComponent)ScrollViewComp).ScrollToEaseType = (LTweenEase)28;
		((UUIScrollViewComponent)ScrollViewComp).OnScrollValueChange.Bind((Action<FVector2D>)OnScrollValueChange);
		((UUIScrollViewComponent)ScrollViewComp).OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerBeginDrag);
		((UUIScrollViewComponent)ScrollViewComp).OnPointerEndDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnPointerEndDrag);
		ScrollContentInitPosY = ((UUIScrollViewComponent)ScrollViewComp).ContentUIItem.Get().GetAnchorOffsetY();
		ScrollContentLastPosY = ScrollContentInitPosY;
		CenterAreaHalfHeight = 100f;
		CenterPosY = ((ULGUIBehaviour)ScrollViewComp).RootUIComp.Get().GetHeight() / 2f;
	}

	private void InitParallaxItem()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		TWeakObjectPtr<UUIItem> contentUIItem = ((UUIScrollViewComponent)GetScrollViewWithScrollbar(1)).ContentUIItem;
		SurvivorsRogueParallaxItem item = new SurvivorsRogueParallaxItem
		{
			Item = TWeakObjectPtr<UUIItem>.op_Implicit(contentUIItem),
			InitPosY = contentUIItem.Get().GetAnchorOffsetY(),
			ParallaxFactor = BackgroundParallaxFactor
		};
		ItemParallaxList.Add(item);
	}

	private void InitCurSelectPos()
	{
		int levelId = LevelInfo.LevelId;
		if (levelId != 0)
		{
			ScrollLevelIdToCenter(levelId);
		}
		else
		{
			int focusLevelId = ActivityDataBase.GetFocusLevelId();
			ScrollLevelIdToCenter(focusLevelId);
		}
		foreach (SurvivorsLevelInfoItem value in LevelInfoItemMap.Values)
		{
			value.SetSaveFile(LevelInfo);
		}
	}

	private bool OnPointerBeginDrag(ULGUIPointerEventData _)
	{
		IsDragging = true;
		return true;
	}

	private bool OnPointerEndDrag(ULGUIPointerEventData _)
	{
		IsDragging = false;
		StartElasticMovement = true;
		return true;
	}

	private void OnScrollValueChange(FVector2D inVector)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		float y = inVector.Y;
		if (!(Math.Abs(y - LastScrollValue) < 1.1754944E-38f))
		{
			LastScrollValue = y;
			float posY = (ScrollContentLastPosY = ((UUIScrollViewComponent)ScrollViewComp).ContentUIItem.Get().GetAnchorOffsetY());
			UpdateCurrentDiffArea(posY);
			UpdateParallaxItemPos(posY);
			UpdateLevelInfoPos();
			if (StartElasticMovement && Math.Abs(((UUIScrollViewComponent)ScrollViewComp).GetVelocity().Y) < AutoAttachVelocityY)
			{
				SurvivorsRogueDiffAreaInfo survivorsRogueDiffAreaInfo = DiffAreaUiInfoList[CurrentDiff];
				ScrollLevelIdToBottom(survivorsRogueDiffAreaInfo.LowerBoundLevelId);
				StartElasticMovement = false;
			}
		}
	}

	private void UpdateParallaxItemPos(float posY)
	{
		for (int i = 0; i < ItemParallaxList.Count; i++)
		{
			SurvivorsRogueParallaxItem survivorsRogueParallaxItem = ItemParallaxList[i];
			float val = survivorsRogueParallaxItem.InitPosY + (posY - ScrollContentInitPosY) * survivorsRogueParallaxItem.ParallaxFactor;
			survivorsRogueParallaxItem.Item.SetAnchorOffsetY(Math.Max(0f, val));
		}
	}

	protected void ScrollLevelIdToBottom(int levelId, bool tween = true)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (LevelItemMap.TryGetValue(levelId, out SurvivorsLevelItem value))
		{
			FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)ScrollViewComp).ContentUIItem.Get()).RelativeLocation;
			FVector2D val = new FVector2D(ref relativeLocation);
			UUIItem bottomPosItem = value.GetBottomPosItem();
			((UUIScrollViewComponent)ScrollViewComp).StopMovement();
			if (tween)
			{
				ScrollTweenerStart();
			}
			ScrollViewComp.ScrollToBottom(ref val, bottomPosItem, tween);
			if (tween && ((UUIScrollViewComponent)ScrollViewComp).Tweener != null)
			{
				((UUIScrollViewComponent)ScrollViewComp).Tweener.SetDuration(ChangeAreaDuration);
				((UUIScrollViewComponent)ScrollViewComp).Tweener.SetCurveFloat(UiCurveAreaMove);
				BindTweenerComplete();
			}
		}
	}

	protected void ScrollLevelIdToCenter(int levelId)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (LevelItemMap.TryGetValue(levelId, out SurvivorsLevelItem value))
		{
			float num = 0f - value.GetOriginalItem().GetAnchorOffsetY() - CenterPosY;
			if (!(num <= 0f))
			{
				TempVector2D.Reset();
				TempVector2D.Y = num;
				((UUIScrollViewComponent)ScrollViewComp).StopMovement();
				((UUIScrollViewComponent)ScrollViewComp).ContentUIItem.Get().SetAnchorOffset(TempVector2D.ToUeVector2D(false));
			}
		}
	}

	private void ScrollTweenerStart()
	{
		IsTweenerComplete = false;
		((UUIScrollViewComponent)ScrollViewComp).SetRayCastTargetForScrollView(false);
		SetLevelItemInteractive(enable: false);
	}

	protected void ScrollTweenerEnd()
	{
		IsTweenerComplete = true;
		((UUIScrollViewComponent)ScrollViewComp).SetRayCastTargetForScrollView(true);
		SetLevelItemInteractive(enable: true);
	}

	private void BindTweenerComplete()
	{
		if (!IsBindTweenerComplete && ((UUIScrollViewComponent)ScrollViewComp).Tweener != null)
		{
			IsBindTweenerComplete = true;
			((UUIScrollViewComponent)ScrollViewComp).Tweener.OnCompleteCallBack.Bind((Action)TweenerComplete);
		}
	}

	private void UnBindTweenerComplete()
	{
		IsBindTweenerComplete = false;
		ULTweener tweener = ((UUIScrollViewComponent)ScrollViewComp).Tweener;
		if (tweener != null)
		{
			((FScriptDelegate)tweener.OnCompleteCallBack).Unbind();
		}
	}

	private void TweenerComplete()
	{
		if (!IsDestroyOrDestroying)
		{
			ScrollTweenerEnd();
		}
	}

	private bool IsTopArea()
	{
		return CurrentDiff == 2;
	}

	private bool IsBottomArea()
	{
		return CurrentDiff == 0;
	}

	[AsyncStateMachine(typeof(_003CInitAllLevel_003Ed__63))]
	private UniTask InitAllLevel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAllLevel_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAllLevel_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitDiffArea()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsActivityConfig value = SurvivorsRogueConfig.Instance.GetSurvivorsActivityConfigByActivityId(ActivityDataBase.Id).Value;
		Span<int> areaBoundLevelIdBytes = value.GetAreaBoundLevelIdBytes();
		float num = ((ULGUIBehaviour)ScrollViewComp).RootUIComp.Get().GetHeight() * AreaBottomScale;
		for (int i = 0; i < areaBoundLevelIdBytes.Length; i++)
		{
			int num2 = areaBoundLevelIdBytes[i];
			UUIItem? originalItem = LevelItemMap[num2].GetOriginalItem();
			float height = originalItem.GetHeight();
			float anchorOffsetY = originalItem.GetAnchorOffsetY();
			SurvivorsRogueDiffAreaInfo item = new SurvivorsRogueDiffAreaInfo
			{
				Diff = (ESurvivorsLevelDiff)(0 + i),
				LowerBoundLevelId = num2,
				LowerBoundPosY = anchorOffsetY - height + num
			};
			DiffAreaUiInfoList.Add(item);
		}
		CurrentUnlockDiff = (int)ActivityDataBase.GetCurrentUnlockDiffId();
		string text = diffIdToleSpineName[CurrentUnlockDiff];
		GetSpine(22).AnimationComplete.Add((Action<UTrackEntry>)OnAnimationComplete);
		GetSpine(22).SetAnimation(0, text, true);
	}

	private void OnAnimationComplete(UTrackEntry? entry)
	{
		if (entry == null)
		{
			return;
		}
		string animationName = entry.getAnimationName();
		int num = Array.IndexOf(diffIdUnlockToSpineName, animationName);
		if (num != -1)
		{
			USpineSkeletonAnimationComponent? spine = GetSpine(22);
			if (spine != null)
			{
				spine.SetAnimation(0, diffIdToleSpineName[num], true);
			}
		}
	}

	private void UpdateLevelInfoPos()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, SurvivorsLevelItem> item in LevelItemMap)
		{
			int key = item.Key;
			FVectorDouble val = item.Value.GetRootActor().D_K2_GetActorLocation();
			if (LevelInfoItemMap.TryGetValue(key, out SurvivorsLevelInfoItem value))
			{
				FHitResult val2 = new FHitResult();
				value.GetRootActor().D_K2_SetActorLocation(val, false, ref val2, false);
			}
		}
	}

	private void UpdateCurrentDiffArea(float posY)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		ESurvivorsLevelDiff eSurvivorsLevelDiff = ESurvivorsLevelDiff.Easy;
		for (int i = 1; i < DiffAreaUiInfoList.Count; i++)
		{
			SurvivorsRogueDiffAreaInfo survivorsRogueDiffAreaInfo = DiffAreaUiInfoList[i];
			float lowerBoundPosY = survivorsRogueDiffAreaInfo.LowerBoundPosY;
			if (posY + lowerBoundPosY > 0f)
			{
				break;
			}
			eSurvivorsLevelDiff = survivorsRogueDiffAreaInfo.Diff;
		}
		if (CurrentDiff != (int)eSurvivorsLevelDiff)
		{
			GetDiffToggle((ESurvivorsLevelDiff)CurrentDiff).SetToggleState((EToggleState)0, false, false, false);
			CurrentDiff = (int)eSurvivorsLevelDiff;
			RefreshCurrentDiffInfo();
		}
	}

	private void RefreshCurrentDiffInfo()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(21);
		string textStringId = string.Empty;
		switch ((ESurvivorsLevelDiff)CurrentDiff)
		{
		case ESurvivorsLevelDiff.Challenge:
			textStringId = "SurvivorsLevelDifficult_TagName";
			break;
		case ESurvivorsLevelDiff.Normal:
			textStringId = "SurvivorsLevelOrdinary_TagName";
			break;
		case ESurvivorsLevelDiff.Easy:
			textStringId = "SurvivorsLevelSimple_TagName";
			break;
		}
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
		GetDiffToggle((ESurvivorsLevelDiff)CurrentDiff).SetToggleState((EToggleState)1, false, false, false);
	}

	protected int GetNearestCenterLevelId()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		int num = int.MaxValue;
		float anchorOffsetY = ((UUIScrollViewComponent)ScrollViewComp).ContentUIItem.Get().GetAnchorOffsetY();
		float num2 = anchorOffsetY - CenterAreaHalfHeight;
		float num3 = anchorOffsetY + CenterAreaHalfHeight;
		foreach (KeyValuePair<int, SurvivorsLevelItem> item in LevelItemMap)
		{
			int key = item.Key;
			UUIItem? originalItem = item.Value.GetOriginalItem();
			float height = originalItem.GetHeight();
			float anchorOffsetY2 = originalItem.GetAnchorOffsetY();
			float num4 = height - anchorOffsetY2 - CenterPosY;
			if (num2 <= num4 && num4 <= num3 && Math.Abs(num4 - CenterPosY) < (float)num)
			{
				result = key;
			}
		}
		return result;
	}

	private UUIExtendToggle GetDiffToggle(ESurvivorsLevelDiff diff)
	{
		return diff switch
		{
			ESurvivorsLevelDiff.Challenge => GetExtendToggle(9), 
			ESurvivorsLevelDiff.Normal => GetExtendToggle(10), 
			ESurvivorsLevelDiff.Easy => GetExtendToggle(11), 
			_ => GetExtendToggle(10), 
		};
	}

	private void SetLevelItemInteractive(bool enable)
	{
		foreach (SurvivorsLevelItem value in LevelItemMap.Values)
		{
			value.SetButtonInteractive(enable);
		}
	}

	private void StartLevelUnlockFlow()
	{
		bool flag = false;
		foreach (KeyValuePair<int, SurvivorsLevelInfoItem> item in LevelInfoItemMap)
		{
			int key = item.Key;
			SurvivorsLevelInfoItem value = item.Value;
			bool flag2 = ActivityDataBase.TryRemoveLevelNewUnlock(key, isEndless: false);
			bool flag3 = ActivityDataBase.TryRemoveLevelNewUnlock(key, isEndless: true);
			bool flag4 = ActivityDataBase.TryRemoveLevelNewFinished(key);
			if (flag3)
			{
				value.PlaySequenceByName(ESurvivorsLevelInfoSeqName.EndlessOpen);
				flag = true;
			}
			else if (flag2)
			{
				value.PlaySequenceByName(ESurvivorsLevelInfoSeqName.Unlock);
				flag = true;
			}
			else if (flag4)
			{
				value.PlaySequenceByName(ESurvivorsLevelInfoSeqName.Complete);
			}
		}
		if (flag)
		{
			ActivityDataBase.RefreshActivityRedDot();
		}
		if (ActivityDataBase.IsEndlessFirstOpenCheck())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsLevelSelection_EndlessTips");
		}
		int currentUnlockDiffId = (int)ActivityDataBase.GetCurrentUnlockDiffId();
		if (currentUnlockDiffId > CurrentUnlockDiff)
		{
			CurrentUnlockDiff = currentUnlockDiffId;
			string text = diffIdUnlockToSpineName[CurrentUnlockDiff];
			GetSpine(22).SetAnimation(0, text, false);
		}
		UiLayer.Instance.SetShowNormalMaskLayer(show: false);
	}

	private void RefreshLevelInfo()
	{
		int num = LevelItemMap.Count;
		foreach (KeyValuePair<int, SurvivorsLevelItem> item in LevelItemMap)
		{
			int key = item.Key;
			SurvivorsLevelItem value = item.Value;
			ISurvivorsLevelInfo currentLevelInfoByLevelId = ActivityDataBase.GetCurrentLevelInfoByLevelId(key);
			if (LevelInfoItemMap.TryGetValue(key, out SurvivorsLevelInfoItem value2) && currentLevelInfoByLevelId != null)
			{
				value.Refresh(key, currentLevelInfoByLevelId.IsEndlessMode);
				value2.Refresh(currentLevelInfoByLevelId, isSelected: false, num);
				num--;
			}
		}
	}

	private void RefreshFunctionButton()
	{
		string text = ActivityDataBase.GetFinishedRewardTaskCount().ToString();
		string text2 = ActivityDataBase.RewardTaskMap.Count.ToString();
		ButtonReward.SetDescText("SurvivorsReward", text, text2);
		ButtonReward.SetRedDotVisible(ActivityDataBase.GetRewardRedDotState());
		string text3 = ActivityDataBase.GetAllItemUnlockCount().ToString();
		string text4 = ActivityDataBase.GetAllItemCount().ToString();
		ButtonHandbook.SetDescText("SurvivorsCollection", text3, text4);
		Dictionary<int, SurvivorsTalentNode> talentNodeMap = ActivityDataBase.TalentNodeMap;
		int num = 0;
		foreach (SurvivorsTalentNode value in talentNodeMap.Values)
		{
			if (value.Status == ESurvivorsTalentNodeStatus.Upgraded)
			{
				num++;
			}
		}
		string text5 = talentNodeMap.Count.ToString();
		ButtonTalentTree.SetRedDotVisible(ActivityDataBase.GetTalentTreeRed());
		ButtonTalentTree.SetDescText("SurvivorsSkillTree", num.ToString(), text5);
	}

	private void OnClickedBtnReward()
	{
		UiManager.Instance.OpenView(EUiViewName.SurvivorsRogueRewardView, null, (bool success, int viewId) =>
		{
			if (success)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void OnClickedBtnHandbook()
	{
		UiManager.Instance.OpenView(EUiViewName.SurvivorsHandbookView);
	}

	private void OnClickedBtnTalentTree()
	{
		UiManager.Instance.OpenView(EUiViewName.SurvivorsTalentTreeView);
	}

	private void OnClickedBtnUp()
	{
		if (!IsDragging && IsTweenerComplete && !IsTopArea())
		{
			SurvivorsRogueDiffAreaInfo survivorsRogueDiffAreaInfo = DiffAreaUiInfoList[CurrentDiff + 1];
			ScrollLevelIdToBottom(survivorsRogueDiffAreaInfo.LowerBoundLevelId);
		}
	}

	private void OnClickedBtnDown()
	{
		if (!IsDragging && IsTweenerComplete && !IsBottomArea())
		{
			SurvivorsRogueDiffAreaInfo survivorsRogueDiffAreaInfo = DiffAreaUiInfoList[CurrentDiff - 1];
			ScrollLevelIdToBottom(survivorsRogueDiffAreaInfo.LowerBoundLevelId);
		}
	}

	private void OnSurvivorsInstSettle(bool success)
	{
		if (!success)
		{
			return;
		}
		LevelInfo = new SurvivorsActivityDefine.SurvivorsLevelInfo();
		foreach (SurvivorsLevelInfoItem value in LevelInfoItemMap.Values)
		{
			value.SetSaveFile(LevelInfo);
		}
	}

	private void OnButtonClickedCallback(int levelId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		bool isInfinite = ActivityDataBase.IsEndlessMode(levelId);
		if (!ActivityDataBase.GetLevelUnlockState(levelId, isInfinite))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsEnterLockTips");
			return;
		}
		SurvivorsLevel value = SurvivorsRogueConfig.Instance.GetSurvivorsLevel(levelId).Value;
		SurvivorsRogueModel.Instance.SelectLevelInfo = LevelInfo;
		if (LevelInfo.IsSaveFile)
		{
			if (LevelInfo.LevelId != levelId)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsEnterHasSaveTips");
				return;
			}
			SurvivorsExitViewParams param = new SurvivorsExitViewParams
			{
				IsExternal = true,
				Batch = LevelInfo.Batch,
				MaxBatch = LevelInfo.MaxBatch
			};
			UiManager.Instance.OpenView(EUiViewName.SurvivorsRogueExitView, param);
		}
		else
		{
			LevelInfo.LevelId = levelId;
			LevelInfo.InstId = value.InstId;
			LevelInfo.IsEndless = ActivityDataBase.IsEndlessMode(levelId);
			UiManager.Instance.OpenView(EUiViewName.SurvivorsLevelDetailView);
		}
	}

	private void OnCloseBtnClicked()
	{
		CloseMe();
	}

	private void OnHelpBtnClicked()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueActivityConfig = SurvivorsRogueModel.Instance.GetRogueActivityConfig();
		int? num;
		if (!rogueActivityConfig.HasValue)
		{
			num = null;
		}
		else
		{
			SurvivorsActivityConfig valueOrDefault = rogueActivityConfig.GetValueOrDefault();
			num = valueOrDefault.HelpId;
		}
		int? num2 = num;
		if (num2.HasValue)
		{
			HelpController.Instance.OpenHelpById(num2.Value);
		}
	}
}

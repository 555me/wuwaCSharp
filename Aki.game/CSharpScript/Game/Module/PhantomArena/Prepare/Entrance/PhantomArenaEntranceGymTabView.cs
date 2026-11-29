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

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaEntranceGymTabView : PhantomArenaChildViewBase
{
	private class EComponent
	{
		public const int DragLevel = 0;

		public const int ContentMain = 1;

		public const int BtnLevel1 = 2;

		public const int BtnLevel2 = 3;

		public const int BtnLevel3 = 4;

		public const int BtnLevel4 = 5;

		public const int BtnLevel5 = 6;

		public const int BtnLevel6 = 7;

		public const int BtnLevel7 = 8;

		public const int BtnMenuCard = 9;

		public const int BtnMenuRole = 10;

		public const int BtnMenuCollect = 11;

		public const int PanelBg = 12;

		public const int ContentBg = 13;

		public const int PanelBtnLevel = 14;

		public const int SpriteBtnBg = 15;

		public const int ItemRedDotCard = 16;

		public const int ItemRedDotRole = 17;

		public const int ItemRedDotCollect = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaEntranceGymTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaEntranceGymTabView phantomArenaEntranceGymTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021c;
				}
				List<UniTask> list = new List<UniTask>();
				if (PhantomArenaModel.Instance.GetPhantomBattleGymLevelList(phantomArenaEntranceGymTabView.ActivityId).Count == 7)
				{
					for (int i = 0; i < 6; i++)
					{
						EntranceGymItem entranceGymItem = new EntranceGymItem
						{
							Level = i + 1,
							ActivityId = phantomArenaEntranceGymTabView.ActivityId,
							CallbackOnClick = phantomArenaEntranceGymTabView.OnClickLevel,
							CallbackOnHover = phantomArenaEntranceGymTabView.OnHoverLevel,
							CallbackOnFocus = phantomArenaEntranceGymTabView.OnFocusLevel,
							CallbackOnUnHover = phantomArenaEntranceGymTabView.OnUnHoverLevel
						};
						phantomArenaEntranceGymTabView.GymItemMap[i + 1] = entranceGymItem;
						list.Add(entranceGymItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaEntranceGymTabView.GetItem(2 + i)).GetOwner()));
					}
					EntranceGymRepeatItem entranceGymRepeatItem = new EntranceGymRepeatItem
					{
						Level = 7,
						ActivityId = phantomArenaEntranceGymTabView.ActivityId,
						CallbackOnClick = phantomArenaEntranceGymTabView.OnClickLevel,
						CallbackOnHover = phantomArenaEntranceGymTabView.OnHoverLevel,
						CallbackOnFocus = phantomArenaEntranceGymTabView.OnFocusLevel,
						CallbackOnUnHover = phantomArenaEntranceGymTabView.OnUnHoverLevel
					};
					phantomArenaEntranceGymTabView.GymItemMap[7] = entranceGymRepeatItem;
					list.Add(entranceGymRepeatItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaEntranceGymTabView.GetItem(8)).GetOwner()));
					phantomArenaEntranceGymTabView.Background = new EntranceBackgroundPanel();
					list.Add(phantomArenaEntranceGymTabView.Background.CreateThenShowByActorAsync(((UActorComponent)phantomArenaEntranceGymTabView.GetItem(12)).GetOwner()));
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_021c;
				}
				Log.Instance.Error((ELogModule)272, (ELogAuthor)76, "配置的道馆数量与页面资源不符，请检查配表", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_021c:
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

	private int LastHoverLevel = 1;

	private bool IsSwitching;

	private readonly Dictionary<int, GymItemBase> GymItemMap = new Dictionary<int, GymItemBase>();

	private DragInteractComponent? DragComponent;

	private Vector2D? GymOffset;

	private EntranceBackgroundPanel? Background;

	private ULTweener? PositionTweener;

	private FLTweenVector2SetterDynamic? TweenerDelegate;

	private double BgOffsetMin;

	private TimerHandle? GuideTimerHandle;

	public new PhantomArenaEntranceViewModel ViewModel
	{
		get
		{
			return base.ViewModel as PhantomArenaEntranceViewModel;
		}
		set
		{
			base.ViewModel = value;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIDraggableComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUISprite)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(9, new Action(OnClickCard)),
			(10, new Action(OnClickRole)),
			(11, new Action(OnClickCollect))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		GetItem(1).SetWidth(GetItem(13).GetWidth());
		DragInteractParam param = new DragInteractParam
		{
			Draggable = GetDraggable(0),
			CallbackOnDown = OnDown,
			CallbackOnDrag = OnDrag,
			CallbackOnInertia = OnInertia
		};
		TweenerDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenVector2SetterDynamic>((Delegate)new Action<FVector2D>(OnTweenUpdate));
		DragComponent = new DragInteractComponent(param);
		SequencePlayer.BindOnEndSequenceEvent(OnSequenceEnd);
		FVector2D anchorOffset = GetItem(14).GetAnchorOffset();
		GymOffset = Vector2D.Create((double)anchorOffset.X, (double)anchorOffset.Y);
	}

	protected override void OnBeforeShow()
	{
		DragComponent.Enable();
		BindRedDot();
		RefreshBackground();
		RefreshBtns();
	}

	protected override void OnAfterShow()
	{
		UpdateBgOffsetMin();
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
		DragComponent.Disable();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnViewportSizeChange);
		EventSystem.Instance.Add(EEventName.OnPhantomArenaChallengeUpdate, (Action)OnChallengeUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnViewportSizeChange);
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaChallengeUpdate, (Action)OnChallengeUpdate);
	}

	private void OnViewportSizeChange()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UpdateBgOffsetMin();
		FVector2D anchorOffset = GetItem(13).GetAnchorOffset();
		SetPosition(Vector2D.Create((double)anchorOffset.X, (double)anchorOffset.Y), bUseTween: false);
	}

	protected override void OnBeforeDestroy()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FVector2D>(OnTweenUpdate));
		if (GuideTimerHandle != null && TimerSystem.RealTimeInstance.Has(GuideTimerHandle))
		{
			TimerSystem.RealTimeInstance.Remove(GuideTimerHandle);
			GuideTimerHandle = null;
		}
	}

	private void RefreshBackground()
	{
		if (IsSwitching)
		{
			SequencePlayer.StopPrevSequence(needEvent: true, toLastFrame: true);
		}
		Background.RefreshBg(isStart: true, LastHoverLevel);
		IsSwitching = true;
		SequencePlayer.PlaySequence("AreaSwitch", blockClick: false, 1.6f);
	}

	private void RefreshBtns()
	{
		bool flag = FunctionModel.Instance.IsOpen(EFunctionType.PhantomArenaCard);
		SetButtonUiActive(9, flag);
		bool flag2 = FunctionModel.Instance.IsOpen(EFunctionType.PhantomArenaRole);
		SetButtonUiActive(10, flag2);
		bool flag3 = FunctionModel.Instance.IsOpen(EFunctionType.PhantomArenaCollect);
		SetButtonUiActive(11, flag3);
		((UUIItem)GetSprite(15)).SetUIActive(flag | flag2 | flag3);
	}

	private void PlayUnlock()
	{
		foreach (GymItemBase value in GymItemMap.Values)
		{
			value.PlayUnlock();
		}
	}

	private void OnClickLevel(int level)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomBattleGymConfigByLevel = PhantomArenaModel.Instance.GetPhantomBattleGymConfigByLevel(level, ActivityId);
		if (phantomBattleGymConfigByLevel.HasValue)
		{
			PhantomBattleGym value = phantomBattleGymConfigByLevel.Value;
			if (value.IfRepeat)
			{
				ViewModel.SetTabView(EPhantomArenaChildViewName.PhantomArenaEntranceRepeatTabView);
				return;
			}
			BattleMatchViewOpenParam param = new BattleMatchViewOpenParam
			{
				Level = level,
				ActivityId = ActivityId
			};
			UiManager.Instance.OpenView(EUiViewName.PhantomArenaMatchView, param);
		}
	}

	private void OnFocusLevel(int level)
	{
		KillPositionTweener(true);
		Vector2D gymFocusPosition = GetGymFocusPosition(level);
		SetPosition(gymFocusPosition, bUseTween: true);
	}

	private Vector2D GetGymFocusPosition(int level)
	{
		double num = GymItemMap[level].GetAnchorOffsetX() - -700.0;
		return Vector2D.Create(330.0 - num, 0.0);
	}

	private void OnHoverLevel(int level)
	{
		if (!(PhantomArenaDefine.positionGymLevel[LastHoverLevel - 1] == PhantomArenaDefine.positionGymLevel[level - 1]))
		{
			LastHoverLevel = level;
			RefreshBackground();
		}
	}

	private void OnUnHoverLevel(int level)
	{
	}

	private void OnSequenceEnd(string sequenceName)
	{
		if (sequenceName == "AreaSwitch")
		{
			IsSwitching = false;
			Background.RefreshBg(isStart: false, LastHoverLevel);
		}
		else if (sequenceName == "Start")
		{
			PlayUnlock();
		}
	}

	private void OnClickCard()
	{
		PhantomArenaMainViewOpenParam param = new PhantomArenaMainViewOpenParam
		{
			ChallengeId = 0,
			OpenView = EPhantomArenaChildViewName.PhantomArenaDeckOverviewTabView,
			ActivityId = ActivityId
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaMainView, param);
	}

	private void OnClickRole()
	{
		PhantomArenaMainViewOpenParam param = new PhantomArenaMainViewOpenParam
		{
			ChallengeId = 0,
			OpenView = EPhantomArenaChildViewName.PhantomArenaRoleSelectTabView,
			ActivityId = ActivityId
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaMainView, param);
	}

	private void OnClickCollect()
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaCollectView, ActivityId);
	}

	private void OnDown()
	{
		KillPositionTweener(true);
	}

	private void OnDrag(Vector2D delta)
	{
		if (GymOffset != null)
		{
			Vector2D inTarget = Vector2D.Create((IVector2D)(object)GymOffset).AdditionEqual(delta);
			SetPosition(inTarget, bUseTween: false);
		}
	}

	private void OnInertia(Vector2D speed)
	{
		Vector2D val = Vector2D.Create();
		speed.Multiply(0.6179999709129333, val);
		Vector2D inTarget = Vector2D.Create((IVector2D)(object)GymOffset).AdditionEqual(val);
		SetPosition(inTarget, bUseTween: true);
	}

	public void SetPosition(Vector2D? inTarget, bool bUseTween)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (inTarget != null)
		{
			Vector2D val = Vector2D.Create();
			if (inTarget != null)
			{
				val.DeepCopy(inTarget);
			}
			Vector2D position = Vector2D.Create(val.X, val.Y);
			val = ClampPosition(position);
			FVector2D val2 = GymOffset.ToUeVector2D(false);
			FVector2D val3 = val.ToUeVector2D(false);
			bool flag = NearlyPosition(GymOffset.X, val3.X);
			if (!bUseTween | flag)
			{
				FVector2D anchorOffset = val.ToUeVector2D(false);
				FVector2D anchorOffset2 = Vector2D.Create(val.X * 0.85, val.Y).ToUeVector2D(false);
				GetItem(14).SetAnchorOffset(anchorOffset2);
				GetItem(13).SetAnchorOffset(anchorOffset);
				GymOffset = val;
			}
			else
			{
				KillPositionTweener();
				PositionTweener = ULTweenBPLibrary.Vector2To((UObject)(object)GlobalData.World, TweenerDelegate, val2, val3, 0.618f, 0f, (LTweenEase)2);
			}
		}
	}

	private bool NearlyPosition(double srcPositionX, double dstPositionX)
	{
		return MathUtils.Instance.IsNearlyEqual(srcPositionX, dstPositionX, (double?)null);
	}

	private Vector2D ClampPosition(Vector2D position)
	{
		_ = position.X;
		return Vector2D.Create(MathCommon.Clamp(position.X, BgOffsetMin, 330.0), 0.0);
	}

	private void KillPositionTweener(bool? callComplete = null)
	{
		ULTweener? positionTweener = PositionTweener;
		if (positionTweener != null && ((UnrealObject)positionTweener).IsValid())
		{
			PositionTweener.Kill(callComplete == true);
			PositionTweener = null;
		}
	}

	private void UpdateBgOffsetMin()
	{
		double num = GetItem(13).Width;
		double num2 = GetItem(13).GetParentAsUIItem().Width;
		BgOffsetMin = num2 - num;
	}

	private void OnTweenUpdate(FVector2D value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		Vector2D inTarget = Vector2D.Create((IVector2D)(object)value);
		SetPosition(inTarget, bUseTween: false);
	}

	private void BindRedDot()
	{
		UnBindRedDot();
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotPhantomArenaCollect, GetItem(18), null, ActivityId);
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotPhantomArenaRole, GetItem(17), null, ActivityId);
		GetItem(16).SetUIActive(false);
		foreach (GymItemBase value in GymItemMap.Values)
		{
			value.RefreshRedDot();
		}
	}

	private void UnBindRedDot()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotPhantomArenaCollect, GetItem(18));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotPhantomArenaRole, GetItem(17));
	}

	private void OnChallengeUpdate()
	{
		foreach (GymItemBase value in GymItemMap.Values)
		{
			value.RefreshRedDot();
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[]? configParams)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "GuideHook")
		{
			if (configParams.Length < 2)
			{
				return null;
			}
			string text = configParams[1];
			UUIItem guideUiItem = GetGuideUiItem(text);
			if (text == "1")
			{
				GuideTimerHandle = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
				{
					OnFocusLevel(7);
				}), 1000f, (Stat)null, (string)null, true, 1f);
			}
			if (guideUiItem == null)
			{
				return null;
			}
			return new UUIItem[2] { guideUiItem, guideUiItem };
		}
		return null;
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public class PianoGameplayView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), IUiProhibitRefreshData
{
	private sealed class PianoGameplayJoystick : Joystick
	{
		private readonly Action OnMoveInput;

		public PianoGameplayJoystick(Action onMoveInput)
		{
			OnMoveInput = onMoveInput;
		}

		protected override void OnWalk()
		{
			base.OnWalk();
			OnMoveInput();
		}

		protected override void OnRun()
		{
			base.OnRun();
			OnMoveInput();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitMobileJoystick_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PianoGameplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PianoGameplayView pianoGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pianoGameplayView.MobileJoystick = new PianoGameplayJoystick(pianoGameplayView.TryPlayTipsOut);
					UUIItem item = pianoGameplayView.GetItem(7);
					UniTask val = pianoGameplayView.MobileJoystick.CreateByActorAsync(((UActorComponent)item).GetOwner(), pianoGameplayView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMobileJoystick_003Ed__51>(ref val2, ref this);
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
				pianoGameplayView.MobileJoystick.Initialize(pianoGameplayView.OpenParam);
				pianoGameplayView.MobileJoystick.ShowBattleVisibleChildView();
				pianoGameplayView.MobileJoystick?.SetEnable(bEnable: true);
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
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PianoGameplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PianoGameplayView pianoGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					pianoGameplayView.CaptionPanel = new PianoGameplayCaptionPanel();
					pianoGameplayView.ContentItem = pianoGameplayView.GetItem(5);
					pianoGameplayView.ContentItem.SetAnchorAlign((UIAnchorHorizontalAlign)4, (UIAnchorVerticalAlign)4);
					pianoGameplayView.ContentItem.SetStretchLeft(0f);
					pianoGameplayView.ContentItem.SetStretchRight(0f);
					pianoGameplayView.ContentItem.SetStretchTop(0f);
					pianoGameplayView.ContentItem.SetStretchBottom(0f);
					pianoGameplayView.DialogText = pianoGameplayView.GetText(6);
					((UUIItem)pianoGameplayView.DialogText).SetAnchorHAlign((UIAnchorHorizontalAlign)1);
					((UUIItem)pianoGameplayView.DialogText).SetAnchorVAlign((UIAnchorVerticalAlign)3);
					pianoGameplayView.DialogText.SetOverflowType((UITextOverflowType)3);
					pianoGameplayView.DialogText.bBestFit = true;
					UActorComponent componentByClass = ((UActorComponent)pianoGameplayView.DialogText).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					pianoGameplayView.DialogTextItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
					pianoGameplayView.DialogTextItem.SetUIActive(false);
					pianoGameplayView.IsFirstInput = true;
					pianoGameplayView.SubtitleAnimPlayer.Init(pianoGameplayView.DialogText, pianoGameplayView.GetItem(8), pianoGameplayView.GetItem(9), pianoGameplayView.GetItem(10), pianoGameplayView.GetItem(11));
					UUIText? dialogText = pianoGameplayView.DialogText;
					AActor obj = ((dialogText != null) ? ((UActorComponent)dialogText).GetOwner() : null);
					UActorComponent obj2 = ((obj != null) ? obj.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass())) : null);
					UUIEffectTextAnimation val = (UUIEffectTextAnimation)(object)((obj2 is UUIEffectTextAnimation) ? obj2 : null);
					UActorComponent obj3 = ((obj != null) ? obj.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
					ULGUIPlayTweenComponent val2 = (ULGUIPlayTweenComponent)(object)((obj3 is ULGUIPlayTweenComponent) ? obj3 : null);
					if (val == null || ((val2 != null) ? val2.GetPlayTween() : null) == null)
					{
						Log instance = Log.Instance;
						ITalkItem? currentTalkItem = pianoGameplayView.CurrentTalkItem;
						instance.Warn((ELogModule)46, (ELogAuthor)94, "[PianoGameplayView] 文本打字机组件或Tween缺失", new ReadOnlySpan<(string, object)>(("TalkId", (object)((currentTalkItem != null) ? new int?(currentTalkItem.Id) : ((int?)null)))));
						pianoGameplayView.IsTextWriterPlaying = false;
					}
					else
					{
						pianoGameplayView.TextAnimComp = val;
						pianoGameplayView.TweenComp = val2;
						pianoGameplayView.WriterComp = new PlotTextWriterComponent();
						pianoGameplayView.WriterComp.Init(new PlotTextWriterComponentContext
						{
							TextComponent = pianoGameplayView.DialogText,
							TextAnimComp = pianoGameplayView.TextAnimComp,
							TweenComp = pianoGameplayView.TweenComp,
							OnAnimCompleteDelegate = pianoGameplayView.OnTextWriterAnimComplete
						});
					}
					List<UniTask> list = new List<UniTask>();
					list.AddRange(PianoGameplayModel.Instance.EnterGameplay());
					pianoGameplayView.InitPianoQteBtnItem();
					pianoGameplayView.InitTips();
					PianoGameplayController.Instance.StartPianoQte();
					list.Add(pianoGameplayView.CaptionPanel.CreateByActorAsync(((UActorComponent)pianoGameplayView.GetItem(3)).GetOwner()));
					pianoGameplayView.RegisterExtraUiProhibitRefresh();
					UUIItem? item = pianoGameplayView.GetItem(7);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					pianoGameplayView.OnPianoGameplayStageChanged(PianoGameplayModel.Instance.GameplayStage);
					pianoGameplayView.DisableMove = true;
					pianoGameplayView.RefreshAutoPlayState();
					UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val4 = val3.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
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

	private readonly HashSet<string> PressedKey = new HashSet<string>();

	private PianoGameplayCaptionPanel? CaptionPanel;

	private UUIItem? ContentItem;

	private UUIText? DialogText;

	private UUIItem? DialogTextItem;

	private ITalkItem? CurrentTalkItem;

	private int CurrentTalkItemIndex;

	private ShowTalk? CurrentShowTalk;

	private SetPlotMode? CurrentPlotMode;

	private UUIEffectTextAnimation? TextAnimComp;

	private ULGUIPlayTweenComponent? TweenComp;

	private PlotTextWriterComponent? WriterComp;

	private PlotTextAudioComponent? AudioComp;

	private float DialogTextDelayHideDuration;

	private bool IsAudioPlaying;

	private bool IsWaitingAudioStart;

	private bool IsTextWriterPlaying;

	private TimerHandle? DelayHideTimer;

	private bool DisableMove;

	private Joystick? MobileJoystick;

	private EBoundInputMode CurrentInputMode;

	private bool DebugHasNextTalk;

	private readonly PianoSubtitleAnimPlayer SubtitleAnimPlayer = new PianoSubtitleAnimPlayer();

	private int SubtitleFadeInEffect;

	private int SubtitleFadeOutEffect;

	private bool IsSubtitleFadeOutPlaying;

	private ULGUIPlayTweenComponent[] TipsInTweens = Array.Empty<ULGUIPlayTweenComponent>();

	private ULGUIPlayTweenComponent[] TipsOutTweens = Array.Empty<ULGUIPlayTweenComponent>();

	private bool IsFirstInput = true;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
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
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnAutoPlayButtonClick));
		num++;
		span2[num] = (0, (Action)(() =>
		{
			OnPianoKeyInput("钢琴琴键J", InputDistributeDefine.EActionType.Press, null);
		}));
		num++;
		span2[num] = (1, (Action)(() =>
		{
			OnPianoKeyInput("钢琴琴键K", InputDistributeDefine.EActionType.Press, null);
		}));
		num++;
		span2[num] = (2, (Action)(() =>
		{
			OnPianoKeyInput("钢琴琴键L", InputDistributeDefine.EActionType.Press, null);
		}));
		BtnBindInfo = list2;
	}

	private void RegisterExtraUiProhibitRefresh()
	{
		UiProhibitFightInputCenter.Instance.RegisterExtraRefreshData(ViewInfo.Name, this);
	}

	private void UnRegisterExtraUiProhibitRefresh()
	{
		UiProhibitFightInputCenter.Instance.UnRegisterExtraRefreshData(ViewInfo.Name);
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

	private void InitPianoQteBtnItem()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(0);
		object obj;
		if (button == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)button).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		UUIItem val = (UUIItem)((obj is UUIItem) ? obj : null);
		if (val != null)
		{
			PianoGameplayModel.Instance.AddPianoQteBtnItem(new PianoQteBtnItem("钢琴琴键J", val, visibility: false));
		}
		UUIButtonComponent? button2 = GetButton(1);
		object obj2;
		if (button2 == null)
		{
			obj2 = null;
		}
		else
		{
			AActor owner2 = ((UActorComponent)button2).GetOwner();
			obj2 = ((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		UUIItem val2 = (UUIItem)((obj2 is UUIItem) ? obj2 : null);
		if (val2 != null)
		{
			PianoGameplayModel.Instance.AddPianoQteBtnItem(new PianoQteBtnItem("钢琴琴键K", val2, visibility: false));
		}
		UUIButtonComponent? button3 = GetButton(2);
		object obj3;
		if (button3 == null)
		{
			obj3 = null;
		}
		else
		{
			AActor owner3 = ((UActorComponent)button3).GetOwner();
			obj3 = ((owner3 != null) ? owner3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		UUIItem val3 = (UUIItem)((obj3 is UUIItem) ? obj3 : null);
		if (val3 != null)
		{
			PianoGameplayModel.Instance.AddPianoQteBtnItem(new PianoQteBtnItem("钢琴琴键L", val3, visibility: false));
		}
	}

	protected override void OnTick(float delta)
	{
		foreach (string item in PressedKey)
		{
			switch (item)
			{
			case "UI方向上":
				InputController.Instance.InputAxis(EInputAxis.MoveForward, 1f);
				break;
			case "UI方向下":
				InputController.Instance.InputAxis(EInputAxis.MoveForward, -1f);
				break;
			case "UI方向左":
				InputController.Instance.InputAxis(EInputAxis.MoveRight, -1f);
				break;
			case "UI方向右":
				InputController.Instance.InputAxis(EInputAxis.MoveRight, 1f);
				break;
			}
		}
		MobileJoystick?.Tick(delta);
	}

	protected override void OnBeforeHide()
	{
		StopCurrentTalk();
	}

	protected override void OnBeforeDestroy()
	{
		IsWaitingAudioStart = false;
		PianoGameplayController.Instance.ExitPianoGameplay();
		PianoGameplayModel.Instance.ExitGameplay();
		PressedKey.Clear();
		PianoGameplayController.Instance.StopPianoQte();
		PianoGameplayModel.Instance.ClearPianoQteBtnItemList();
		SubtitleAnimPlayer.Clear();
		IsSubtitleFadeOutPlaying = false;
		TipsInTweens = Array.Empty<ULGUIPlayTweenComponent>();
		TipsOutTweens = Array.Empty<ULGUIPlayTweenComponent>();
		ClearDelayHideTimer();
		if (WriterComp != null)
		{
			WriterComp?.Clear();
		}
		WriterComp = null;
		if (AudioComp != null)
		{
			AudioComp?.StopAudio();
		}
		AudioComp = null;
		UnRegisterExtraUiProhibitRefresh();
		DebugHasNextTalk = false;
	}

	public bool CheckCondition()
	{
		if (CurrentInputMode == EBoundInputMode.Touch && MobileJoystick != null)
		{
			return !DisableMove;
		}
		return false;
	}

	public string[] GetDistributeTags()
	{
		return new string[2] { "FightInputRoot.FightInput.AxisInput.MoveInput", "UiInputRoot" };
	}

	protected override void OnAddEventListener()
	{
		CurrentInputMode = EBoundInputMode.None;
		OnInputControllerChange((EInputControllerType)0, (EInputControllerType)0);
		EventSystem.Instance.Add<IClientEventPianoUpdateSubtitle>(EEventName.OnPianoGameplayUpdateSubtitle, OnPianoUpdateSubtitle);
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)RefreshDialogTextLayout);
		EventSystem.Instance.Add<EOperationType, EOperationType>(EEventName.ShowTypeChange, OnShowTypeChange);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Add<EPianoGameplayStage>(EEventName.OnPianoGameplayStageChanged, OnPianoGameplayStageChanged);
		EventSystem.Instance.Add<bool, float>(EEventName.OnUiTextEnableUseDebugFixedDuration, OnUiTextEnableUseDebugFixedDuration);
	}

	protected override void OnRemoveEventListener()
	{
		UnbindAllInput();
		EventSystem.Instance.Remove<IClientEventPianoUpdateSubtitle>(EEventName.OnPianoGameplayUpdateSubtitle, OnPianoUpdateSubtitle);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)RefreshDialogTextLayout);
		EventSystem.Instance.Remove<EOperationType, EOperationType>(EEventName.ShowTypeChange, OnShowTypeChange);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Remove<EPianoGameplayStage>(EEventName.OnPianoGameplayStageChanged, OnPianoGameplayStageChanged);
		EventSystem.Instance.Remove<bool, float>(EEventName.OnUiTextEnableUseDebugFixedDuration, OnUiTextEnableUseDebugFixedDuration);
	}

	protected void AddInputEvent()
	{
		InputDistributeController.Instance.BindAxis("NavigationTopDown", OnAxis);
		InputDistributeController.Instance.BindAxis("NavigationLeftRight", OnAxis);
		InputDistributeController.Instance.BindAction("UI方向上", OnInput);
		InputDistributeController.Instance.BindAction("UI方向下", OnInput);
		InputDistributeController.Instance.BindAction("UI方向左", OnInput);
		InputDistributeController.Instance.BindAction("UI方向右", OnInput);
	}

	protected void RemoveInputEvent()
	{
		InputDistributeController.Instance.UnBindAxis("NavigationTopDown", OnAxis);
		InputDistributeController.Instance.UnBindAxis("NavigationLeftRight", OnAxis);
		InputDistributeController.Instance.UnBindAction("UI方向上", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向下", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向左", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向右", OnInput);
	}

	private void OnAxis(string axisName, float value, InputIdentification inputIdentification)
	{
		if (DisableMove)
		{
			return;
		}
		bool flag = false;
		if (axisName == "NavigationTopDown")
		{
			InputController.Instance.InputAxis(EInputAxis.MoveForward, value);
			if (value != 0f)
			{
				flag = true;
			}
		}
		else if (axisName == "NavigationLeftRight")
		{
			InputController.Instance.InputAxis(EInputAxis.MoveRight, value);
			if (value != 0f)
			{
				flag = true;
			}
		}
		if (flag)
		{
			TryPlayTipsOut();
		}
	}

	private void OnInput(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (!DisableMove)
		{
			if (actionType == InputDistributeDefine.EActionType.Press)
			{
				PressedKey.Add(actionName);
				TryPlayTipsOut();
			}
			else
			{
				PressedKey.Remove(actionName);
			}
		}
	}

	private void OnPianoKeyInput(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		PianoGameplayController.Instance.ExecutePianoSequenceEvent(actionName);
		if (actionType == InputDistributeDefine.EActionType.Press)
		{
			PianoGameplayController.Instance.OnPianoQteInput(actionName);
		}
	}

	private void OnAutoPlayButtonClick()
	{
		bool pianoAutoPlay = !PianoGameplayController.Instance.IsPianoAutoPlayEnabled();
		PianoGameplayController.Instance.SetPianoAutoPlay(pianoAutoPlay);
		RefreshAutoPlayState();
	}

	private void RefreshAutoPlayState()
	{
		bool flag = PianoGameplayController.Instance.IsPianoAutoPlayEnabled();
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
	}

	private void ToggleEnableMoveInput(bool enable)
	{
		if (DisableMove == !enable)
		{
			return;
		}
		DisableMove = !enable;
		if (DisableMove)
		{
			PressedKey.Clear();
		}
		if (MobileJoystick != null)
		{
			MobileJoystick.SetEnable(enable);
			if (enable)
			{
				MobileJoystick.ShowBattleVisibleChildView();
			}
			else
			{
				MobileJoystick.HideBattleVisibleChildView();
			}
		}
		InputDistributeController.Instance.RefreshInputTag();
	}

	[AsyncStateMachine(typeof(_003CInitMobileJoystick_003Ed__51))]
	private UniTask InitMobileJoystick()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMobileJoystick_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMobileJoystick_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnShowTypeChange(EOperationType last, EOperationType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)now == 1)
		{
			BindTouchInput();
		}
		else
		{
			UnbindTouchInput();
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		EBoundInputMode eBoundInputMode = EBoundInputMode.None;
		if (Info.Instance.IsInTouch())
		{
			eBoundInputMode = EBoundInputMode.Touch;
		}
		else if (Info.Instance.IsInGamepad())
		{
			eBoundInputMode = EBoundInputMode.Gamepad;
		}
		else if (Info.Instance.IsInKeyBoard())
		{
			eBoundInputMode = EBoundInputMode.MouseKeyboard;
		}
		if (eBoundInputMode != CurrentInputMode)
		{
			UnbindAllInput();
			CurrentInputMode = eBoundInputMode;
			switch (eBoundInputMode)
			{
			case EBoundInputMode.MouseKeyboard:
				BindKeyBoardInput();
				break;
			case EBoundInputMode.Touch:
				BindTouchInput();
				break;
			case EBoundInputMode.Gamepad:
				BindGamepadInput();
				break;
			}
		}
	}

	private void UnbindAllInput()
	{
		switch (CurrentInputMode)
		{
		case EBoundInputMode.MouseKeyboard:
			UnbindKeyBoardInput();
			break;
		case EBoundInputMode.Touch:
			UnbindTouchInput();
			break;
		case EBoundInputMode.Gamepad:
			UnbindGamepadInput();
			break;
		}
	}

	private void BindKeyBoardInput()
	{
		InputDistributeController.Instance.BindAction("UI方向上", OnInput);
		InputDistributeController.Instance.BindAction("UI方向下", OnInput);
		InputDistributeController.Instance.BindAction("UI方向左", OnInput);
		InputDistributeController.Instance.BindAction("UI方向右", OnInput);
	}

	private void UnbindKeyBoardInput()
	{
		InputDistributeController.Instance.UnBindAction("UI方向上", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向下", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向左", OnInput);
		InputDistributeController.Instance.UnBindAction("UI方向右", OnInput);
	}

	private void BindTouchInput()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (MobileJoystick == null)
		{
			InitMobileJoystick();
		}
		else
		{
			MobileJoystick.SetActive(visibility: true);
		}
	}

	private void UnbindTouchInput()
	{
		if (MobileJoystick != null)
		{
			MobileJoystick.SetActive(visibility: false);
			return;
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void BindGamepadInput()
	{
		InputDistributeController.Instance.BindAxis("NavigationTopDown", OnAxis);
		InputDistributeController.Instance.BindAxis("NavigationLeftRight", OnAxis);
	}

	private void UnbindGamepadInput()
	{
		InputDistributeController.Instance.UnBindAxis("NavigationTopDown", OnAxis);
		InputDistributeController.Instance.UnBindAxis("NavigationLeftRight", OnAxis);
	}

	public AUIContainerActor? GetSceneCaptureViewAttachActor()
	{
		UUIItem? item = GetItem(5);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIContainerActor val = (AUIContainerActor)(object)((obj is AUIContainerActor) ? obj : null);
		if (val == null)
		{
			return null;
		}
		return val;
	}

	public void RefreshViewportLayout()
	{
		RefreshDialogTextLayout();
	}

	private void OnPianoUpdateSubtitle(IClientEventPianoUpdateSubtitle @event)
	{
		(SetPlotMode, ShowTalk)? tuple = AnimatedScreenTextController.Instance.ParseFlow(@event.Flow);
		if (tuple.HasValue)
		{
			StopCurrentTalk();
			CurrentPlotMode = tuple.Value.Item1;
			UUIItem? dialogTextItem = DialogTextItem;
			if (dialogTextItem != null)
			{
				dialogTextItem.SetUIActive(true);
			}
			UpdatePlotMode();
			CurrentShowTalk = tuple.Value.Item2;
			CurrentTalkItemIndex = -1;
			PlayNextTalk();
			ToggleEnableMoveInput(!@event.DisableMove);
		}
	}

	private void UpdatePlotMode()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected I4, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected I4, but got Unknown
		if (CurrentPlotMode != null && CurrentPlotMode.UiStyle != null && CurrentPlotMode.UiStyle.UiStyle != null && DialogText != null)
		{
			IUiStyleBaseOfLevelD uiStyle = CurrentPlotMode.UiStyle.UiStyle;
			IUiStylePlayPianoOfLevelD val = (IUiStylePlayPianoOfLevelD)(object)((uiStyle is IUiStylePlayPianoOfLevelD) ? uiStyle : null);
			SubtitleFadeInEffect = ((int?)val.FadeInEffect).GetValueOrDefault();
			SubtitleFadeOutEffect = ((int?)val.FadeOutEffect).GetValueOrDefault();
			DialogText.SetFontSize((float)val.FontSize);
			RefreshDialogTextLayout();
			if (PianoGameplayModel.Instance.UiTextDebugEnable)
			{
				DialogTextDelayHideDuration = PianoGameplayModel.Instance.UiTextDebugFixedDuration.GetValueOrDefault();
			}
			else
			{
				DialogTextDelayHideDuration = val.Duration * 1000f;
			}
		}
	}

	private void PlayNextTalk()
	{
		StopCurrentTalk();
		CurrentTalkItemIndex++;
		if (CurrentTalkItemIndex >= CurrentShowTalk.TalkItems.Count)
		{
			UUIItem? dialogTextItem = DialogTextItem;
			if (dialogTextItem != null)
			{
				dialogTextItem.SetUIActive(false);
			}
			ToggleEnableMoveInput(enable: true);
			DebugHasNextTalk = false;
			return;
		}
		CurrentTalkItem = CurrentShowTalk.TalkItems[CurrentTalkItemIndex];
		DialogText.SetText("", true);
		if (AudioComp == null)
		{
			AudioComp = new PlotTextAudioComponent();
			AudioComp.Init(new PlotTextAudioComponentContext
			{
				OnAudioStartDelegate = OnAudioStart,
				OnAudioEndDelegate = OnAudioEnd,
				OnAudioLoadTimeoutDelegate = OnAudioEnd
			});
		}
		IsWaitingAudioStart = true;
		IsAudioPlaying = true;
		if (!AudioComp.TryPlayTalkAudioByTalkItem(CurrentTalkItem))
		{
			OnAudioEnd();
		}
	}

	private void PlayTextAppear()
	{
		IsWaitingAudioStart = false;
		LguiUtil.Instance.SetLocalTextNew(DialogText, CurrentTalkItem.TidTalk ?? "");
		IsTextWriterPlaying = true;
		if (SubtitleAnimPlayer.HasFadeIn(SubtitleFadeInEffect))
		{
			SubtitleAnimPlayer.PlayIn(SubtitleFadeInEffect, OnTextAppearComplete);
			return;
		}
		if (WriterComp != null)
		{
			WriterComp.Play();
			return;
		}
		SubtitleAnimPlayer.ShowImmediately();
		OnTextAppearComplete();
	}

	private void ClearDelayHideTimer()
	{
		TimerHandle? delayHideTimer = DelayHideTimer;
		if (delayHideTimer != null && delayHideTimer.Valid())
		{
			TimerSystem.Instance.Remove(DelayHideTimer);
		}
		DelayHideTimer = null;
	}

	private void StopCurrentTalk()
	{
		IsWaitingAudioStart = false;
		DebugHasNextTalk = false;
		IsAudioPlaying = false;
		IsTextWriterPlaying = false;
		IsSubtitleFadeOutPlaying = false;
		ClearDelayHideTimer();
		WriterComp?.Stop();
		AudioComp?.StopAudio();
		SubtitleAnimPlayer.Stop();
	}

	private void OnTextAppearComplete()
	{
		if (IsTextWriterPlaying)
		{
			IsTextWriterPlaying = false;
			TryStartDelayHideTimer();
		}
	}

	private void FinishCurrentTalk(float deltaTime)
	{
		ClearDelayHideTimer();
		if (!IsSubtitleFadeOutPlaying)
		{
			IsSubtitleFadeOutPlaying = true;
			SubtitleAnimPlayer.PlayOut(SubtitleFadeOutEffect, OnSubtitleFadeOutComplete);
		}
	}

	private void OnSubtitleFadeOutComplete()
	{
		if (IsSubtitleFadeOutPlaying)
		{
			IsSubtitleFadeOutPlaying = false;
			PlayNextTalk();
		}
	}

	private void OnAudioStart()
	{
		if (IsWaitingAudioStart)
		{
			PlayTextAppear();
		}
	}

	private void OnAudioEnd()
	{
		if (IsAudioPlaying)
		{
			IsAudioPlaying = false;
			if (IsWaitingAudioStart)
			{
				PlayTextAppear();
			}
			else
			{
				TryStartDelayHideTimer();
			}
		}
	}

	private void TryStartDelayHideTimer()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		if (!IsTextWriterPlaying && !IsAudioPlaying && !IsSubtitleFadeOutPlaying && DelayHideTimer == null)
		{
			if (DialogTextDelayHideDuration < 0f)
			{
				DebugHasNextTalk = true;
				return;
			}
			DebugHasNextTalk = false;
			DelayHideTimer = ((DialogTextDelayHideDuration < 20f) ? TimerSystem.Instance.Next((TTimerAction)FinishCurrentTalk, (Stat)null, (string)null) : TimerSystem.Instance.Delay((TTimerAction)FinishCurrentTalk, DialogTextDelayHideDuration, (Stat)null, (string)null, true, 1f));
		}
	}

	private void OnTextWriterAnimComplete()
	{
		if (!SubtitleAnimPlayer.HasFadeIn(SubtitleFadeInEffect))
		{
			OnTextAppearComplete();
		}
	}

	private void RefreshDialogTextLayout()
	{
		if (RootItem == null)
		{
			return;
		}
		float width = RootItem.GetWidth();
		float height = RootItem.GetHeight();
		PianoGameplayController.Instance.RefreshSplitScreenFov(width, height);
		if (DialogText == null)
		{
			return;
		}
		SetPlotMode? currentPlotMode = CurrentPlotMode;
		object obj;
		if (currentPlotMode == null)
		{
			obj = null;
		}
		else
		{
			IPlotModeUiStyleLevelD uiStyle = currentPlotMode.UiStyle;
			obj = ((uiStyle != null) ? uiStyle.UiStyle : null);
		}
		if (obj == null)
		{
			return;
		}
		UUIItem? dialogTextItem = DialogTextItem;
		if (dialogTextItem != null && dialogTextItem.bIsUIActive)
		{
			IUiStyleBaseOfLevelD uiStyle2 = CurrentPlotMode.UiStyle.UiStyle;
			IUiStylePlayPianoOfLevelD val = (IUiStylePlayPianoOfLevelD)(object)((uiStyle2 is IUiStylePlayPianoOfLevelD) ? uiStyle2 : null);
			if (val.Position.X.HasValue)
			{
				((UUIItem)DialogText).SetAnchorOffsetX(width * val.Position.X.Value);
			}
			if (val.Position.Y.HasValue)
			{
				((UUIItem)DialogText).SetAnchorOffsetY(height * val.Position.Y.Value);
			}
			if (val.TextBoxSize.X.HasValue && val.TextBoxSize.X > 0f)
			{
				((UUIItem)DialogText).SetWidth(width * val.TextBoxSize.X.Value);
			}
			if (val.TextBoxSize.Y.HasValue && val.TextBoxSize.Y > 0f)
			{
				((UUIItem)DialogText).SetHeight(height * val.TextBoxSize.Y.Value);
			}
		}
	}

	private void OnPianoGameplayStageChanged(EPianoGameplayStage stage)
	{
		ToggleEnableMoveInput(stage == EPianoGameplayStage.Normal);
		if (stage == EPianoGameplayStage.Normal)
		{
			PlayTipsTweens(TipsInTweens);
		}
	}

	private void TryPlayTipsOut()
	{
		if (PianoGameplayModel.Instance.GameplayStage == EPianoGameplayStage.Normal && IsFirstInput)
		{
			IsFirstInput = false;
			StopTipsTweens(TipsInTweens);
			PlayTipsTweens(TipsOutTweens);
		}
	}

	private void InitTips()
	{
		TipsInTweens = Array.Empty<ULGUIPlayTweenComponent>();
		TipsOutTweens = Array.Empty<ULGUIPlayTweenComponent>();
		UUIItem item = GetItem(15);
		UUIItem item2 = GetItem(16);
		ULGUIPlayTweenComponent[] tipsTweens = GetTipsTweens(item);
		ULGUIPlayTweenComponent[] tipsTweens2 = GetTipsTweens(item2);
		if (tipsTweens.Length == 0 || tipsTweens2.Length == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("TipsIn", 15);
			buffer[1] = ("TipsInCount", tipsTweens.Length);
			buffer[2] = ("TipsOut", 16);
			buffer[3] = ("TipsOutCount", tipsTweens2.Length);
			instance.Warn((ELogModule)46, (ELogAuthor)94, "提示动画节点或Tween缺失，按无动画处理", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			TipsInTweens = tipsTweens;
			TipsOutTweens = tipsTweens2;
		}
	}

	private ULGUIPlayTweenComponent[] GetTipsTweens(UUIItem? item)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ((item != null && ((UnrealObject)item).IsValid()) ? ((UActorComponent)item).GetOwner() : null);
		if (val == null)
		{
			return Array.Empty<ULGUIPlayTweenComponent>();
		}
		TArray<UActorComponent> val2 = val.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val2.Num();
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>(num);
		for (int i = 0; i < num; i++)
		{
			UActorComponent val3 = val2.Get(i);
			ULGUIPlayTweenComponent val4 = (ULGUIPlayTweenComponent)(object)((val3 is ULGUIPlayTweenComponent) ? val3 : null);
			if (val4 != null && ((UnrealObject)val4).IsValid() && val4.GetPlayTween() != null)
			{
				list.Add(val4);
			}
		}
		return list.ToArray();
	}

	private void PlayTipsTweens(ULGUIPlayTweenComponent[] tweens)
	{
		foreach (ULGUIPlayTweenComponent val in tweens)
		{
			if (((UnrealObject)val).IsValid())
			{
				val.Play();
			}
		}
	}

	private void StopTipsTweens(ULGUIPlayTweenComponent[] tweens)
	{
		foreach (ULGUIPlayTweenComponent val in tweens)
		{
			if (((UnrealObject)val).IsValid())
			{
				val.Stop();
			}
		}
	}

	private void OnUiTextEnableUseDebugFixedDuration(bool enable, float duration)
	{
		TimerHandle? delayHideTimer = DelayHideTimer;
		bool num = delayHideTimer != null && delayHideTimer.Valid();
		ClearDelayHideTimer();
		if (enable)
		{
			DialogTextDelayHideDuration = duration;
		}
		else
		{
			SetPlotMode? currentPlotMode = CurrentPlotMode;
			object obj;
			if (currentPlotMode == null)
			{
				obj = null;
			}
			else
			{
				IPlotModeUiStyleLevelD uiStyle = currentPlotMode.UiStyle;
				obj = ((uiStyle != null) ? uiStyle.UiStyle : null);
			}
			if (obj != null)
			{
				IUiStyleBaseOfLevelD uiStyle2 = CurrentPlotMode.UiStyle.UiStyle;
				IUiStylePlayPianoOfLevelD val = (IUiStylePlayPianoOfLevelD)(object)((uiStyle2 is IUiStylePlayPianoOfLevelD) ? uiStyle2 : null);
				DialogTextDelayHideDuration = val.Duration * 1000f;
			}
		}
		if (num || DebugHasNextTalk)
		{
			TryStartDelayHideTimer();
		}
	}

	private void DebugShowWidthHeightRatio()
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (!PianoGameplayModel.Instance.UiTextDebugShowWidthHeightRatio)
		{
			return;
		}
		UUIItem? dialogTextItem = DialogTextItem;
		if (dialogTextItem != null && dialogTextItem.bIsUIActive)
		{
			UWorld world = GlobalData.World;
			if (world != null)
			{
				float width = RootItem.GetWidth();
				float height = RootItem.GetHeight();
				float value = DialogTextItem.GetWidth() / width;
				float value2 = DialogTextItem.GetHeight() / height;
				float value3 = DialogTextItem.GetAnchorOffsetX() / width;
				float value4 = DialogTextItem.GetAnchorOffsetY() / height;
				UKismetSystemLibrary.PrintString((UObject)(object)world, $"当前UI字幕宽高比: [{value}:{value2}]\n 当前UI字幕位置比例: [{value3}:{value4}]", true, true, (Nullable)new FLinearColor(0f, 1f, 0f, 1f), 5f);
			}
		}
	}
}

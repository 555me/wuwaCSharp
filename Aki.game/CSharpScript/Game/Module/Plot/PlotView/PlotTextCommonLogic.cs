using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Plot.PlotView;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotTextCommonLogic : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDestroyPortraitItem_003Ed__125 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotTextCommonLogic _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotTextCommonLogic plotTextCommonLogic = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				if (PlotModel.Instance.IsShowingHeadIcon)
				{
					PlotModel.Instance.IsShowingHeadIcon = false;
					PlotPortraitItemBase portraitItem = plotTextCommonLogic.PortraitItem;
					plotTextCommonLogic.PortraitItem = null;
					if (portraitItem != null)
					{
						UniTask val2 = portraitItem.CloseAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDestroyPortraitItem_003Ed__125>(ref val, ref this);
							return;
						}
						goto IL_008e;
					}
				}
				goto end_IL_000e;
				IL_008e:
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
	private struct _003COpenPortraitItemAsync_003Ed__123 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotTextCommonLogic _003C_003E4__this;

		public bool useMecha;

		public UUIItem rootItem;

		public IHeadStyle headStyle;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotTextCommonLogic plotTextCommonLogic = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00df;
				}
				if (!plotTextCommonLogic.IsPortraitCleared)
				{
					if (useMecha)
					{
						PlotMechaPortraitItem plotMechaPortraitItem = new PlotMechaPortraitItem();
						if (plotTextCommonLogic.Parent is PlotViewHud plotViewHud)
						{
							plotMechaPortraitItem.ParentItemGetter = plotViewHud.GetCommunicationParentAsync;
							plotMechaPortraitItem.VisibilityGetter = plotViewHud.CanDisplayCommunication;
						}
						plotTextCommonLogic.PortraitItem = plotMechaPortraitItem;
					}
					else
					{
						plotTextCommonLogic.PortraitItem = new PlotPortraitItem();
					}
					UniTask val2 = plotTextCommonLogic.PortraitItem.OpenAsync(rootItem, headStyle);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenPortraitItemAsync_003Ed__123>(ref val, ref this);
						return;
					}
					goto IL_00df;
				}
				goto end_IL_000e;
				IL_00df:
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
	private struct _003CRebuildPortraitItemAsync_003Ed__124 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotTextCommonLogic _003C_003E4__this;

		public Func<bool> shouldRebuild;

		public UUIItem rootItem;

		public IHeadStyle headStyle;

		public bool useMecha;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotTextCommonLogic plotTextCommonLogic = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0136;
				}
				UniTask val2;
				if (!plotTextCommonLogic.IsPortraitCleared && PlotModel.Instance.IsShowingHeadIcon)
				{
					PlotPortraitItemBase portraitItem = plotTextCommonLogic.PortraitItem;
					plotTextCommonLogic.PortraitItem = null;
					if (portraitItem != null)
					{
						val2 = portraitItem.CloseAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRebuildPortraitItemAsync_003Ed__124>(ref val, ref this);
							return;
						}
						goto IL_009a;
					}
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_009a:
				val.GetResult();
				goto IL_00a1;
				IL_00a1:
				if (!plotTextCommonLogic.IsPortraitCleared && PlotModel.Instance.IsShowingHeadIcon && plotTextCommonLogic.PortraitItem == null && shouldRebuild())
				{
					val2 = plotTextCommonLogic.OpenPortraitItemAsync(rootItem, headStyle, useMecha);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRebuildPortraitItemAsync_003Ed__124>(ref val, ref this);
						return;
					}
					goto IL_0136;
				}
				goto end_IL_000e;
				IL_0136:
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

	private int OPTIONHEIGHT_OFFSET = 265;

	private int DEFAULT_AUTO_SCROLL_DELAY_CHAR_NUM = 25;

	private int LEVEL_C_PLOT_VIEW_AUTO_SELECT_EXTRA_WAIT_TIME = 3000;

	private int BREAK_TIME = 1000;

	private int MAX_LOAD_AUDIO_TIME = 3000;

	public const int PLAY_FLAG = 8;

	public ITalkItem? CurrentContent;

	private string CurLang = "";

	private readonly float TextScrollViewPrefabHeight;

	private IPostAkEventType? LastEndAkEvent;

	private readonly GenericLayout<PlotOptionItem, object?>? OptionLayout;

	private PlotOptionItem? SelectedPlotOptionItem;

	private bool IsOptionShow;

	public readonly List<PlotOption> CurOption = new List<PlotOption>();

	private TimerHandle? BlockOptionTimer;

	private readonly PlotAutoSelectOptionComponent AutoSelectOptionComponent = new PlotAutoSelectOptionComponent();

	private float OptionLimitTime;

	private float OptionLimitTimeDuration;

	private int TimeoutOptionIndex = -1;

	private bool HasTimeLimitedOption;

	public bool MuteTimeLimitedOption;

	private readonly bool NeedSelectedState;

	protected readonly UUIItem PlotItem;

	protected readonly UUIText NpcName;

	protected readonly UUIText NpcTitle;

	protected readonly UUIText PlotContent;

	protected readonly UUIItem LineItem;

	protected readonly UUIScrollViewComponent? TextScrollView;

	protected readonly ISimulatePlot? Parent;

	protected readonly UUILayoutBase? LayOutBase;

	protected readonly UUIItem? OptionItemBase;

	protected readonly UUISliderComponent? OptionLimitBar;

	protected readonly UUISliderComponent? AutoSelectTimeBar;

	protected readonly UiBehaviorLevelSequence? UiViewSequence;

	protected readonly UUIItem? BlockOption;

	protected readonly UUIItem? OptionAdjustItem;

	protected readonly UUIItem? PnlLayoutTwo;

	private readonly ULGUIPlayTweenComponent? SubtitleAnimation;

	private readonly UUIEffectTextAnimation? SubtitleAnimDataComp;

	public float? PlayDelayTime;

	private TimerHandle? WaitAudioLoadTimer;

	private int PlotPlayEventResult;

	private float AudioDuration;

	private double AudioEndTime;

	private static int CallbackEnableId;

	private Action<float>? PlotAudioEndCallback;

	private Nullable Talker;

	private float AnimOffset = 1f;

	private bool IsPause;

	private bool IsSubmit;

	private bool IsAudioEnd;

	private TimerHandle? ScrollStartTimer;

	private float ScrollTotalTime;

	private float CurrentAnimTime;

	private TimerHandle? TextScrollAnimTimer;

	private TimerHandle? DelayTextScrollAnimTimer;

	public TimerHandle? SubtitleAnimationTimer;

	public bool IsInteraction;

	public bool IsTextAnimPlaying;

	private Action? PlotContentAnimFinishCallback;

	private Action<string>? PlotContentUpdateCallback;

	private PlotPortraitItemBase? PortraitItem;

	private bool IsPortraitCleared;

	public PlotOptionItem[]? Options => (OptionLayout?.GetLayoutItemList())?.ToArray();

	public bool HasOptions
	{
		get
		{
			if (CurrentContent == null || CurrentContent.Options == null)
			{
				return false;
			}
			return CurrentContent.Options.Count != 0;
		}
	}

	public PawnInteractController? InteractController
	{
		get
		{
			if (Parent is PlotView plotView)
			{
				return plotView.InteractController;
			}
			return null;
		}
	}

	public PlotTextCommonLogic(UUIItem plotItem, UUIText npcName, UUIText npcTitle, UUIText plotContent, UUIItem lineItem, UUIScrollViewComponent? textScrollView = null, ISimulatePlot? parent = null, UUILayoutBase? layOutBase = null, UUIItem? optionItemBase = null, UUISliderComponent? optionLimitBar = null, UiBehaviorLevelSequence? uiViewSequence = null, UUIItem? blockOption = null, UUIItem? optionAdjustItem = null, UUIItem? importantList = null, UUITexture? importantOptionTipsIcon = null, UUIText? importantOptionTipsText = null, Action<string, UUITexture>? setTextureByPathDelegate = null, UUISliderComponent? autoSelectTimeBar = null, Action? refreshAutoPlayButtonDelegate = null, UUIItem? pnlLayoutTwo = null)
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		PlotItem = plotItem;
		NpcName = npcName;
		NpcTitle = npcTitle;
		PlotContent = plotContent;
		LineItem = lineItem;
		TextScrollView = textScrollView;
		Parent = parent;
		LayOutBase = layOutBase;
		OptionItemBase = optionItemBase;
		OptionLimitBar = optionLimitBar;
		AutoSelectTimeBar = autoSelectTimeBar;
		UiViewSequence = uiViewSequence;
		BlockOption = blockOption;
		OptionAdjustItem = optionAdjustItem;
		PnlLayoutTwo = pnlLayoutTwo;
		PlotItem.SetUIActive(false);
		LineItem.SetUIActive(false);
		UActorComponent componentByClass = ((UActorComponent)PlotContent).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		SubtitleAnimation = (ULGUIPlayTweenComponent?)(object)((componentByClass is ULGUIPlayTweenComponent) ? componentByClass : null);
		UActorComponent componentByClass2 = ((UActorComponent)PlotContent).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		SubtitleAnimDataComp = (UUIEffectTextAnimation?)(object)((componentByClass2 is UUIEffectTextAnimation) ? componentByClass2 : null);
		CurLang = LanguageSystem.Instance.PackageAudio;
		UUIScrollViewComponent? textScrollView2 = TextScrollView;
		float? num;
		if (textScrollView2 == null)
		{
			num = null;
		}
		else
		{
			UUIItem val = ((ULGUIBehaviour)textScrollView2).RootUIComp.Get();
			num = ((val != null) ? new float?(val.GetHeight()) : ((float?)null));
		}
		TextScrollViewPrefabHeight = num ?? 174f;
		IsOptionShow = false;
		UUISliderComponent? optionLimitBar2 = OptionLimitBar;
		if (optionLimitBar2 != null)
		{
			((ULGUIBehaviour)optionLimitBar2).GetRootComponent().SetUIActive(false);
		}
		UUISliderComponent? autoSelectTimeBar2 = AutoSelectTimeBar;
		if (autoSelectTimeBar2 != null)
		{
			((ULGUIBehaviour)autoSelectTimeBar2).GetRootComponent().SetUIActive(false);
		}
		UUIItem? blockOption2 = BlockOption;
		if (blockOption2 != null)
		{
			blockOption2.SetUIActive(false);
		}
		if (LayOutBase != null && OptionItemBase != null)
		{
			OptionItemBase.SetUIActive(false);
			((ULGUIBehaviour)LayOutBase).RootUIComp.Get().SetAlpha(1f);
			UUILayoutBase? layOutBase2 = LayOutBase;
			Func<PlotOptionItem> gridProxyCreateFunction = InitOptionItem;
			AActor owner = ((UActorComponent)OptionItemBase).GetOwner();
			OptionLayout = new GenericLayout<PlotOptionItem, object>(layOutBase2, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
			OptionLayout.SetActive(bActive: false);
		}
		UUIItem? pnlLayoutTwo2 = PnlLayoutTwo;
		if (pnlLayoutTwo2 != null)
		{
			pnlLayoutTwo2.SetUIActive(false);
		}
		UiViewSequence?.AddSequenceFinishEvent("ChoiceClose", OptionsLayoutHide);
		NeedSelectedState = Parent is PlotView;
		AutoSelectOptionComponent.Init(new PlotAutoSelectOptionComponentContext
		{
			OptionLimitBar = OptionLimitBar,
			AutoSelectTimeBar = AutoSelectTimeBar,
			ImportantList = importantList,
			ImportantOptionTipsIcon = importantOptionTipsIcon,
			ImportantOptionTipsText = importantOptionTipsText,
			GetCurrentContentDelegate = () => CurrentContent,
			GetSelectedOptionDelegate = () => SelectedPlotOptionItem,
			GetOptionItemsDelegate = () => Options,
			GetAudioRemainingTimeDelegate = GetCurrentAudioRemainingTime,
			GetAutoSelectExtraWaitTimeDelegate = GetAutoSelectExtraWaitTime,
			SelectOptionByIndexDelegate = SelectOptionByIndex,
			SetTextureByPathDelegate = setTextureByPathDelegate,
			RefreshAutoPlayButtonDelegate = refreshAutoPlayButtonDelegate
		});
	}

	private void OptionsLayoutHide(string _)
	{
		if (!IsOptionShow)
		{
			OptionLayout?.SetActive(bActive: false);
			UUIItem? pnlLayoutTwo = PnlLayoutTwo;
			if (pnlLayoutTwo != null)
			{
				pnlLayoutTwo.SetUIActive(false);
			}
			UUISliderComponent? optionLimitBar = OptionLimitBar;
			if (optionLimitBar != null)
			{
				((ULGUIBehaviour)optionLimitBar).GetRootComponent().SetUIActive(false);
			}
			UUISliderComponent? autoSelectTimeBar = AutoSelectTimeBar;
			if (autoSelectTimeBar != null)
			{
				((ULGUIBehaviour)autoSelectTimeBar).GetRootComponent().SetUIActive(false);
			}
		}
	}

	public void OnBeforeHide()
	{
		ClearPlotContent();
		TimerHandle? blockOptionTimer = BlockOptionTimer;
		if (blockOptionTimer != null)
		{
			blockOptionTimer.Remove();
		}
		BlockOptionTimer = null;
		AutoSelectOptionComponent.Clear();
		OptionLayout?.SetActive(bActive: false);
		UUIItem? pnlLayoutTwo = PnlLayoutTwo;
		if (pnlLayoutTwo != null)
		{
			pnlLayoutTwo.SetUIActive(false);
		}
	}

	public void Clear()
	{
		IsPortraitCleared = true;
		RemoveSubtitleAnimationTimer();
		ClearCurPlayAudio();
		if (PlotModel.Instance.IsShowingHeadIcon)
		{
			PlotModel.Instance.IsShowingHeadIcon = false;
			PortraitItem?.Destroy();
			PortraitItem = null;
		}
		TimerHandle? scrollStartTimer = ScrollStartTimer;
		if (scrollStartTimer != null)
		{
			scrollStartTimer.Remove();
		}
		ScrollStartTimer = null;
		RemoveTextAnimTimer();
		AutoSelectOptionComponent.Clear();
		HandleAkEvent(isStart: false);
		LastEndAkEvent = null;
	}

	private PlotOptionItem InitOptionItem()
	{
		PlotOptionItem plotOptionItem = new PlotOptionItem(Parent);
		plotOptionItem.BindOnHover(OnPlotOptionItemHover);
		plotOptionItem.BindOnUnHover(OnPlotOptionItemUnHover);
		return plotOptionItem;
	}

	private void OnPlotOptionItemUnHover(PlotOptionItem plotOptionItem)
	{
		if (!NeedSelectedState)
		{
			plotOptionItem.SetSelectedDisplay(value: false);
		}
	}

	private void OnPlotOptionItemHover(PlotOptionItem plotOptionItem)
	{
		SelectedPlotOptionItem?.SetSelectedDisplay(value: false);
		SelectedPlotOptionItem = plotOptionItem;
		plotOptionItem.SetSelectedDisplay(value: true);
		AutoSelectOptionComponent.OnSelectedOptionChanged();
	}

	public void ShowOptions()
	{
		if (HasOptions)
		{
			PlotModel.Instance.OptionEnable = true;
			SetOptionsShow(value: true);
			CurOption.Clear();
			CurOption.AddRange(FilterOption(CurrentContent.Options));
			OptionLayout.RefreshByData(new List<object>(CurOption), () =>
			{
				HandleOptionState();
				AutoSelectOptionComponent.OnOptionsShow();
			});
		}
	}

	public void ClearOptions()
	{
		CurOption.Clear();
		SetOptionsShow(value: false);
		SelectedPlotOptionItem = null;
		AutoSelectOptionComponent.Clear();
	}

	public void OnAutoPlayStateChanged()
	{
		AutoSelectOptionComponent.OnAutoPlayStateChanged();
	}

	public void OnImmersiveInputStateChange()
	{
		AutoSelectOptionComponent.OnImmersiveInputStateChange();
	}

	private void HandleOptionState()
	{
		if (NeedSelectedState)
		{
			SelectedPlotOptionItem?.SetSelectedDisplay(value: false);
			SelectedPlotOptionItem = PlotAutoSelectOptionComponent.GetDefaultSelectedOptionItem(GetDisplayOptionItems(), CurrentContent);
			if (SelectedPlotOptionItem != null)
			{
				SelectedPlotOptionItem.SetSelectedDisplay(value: true);
				AutoSelectOptionComponent.OnSelectedOptionChanged();
				UiNavigationNewController.Instance.SetNavigationFocusForView(((ULGUIBehaviour)SelectedPlotOptionItem.GetToggleItem()).GetRootComponent(), checkDirty: true);
			}
		}
	}

	private PlotOptionItem[] GetDisplayOptionItems()
	{
		List<PlotOptionItem> list = new List<PlotOptionItem>();
		int displayGridEndIndex = OptionLayout.GetDisplayGridEndIndex();
		for (int i = 0; i <= displayGridEndIndex; i++)
		{
			PlotOptionItem layoutItemByIndex = OptionLayout.GetLayoutItemByIndex(i);
			if (layoutItemByIndex != null)
			{
				list.Add(layoutItemByIndex);
			}
		}
		return list.ToArray();
	}

	public void SetOptionsShow(bool value)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		if (value == IsOptionShow)
		{
			return;
		}
		IsOptionShow = value;
		if (value)
		{
			OptionLayout.SetActive(bActive: true);
			UUIItem? pnlLayoutTwo = PnlLayoutTwo;
			if (pnlLayoutTwo != null)
			{
				pnlLayoutTwo.SetUIActive(true);
			}
			UiViewSequence?.PlaySequence("ChoiceStart");
			if (BlockOption != null)
			{
				BlockOption.SetUIActive(true);
				BlockOptionTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					BlockOption.SetUIActive(false);
					BlockOptionTimer = null;
				}), PlotModel.Instance.PlotGlobalConfig.ProtectOptionTime, (Stat)null, (string)null, true, 1f);
			}
			return;
		}
		UiViewSequence?.PlaySequence("ChoiceClose");
		if (BlockOption != null)
		{
			BlockOption.SetUIActive(false);
			TimerHandle? blockOptionTimer = BlockOptionTimer;
			if (blockOptionTimer != null)
			{
				blockOptionTimer.Remove();
			}
			BlockOptionTimer = null;
		}
	}

	private List<PlotOption> FilterOption(List<ITalkOption> options)
	{
		List<PlotOption> list = new List<PlotOption>();
		for (int i = 0; i < options.Count; i++)
		{
			ITalkOption val = options[i];
			bool flag = PlotModel.Instance.CheckOptionCondition(val, i, CurrentContent);
			if (flag || val.OptionLockTip != null)
			{
				PlotOption item = new PlotOption
				{
					Config = val,
					ConditionCheck = flag,
					OnClick = OnOptionSelected
				};
				list.Add(item);
			}
		}
		return list;
	}

	private void OnOptionSelected()
	{
		AutoSelectOptionComponent.OnOptionSelected();
	}

	private void SelectOptionByIndex(int optionIndex)
	{
		if (SequenceModel.Instance.IsPlaying)
		{
			SequenceController.Instance.SelectOption(optionIndex, CurrentContent.Id);
			return;
		}
		ITalkOption val = CurrentContent.Options[optionIndex];
		FlowController.Instance.FlowShowTalk.SelectOption(optionIndex, val.Actions);
	}

	public void InitInteractOptions()
	{
		if (InteractController != null)
		{
			PlotModel.Instance.OptionEnable = true;
			SetOptionsShow(value: true);
			List<CommonInteractOption> showOptions = InteractController.ShowOptions;
			OptionLayout.RefreshByData(new List<object>(showOptions), HandleOptionState);
		}
	}

	public void UpdatePlotSubtitle(ITalkItem inPlotSubtitleInfo)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		bool flag = false;
		if ((int)inPlotSubtitleInfo.Type.GetValueOrDefault() == 3)
		{
			flag = ((ITalkItemSystemOption)((inPlotSubtitleInfo is ITalkItemSystemOption) ? inPlotSubtitleInfo : null)).OptionConfig.KeepPreTalkItem == true;
		}
		if (!flag)
		{
			ClearPlotContent();
		}
		IsInteraction = false;
		PlaySubtitle(inPlotSubtitleInfo);
	}

	public void ClearPlotContent(bool keepCurrentContent = false)
	{
		UUIScrollViewComponent? textScrollView = TextScrollView;
		if (textScrollView != null)
		{
			textScrollView.SetScrollProgress(0f);
		}
		HandleAkEvent(isStart: false);
		Talker = null;
		IsPause = false;
		IsSubmit = false;
		IsAudioEnd = false;
		AnimOffset = 1f;
		RemoveSubtitleAnimationTimer();
		ClearCurPlayAudio();
		RemoveTextAnimTimer();
		TimerHandle? scrollStartTimer = ScrollStartTimer;
		if (scrollStartTimer != null)
		{
			scrollStartTimer.Remove();
		}
		ScrollStartTimer = null;
		if (!keepCurrentContent)
		{
			CurrentContent = null;
		}
	}

	static PlotTextCommonLogic()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CallbackEnableId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		CallbackEnableId = 0;
	}

	private bool PlayTone(bool hasSubtitle = true)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (IsAudioEnd)
		{
			return false;
		}
		if (CurrentContent.UniversalTone != null)
		{
			IUniversalTone universalTone = CurrentContent.UniversalTone;
			int? num;
			if (!universalTone.TimberId.HasValue)
			{
				ref Nullable talker = ref Talker;
				if (!talker.HasValue)
				{
					num = null;
				}
				else
				{
					Speaker valueOrDefault = talker.GetValueOrDefault();
					num = valueOrDefault.TimberId;
				}
			}
			else
			{
				num = universalTone.TimberId;
			}
			int? num2 = num;
			int universalToneId = universalTone.UniversalToneId;
			if (num2.HasValue)
			{
				Nullable config = ConfigInterjectionByTimberIdAndUniversalToneId.GetConfig(num2.Value, universalToneId, true);
				if (config.HasValue)
				{
					PlayTalkInterjection(config.Value, hasSubtitle);
					return true;
				}
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("timberId", num2);
			buffer[1] = ("universalToneId", universalToneId);
			instance.Warn((ELogModule)115, (ELogAuthor)27, "通用语气配置无法获取，策划检查配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		return false;
	}

	private void HandleAkEvent(bool isStart)
	{
		if (isStart)
		{
			PlayAkEvent(CurrentContent.TalkAkEvent);
			LastEndAkEvent = CurrentContent.TalkEndAkEvent;
		}
		else
		{
			PlayAkEvent(LastEndAkEvent);
			LastEndAkEvent = null;
		}
	}

	private void PlayAkEvent(IPostAkEventType? config)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (config == null)
		{
			return;
		}
		string text = "";
		EPostAkEvent type = config.Type;
		switch ((int)type)
		{
		case 1:
			text = ((IPostAkEventTargeted)config).AkEvent;
			break;
		case 0:
			text = ((IPostAkEventGlobal)config).AkEvent;
			break;
		case 2:
			text = ((IPostAkEventMap)config).AkEvent;
			break;
		case 3:
			text = ((IPostAkEventMusicSubtitle)config).AkEvent;
			break;
		}
		text = AudioSystem.Instance.parseAudioEventPath(text);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if ((int)config.Type == 0)
		{
			AudioSystem.Instance.PostEvent(text);
		}
		else
		{
			if ((int)config.Type != 1)
			{
				return;
			}
			int entityId = ((IPostAkEventTargeted)config).EntityId;
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId == null)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
				return;
			}
			AActor val = ((Entity)entityByPbDataId.Entity).GetComponent<BaseActorComponent>()?.Owner;
			if (val == null || !((UnrealObject)val).IsValid())
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "未能获取到该实体对应的有效Actor", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			}
			else
			{
				AudioSystem.Instance.PostEvent(text, val, (Nullable)null);
			}
		}
	}

	private bool PlayTalkAudio()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected Obj, but got Unknown
		if (IsAudioEnd)
		{
			return false;
		}
		if (CurLang != LanguageSystem.Instance.PackageAudio)
		{
			CurLang = LanguageSystem.Instance.PackageAudio;
			ClearCurPlayAudio();
		}
		if (PlotPlayEventResult != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)2, (Nullable)new ExecuteActionArgs((int?)BREAK_TIME, (Nullable)null, (AActor)null));
			HandlePlotLogic();
			return true;
		}
		if (WaitAudioLoadTimer != null)
		{
			WaitAudioLoadTimer.Resume();
			return true;
		}
		Nullable val = ((CurrentContent.PlayVoice == true) ? ConfigPlotAudioById.GetConfig(CurrentContent.TidTalk, true) : ((Nullable)null));
		if (!val.HasValue)
		{
			return false;
		}
		PlotAudio value = val.Value;
		float num;
		if (value.TailTime >= 0)
		{
			value = val.Value;
			num = value.TailTime;
		}
		else
		{
			num = PlotModel.Instance.PlotGlobalConfig.AudioEndDelay;
		}
		float extraDuration = num;
		value = val.Value;
		Nullable config = ConfigExternalSourceSettingById.GetConfig(value.ExternalSourceSetting, true);
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(val.Value);
		AudioSystem instance = AudioSystem.Instance;
		ExternalSourceSetting value2 = config.Value;
		string text = instance.parseAudioEventPath(value2.SubtitleEvent);
		CallbackEnableId++;
		int id = CallbackEnableId;
		AActor val2 = null;
		AudioSystem instance2 = AudioSystem.Instance;
		PostEventArgs value3 = default;
		value2 = config.Value;
		value3.ExternalSourceName = value2.SubtitleSrc;
		value3.ExternalSourceMediaName = externalSourcesMediaName;
		value3.CallbackMask = (ECallbackMask)8;
		value3.CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Invalid comparison between Unknown and I4
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			if (id == CallbackEnableId)
			{
				if ((int)callbackType == 0)
				{
					IsAudioEnd = true;
					PlotPlayEventResult = 0;
					ResetAudioRemainingTime();
					CallbackEnableId++;
					PlotAudioEndCallback?.Invoke(extraDuration);
				}
				else if ((int)callbackType == 3)
				{
					float audioRemainingTime = ((UAkDurationCallbackInfo)callbackInfo).Duration + extraDuration;
					SetAudioRemainingTime(audioRemainingTime);
					RemoveWaitAudioLoadTimer();
					PlotModel.Instance.PlotTemplate.HandleMouthAnim(CurrentContent);
					if (!IsPause)
					{
						HandlePlotLogic();
					}
				}
			}
		};
		PlotPlayEventResult = instance2.PostEvent(text, val2, (Nullable)value3);
		WaitAudioLoadTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotTextLogic] 加载剧情音频超时，直接显示剧情文本", default(ReadOnlySpan<(string, object)>));
			ClearCurPlayAudio();
			PlayDelayTime = null;
			IsAudioEnd = true;
			PlotAudioEndCallback?.Invoke(0f);
			HandlePlotLogic();
		}), (float)MAX_LOAD_AUDIO_TIME, (Stat)null, (string)null, true, 1f);
		return true;
	}

	private void PlayTalkInterjection(Interjection config, bool hasSubtitle)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		if (WaitAudioLoadTimer != null)
		{
			WaitAudioLoadTimer.Resume();
			return;
		}
		if (CurLang != LanguageSystem.Instance.PackageAudio)
		{
			CurLang = LanguageSystem.Instance.PackageAudio;
			ClearCurPlayAudio();
		}
		if (PlotPlayEventResult != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)2, (Nullable)new ExecuteActionArgs((int?)BREAK_TIME, (Nullable)null, (AActor)null));
			if (hasSubtitle)
			{
				HandlePlotLogic();
			}
			return;
		}
		string eventName = AudioSystem.Instance.parseAudioEventPath(config.AkEvent);
		int id = CallbackEnableId;
		AActor val = null;
		PlotPlayEventResult = AudioSystem.Instance.PostEvent(eventName, val, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)8,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0090: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e7: Invalid comparison between Unknown and I4
				//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
				if (id != CallbackEnableId)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("id", id);
					buffer[1] = ("eventName", eventName);
					buffer[2] = ("type", callbackType);
					instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotViewHud] 废弃的音频回调", (ReadOnlySpan<(string, object)>)buffer);
				}
				else if ((int)callbackType == 0)
				{
					IsAudioEnd = true;
					PlotPlayEventResult = 0;
					ResetAudioRemainingTime();
					CallbackEnableId++;
					if (hasSubtitle)
					{
						PlotAudioEndCallback?.Invoke(0f);
					}
				}
				else if ((int)callbackType == 3)
				{
					float duration = ((UAkDurationCallbackInfo)callbackInfo).Duration;
					SetAudioRemainingTime(duration);
					RemoveWaitAudioLoadTimer();
					if (!IsPause & hasSubtitle)
					{
						HandlePlotLogic();
					}
				}
			}
		});
		if (hasSubtitle)
		{
			WaitAudioLoadTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)17, "加载通用语气音频超时，直接显示剧情文本", default(ReadOnlySpan<(string, object)>));
				ClearCurPlayAudio();
				PlayDelayTime = null;
				IsAudioEnd = true;
				PlotAudioEndCallback?.Invoke(0f);
				HandlePlotLogic();
			}), (float)MAX_LOAD_AUDIO_TIME, (Stat)null, (string)null, true, 1f);
		}
	}

	public void ClearCurPlayAudio(Nullable args = null)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		RemoveWaitAudioLoadTimer();
		if (PlotPlayEventResult == 0)
		{
			ResetAudioRemainingTime();
			return;
		}
		CallbackEnableId++;
		AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)0, (Nullable)(args ?? new ExecuteActionArgs((int?)100, (Nullable)null, (AActor)null)));
		PlotPlayEventResult = 0;
		ResetAudioRemainingTime();
	}

	private void RemoveWaitAudioLoadTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(WaitAudioLoadTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(WaitAudioLoadTimer);
		}
		WaitAudioLoadTimer = null;
	}

	private void SetAudioRemainingTime(float duration)
	{
		AudioDuration = duration;
		AudioEndTime = TimeUtil.Instance.GetServerTimeStamp() + (double)duration;
	}

	private void ResetAudioRemainingTime()
	{
		AudioDuration = 0f;
		AudioEndTime = 0.0;
	}

	private float GetCurrentAudioRemainingTime()
	{
		if (IsAudioEnd || PlotPlayEventResult == 0 || AudioDuration <= 0f)
		{
			return 0f;
		}
		int? sourcePlayPosition = AudioSystem.Instance.GetSourcePlayPosition(PlotPlayEventResult, false);
		if (sourcePlayPosition.HasValue)
		{
			return Math.Max(0f, AudioDuration - (float)sourcePlayPosition.Value);
		}
		return Math.Max(0f, (float)(AudioEndTime - TimeUtil.Instance.GetServerTimeStamp()));
	}

	private float GetAutoSelectExtraWaitTime()
	{
		if (Parent is PlotView && PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC && CurrentContent.PlayVoice == true)
		{
			return LEVEL_C_PLOT_VIEW_AUTO_SELECT_EXTRA_WAIT_TIME;
		}
		return 0f;
	}

	public void PlaySubtitle(ITalkItem? inPlotSubtitleInfo)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		if (inPlotSubtitleInfo == null)
		{
			return;
		}
		CurrentContent = inPlotSubtitleInfo;
		HandleAkEvent(isStart: true);
		if ((int)CurrentContent.Type.GetValueOrDefault() == 1 || (int)CurrentContent.Type.GetValueOrDefault() == 3)
		{
			ClearCurPlayAudio();
			PlayTone(hasSubtitle: false);
			return;
		}
		ICaptionParam captionParams = CurrentContent.CaptionParams;
		if (CurrentContent.WhoId.HasValue)
		{
			Talker = ConfigSpeakerById.GetConfig(CurrentContent.WhoId.Value, true);
		}
		if (captionParams != null && !captionParams.StartTime.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("textId", (inPlotSubtitleInfo != null) ? inPlotSubtitleInfo.TidTalk : null);
			buffer[1] = ("id", (inPlotSubtitleInfo != null) ? new int?(inPlotSubtitleInfo.Id) : ((int?)null));
			buffer[2] = ("param", (inPlotSubtitleInfo != null) ? inPlotSubtitleInfo.CaptionParams : null);
			instance.Info((ELogModule)115, (ELogAuthor)27, "配置了字幕参数的无法播放语音", (ReadOnlySpan<(string, object)>)buffer);
			IsAudioEnd = true;
			PlotAudioEndCallback?.Invoke(0f);
			if (CurrentContent == inPlotSubtitleInfo)
			{
				HandlePlotLogic(captionParams.TotalTime, captionParams.IntervalTime);
			}
		}
		else if (!PlayTalkAudio() && !PlayTone())
		{
			IsAudioEnd = true;
			PlotAudioEndCallback?.Invoke(0f);
			if (CurrentContent == inPlotSubtitleInfo)
			{
				HandlePlotLogic();
			}
		}
	}

	public void PauseSubtitle()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentContent == null)
		{
			return;
		}
		IsPause = true;
		if (WaitAudioLoadTimer != null)
		{
			WaitAudioLoadTimer.Pause();
			return;
		}
		if (PlotPlayEventResult != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)1, (Nullable)new ExecuteActionArgs((int?)BREAK_TIME, (Nullable)null, (AActor)null));
		}
		TimerHandle? scrollStartTimer = ScrollStartTimer;
		if (scrollStartTimer != null)
		{
			scrollStartTimer.Remove();
		}
		ScrollStartTimer = null;
		RemoveTextAnimTimer();
		if (SubtitleAnimationTimer != null)
		{
			AnimOffset = SubtitleAnimDataComp.GetSelectorOffset();
			SubtitleAnimation.Stop();
			SubtitleAnimationTimer.Pause();
		}
	}

	public void ResumeSubtitle(ITalkItem config)
	{
		IsPause = false;
		PlaySubtitle(config);
	}

	private void HandlePlotLogic(float? captionTotalTime = null, float? captionIntervalTime = null)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		HandlePlotTitle();
		HandlePlotContent();
		HandlePlotContentAnim(captionTotalTime, captionIntervalTime);
		ScrollStartTimer = TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			ScrollStartTimer = TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float num) =>
			{
				HandlePlotContentScroll();
			}), (Stat)null, (string)null);
		}), (Stat)null, (string)null);
	}

	private void HandlePlotTitle()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		PlotItem.SetUIActive(true);
		if (PlotModel.Instance.PlotConfig.SubtitleLevel == EPlotLevel.LevelC && PlotModel.Instance.IsUseNewLevelBStyle())
		{
			((UUIItem)NpcName).SetUIActive(false);
			((UUIItem)NpcTitle).SetUIActive(false);
			LineItem.SetUIActive(false);
			return;
		}
		if (CurrentContent.Type.HasValue && CurrentContent.Type != (Nullable)0)
		{
			LineItem.SetUIActive(false);
			((UUIItem)NpcName).SetUIActive(false);
			((UUIItem)NpcTitle).SetUIActive(false);
			return;
		}
		ITalkItem? currentContent = CurrentContent;
		ITalkItemDialog val = (ITalkItemDialog)(object)((currentContent is ITalkItemDialog) ? currentContent : null);
		if (val != null && val.Style != null && (int)val.Style.Type == 0)
		{
			LineItem.SetUIActive(false);
			((UUIItem)NpcName).SetUIActive(false);
			((UUIItem)NpcTitle).SetUIActive(false);
			return;
		}
		LineItem.SetUIActive(true);
		PublicUtil instance = PublicUtil.Instance;
		Speaker value = Talker.Value;
		string configTextByTable = instance.GetConfigTextByTable(ETableText.SpeakerName, value.Id);
		if (!StringUtils.IsEmpty(configTextByTable))
		{
			((UUIItem)NpcName).SetUIActive(true);
			NpcName.SetText(configTextByTable, true);
		}
		else
		{
			((UUIItem)NpcName).SetUIActive(false);
		}
		PublicUtil instance2 = PublicUtil.Instance;
		value = Talker.Value;
		string configTextByTable2 = instance2.GetConfigTextByTable(ETableText.SpeakerTitle, value.Id);
		if (!StringUtils.IsEmpty(configTextByTable2))
		{
			((UUIItem)NpcTitle).SetUIActive(true);
			NpcTitle.SetText(configTextByTable2, true);
		}
		else
		{
			((UUIItem)NpcTitle).SetUIActive(false);
		}
	}

	private void HandlePlotContent()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((int)CurrentContent.Type.GetValueOrDefault() == 5)
		{
			((UUIItem)PlotContent).SetUIActive(false);
			return;
		}
		((UUIItem)PlotContent).SetUIActive(true);
		string text = PublicUtil.Instance.GetFlowConfigLocalText(CurrentContent.TidTalk);
		if (StringUtils.IsEmpty(text))
		{
			FlowController.Instance.LogError("字幕为空", ("id", (object)CurrentContent.TidTalk));
			text = CurrentContent.TidTalk;
		}
		bool needClear = PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelD;
		text = PlotModel.Instance.PlotTextReplacer.Replace(text, needClear);
		PlotContent.SetGameRichText(true);
		PlotContent.SetText(text, true);
		PlotContentUpdateCallback?.Invoke(text);
	}

	private void HandlePlotContentScroll()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		ScrollStartTimer = null;
		RemoveTextAnimTimer();
		if (TextScrollView == null)
		{
			return;
		}
		float y = PlotContent.GetTextRenderSize().Y;
		UUIItem val = ((ULGUIBehaviour)TextScrollView).RootUIComp.Get();
		float num = ((val != null) ? val.GetHeight() : TextScrollViewPrefabHeight);
		UUIItem? optionAdjustItem = OptionAdjustItem;
		if (optionAdjustItem != null)
		{
			optionAdjustItem.SetHeight(num + (float)OPTIONHEIGHT_OFFSET);
		}
		if (!(y <= num))
		{
			float textAnimSpeed = GetTextAnimSpeed();
			int num2 = ConfigCommonParamById.GetIntConfig("PlotAutoScrollDelayCharNum") ?? DEFAULT_AUTO_SCROLL_DELAY_CHAR_NUM;
			int displayCharLength = PlotContent.GetDisplayCharLength();
			if (displayCharLength <= num2)
			{
				num2 = PlotContent.GetRenderLineCharNum(0);
			}
			num2 = Math.Min(num2, Math.Max(displayCharLength - 1, 1));
			float num3 = (float)num2 / textAnimSpeed * 1000f;
			int num4 = Math.Max(displayCharLength - num2, 1);
			ScrollTotalTime = (float)num4 / textAnimSpeed * 1000f;
			DelayTextScrollAnimTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				StartAutoScrollAnim();
			}), num3, (Stat)null, (string)null, true, 1f);
		}
	}

	private float GetTextAnimSpeed()
	{
		if (IsInteraction)
		{
			return PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedInteraction;
		}
		if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC)
		{
			return PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedLevelC;
		}
		return PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedLevelD;
	}

	private void StartAutoScrollAnim()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		CurrentAnimTime = 0f;
		int intervalTime = 100;
		TextScrollAnimTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			float num = CurrentAnimTime / ScrollTotalTime;
			UUIScrollViewComponent? textScrollView = TextScrollView;
			if (textScrollView != null)
			{
				textScrollView.SetScrollProgress(num);
			}
			if (num >= 1f && TimerSystem.GameplayTimeInstance.Has(TextScrollAnimTimer))
			{
				TimerSystem.GameplayTimeInstance.Remove(TextScrollAnimTimer);
			}
			CurrentAnimTime += (float)intervalTime;
		}), (float)intervalTime, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTextAnimTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TextScrollAnimTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(TextScrollAnimTimer);
		}
		if (TimerSystem.GameplayTimeInstance.Has(DelayTextScrollAnimTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayTextScrollAnimTimer);
		}
		TextScrollAnimTimer = null;
		DelayTextScrollAnimTimer = null;
	}

	private void HandlePlotContentAnim(float? captionTotalTime = null, float? captionIntervalTime = null)
	{
		if (SubtitleAnimation == null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)19, "找不到字幕动画组件", default(ReadOnlySpan<(string, object)>));
			HandleSubtitleAnimFinished();
			return;
		}
		if (SubtitleAnimationTimer != null)
		{
			SubtitleAnimationTimer.Resume();
			ULGUIPlayTween playTween = SubtitleAnimation.GetPlayTween();
			((ULGUIPlayTween_Float)((playTween is ULGUIPlayTween_Float) ? playTween : null)).from = AnimOffset;
			ULGUIPlayTween playTween2 = SubtitleAnimation.GetPlayTween();
			playTween2.duration *= AnimOffset;
			SubtitleAnimation.Play();
			return;
		}
		if (IsSubmit)
		{
			SubtitleAnimDataComp.SetSelectorOffset(0f);
			return;
		}
		int displayCharLength = PlotContent.GetDisplayCharLength();
		SubtitleAnimation.Stop();
		float num = 1f;
		if (captionTotalTime.HasValue)
		{
			num = captionTotalTime.Value;
		}
		else if (IsInteraction)
		{
			num = (float)displayCharLength / PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedInteraction;
		}
		else
		{
			num = ((PlotModel.Instance.PlotConfig.PlotLevel != EPlotLevel.LevelC) ? ((float)displayCharLength / PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedLevelD) : ((float)displayCharLength / PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedLevelC));
		}
		SubtitleAnimDataComp.SetSelectorOffset(1f);
		SubtitleAnimation.GetPlayTween().duration = num;
		SubtitleAnimation.Play();
		IsTextAnimPlaying = true;
		num *= 1000f;
		if (captionIntervalTime.HasValue)
		{
			PlayDelayTime = captionIntervalTime.Value * 1000f;
		}
		else
		{
			PlayDelayTime = 0f;
		}
		WaitSubtitleAnimationFinish(num);
	}

	private void WaitSubtitleAnimationFinish(float duration)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		RemoveSubtitleAnimationTimer();
		float num = Math.Max(duration, 20f);
		SubtitleAnimationTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			HandleSubtitleAnimFinished();
		}), num, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveSubtitleAnimationTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(SubtitleAnimationTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(SubtitleAnimationTimer);
		}
		SubtitleAnimationTimer = null;
	}

	private void HandleSubtitleAnimFinished()
	{
		ULGUIPlayTweenComponent? subtitleAnimation = SubtitleAnimation;
		ULGUIPlayTween obj = ((subtitleAnimation != null) ? subtitleAnimation.GetPlayTween() : null);
		ULGUIPlayTween_Float val = (ULGUIPlayTween_Float)(object)((obj is ULGUIPlayTween_Float) ? obj : null);
		if (val != null)
		{
			val.from = 1f;
		}
		RemoveSubtitleAnimationTimer();
		IsTextAnimPlaying = false;
		IsSubmit = true;
		PlotContentAnimFinishCallback?.Invoke();
	}

	public void SetPlotContentAnimFinishCallback(Action callback)
	{
		PlotContentAnimFinishCallback = callback;
	}

	public void SetPlotContentUpdateCallback(Action<string> callback)
	{
		PlotContentUpdateCallback = callback;
	}

	public void SetPlotAudioEndCallback(Action<float> callback)
	{
		PlotAudioEndCallback = callback;
	}

	public void ForceSkipPlotContentAnim()
	{
		SubtitleAnimation.Stop();
		SubtitleAnimDataComp.SetSelectorOffset(0f);
		RemoveTextAnimTimer();
		UUIScrollViewComponent? textScrollView = TextScrollView;
		if (textScrollView != null)
		{
			textScrollView.SetScrollProgress(1f);
		}
		HandleSubtitleAnimFinished();
	}

	public float GetPlotContentAnimDuration()
	{
		return SubtitleAnimation.GetPlayTween().duration;
	}

	public void HandlePortraitVisible(UUIItem rootItem, SetHeadIconVisible? headIconInfo, Action? callback, bool useMecha = false)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (headIconInfo == null || callback == null)
		{
			return;
		}
		if (headIconInfo.Visible && !PlotModel.Instance.IsShowingHeadIcon)
		{
			PlotModel.Instance.IsShowingHeadIcon = true;
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(OpenPortraitItemAsync(rootItem, headIconInfo.HeadStyleConfig, useMecha), callback));
		}
		else if (headIconInfo.Visible && PlotModel.Instance.IsShowingHeadIcon)
		{
			PlotPortraitItemBase? portraitItem = PortraitItem;
			if (portraitItem != null)
			{
				UniTaskExtensions.Forget(portraitItem.CloseAsync());
			}
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(OpenPortraitItemAsync(rootItem, headIconInfo.HeadStyleConfig, useMecha), callback));
		}
		else if (!headIconInfo.Visible && PlotModel.Instance.IsShowingHeadIcon)
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(DestroyPortraitItem(), callback));
		}
		else
		{
			callback();
		}
	}

	[AsyncStateMachine(typeof(_003COpenPortraitItemAsync_003Ed__123))]
	private UniTask OpenPortraitItemAsync(UUIItem rootItem, IHeadStyle headStyle, bool useMecha)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COpenPortraitItemAsync_003Ed__123 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rootItem = rootItem;
		obj.headStyle = headStyle;
		obj.useMecha = useMecha;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenPortraitItemAsync_003Ed__123>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRebuildPortraitItemAsync_003Ed__124))]
	public UniTask RebuildPortraitItemAsync(UUIItem rootItem, IHeadStyle headStyle, bool useMecha, Func<bool> shouldRebuild)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuildPortraitItemAsync_003Ed__124 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rootItem = rootItem;
		obj.headStyle = headStyle;
		obj.useMecha = useMecha;
		obj.shouldRebuild = shouldRebuild;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuildPortraitItemAsync_003Ed__124>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDestroyPortraitItem_003Ed__125))]
	public UniTask DestroyPortraitItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyPortraitItem_003Ed__125 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyPortraitItem_003Ed__125>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetPortraitItemActive(bool active)
	{
		PortraitItem?.SetUiActive(active);
	}

	public bool MoveMechaPortraitToPlotHud(UUIItem plotRoot)
	{
		if (PortraitItem is PlotMechaPortraitItem plotMechaPortraitItem)
		{
			return plotMechaPortraitItem.MoveBackToPlotHud(plotRoot);
		}
		return false;
	}

	public void OnTick(float delta)
	{
		AutoSelectOptionComponent.OnTick(delta, MuteTimeLimitedOption);
	}
}

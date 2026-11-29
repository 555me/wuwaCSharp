using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillItem : BattleChildView
{
	private enum EBattleSkillItem
	{
		CoolDownItem,
		CoolDownBarSprite,
		CoolDownText,
		SkillSprite,
		SkillTexture,
		SkillButton,
		CdCompletedNiagara,
		DynamicEffectNiagara,
		ExtraContainer,
		ExploreSkillEquip,
		ClickEffectNiagara,
		SkillNameText,
		LinkExplosionNiagara,
		SkillSpriteBg,
		CombinePressTipSprite,
		KeyItem
	}

	private enum EUltraComponentVisibleReason
	{
		Attribute,
		Link
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleSkillItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleSkillItem battleSkillItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				if (!Info.Instance.IsInTouch())
				{
					battleSkillItem.CombinePressTipSprite = battleSkillItem.GetSprite(14);
					UUIItem item = battleSkillItem.GetItem(15);
					battleSkillItem.KeyItem = new InputMultiKeyItem();
					battleSkillItem.ParentItem = battleSkillItem.RootItem.GetParentAsUIItem();
					UniTask val2 = battleSkillItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__94>(ref val, ref this);
						return;
					}
					goto IL_00bb;
				}
				goto end_IL_000e;
				IL_00bb:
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

	private const int SKILL_COOLDOWN_INTERVAL = 100;

	private const double SKILL_COOLDOWN_LOOP_INTERVAL = 0.1;

	private const int EQUIP_EFFECT_TIME = 500;

	[StaticVariableRuleIgnore]
	private static Dictionary<CSharpScript.Game.Input.EInputAction, int> LinkHighLightTypeMap = new Dictionary<CSharpScript.Game.Input.EInputAction, int>
	{
		{
			CSharpScript.Game.Input.EInputAction.大招,
			1
		},
		{
			CSharpScript.Game.Input.EInputAction.技能1,
			2
		},
		{
			CSharpScript.Game.Input.EInputAction.攻击,
			3
		},
		{
			CSharpScript.Game.Input.EInputAction.幻象2,
			4
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly EBattleSkillItem[] DISAPPEAR_HIDE_ITEMS = new EBattleSkillItem[2]
	{
		EBattleSkillItem.SkillSprite,
		EBattleSkillItem.SkillSpriteBg
	};

	[StaticVariableRuleIgnore]
	private static readonly Stat PlaySkillCdStat = Stat.Create("[SkillButton]PlaySkillCd", "", "");

	private UUIItem? ParentItem;

	protected UUIDraggableComponent? DraggableComponent;

	protected ISkillButtonData? SkillButtonData;

	private UUIButtonComponent? SkillButton;

	private TimerHandle? ChangeCoolDownRefreshTimerId;

	private UUIItem? CoolDownUiItem;

	protected UUIText? CoolDownUiText;

	private UUISprite? CoolDownBarUiSprite;

	private double CurrentCoolDownTime;

	private double TotalCoolDownTime;

	private double CoolDownStartTime;

	protected Action? OnCoolDownFinishedCallback;

	private bool HasEruptedMaxEffect;

	protected TimerHandle? LongPressTimerId;

	protected bool IsLongPress;

	private bool IsAddedEvents;

	private string CdCompletedEffectPath = string.Empty;

	private BattleSkillItemDynamicEffect? DynamicEffect;

	private string? SkillIconPath;

	private int InputIndex;

	private TimerHandle? HideCdTimerId;

	private TimerHandle? EquipEffectTimerId;

	protected InputMultiKeyItem? KeyItem;

	protected int SetTextureHandleId;

	private int? LoadCdCompletedNiagaraHandleId = 0;

	protected string? KeyActionName;

	protected Nullable KeyOperationType;

	protected BattleUiNiagaraItem? ClickEffect;

	private const float INPUT_FEEDBACK_MIN_DURATION_MS = 80f;

	private bool IsInputFeedbackOnly;

	private readonly Dictionary<UUIItem, bool> InputFeedbackRaycastStates = new Dictionary<UUIItem, bool>();

	private bool IsInputFeedbackPressed;

	private string? InputFeedbackActionName;

	private double InputFeedbackPressTime;

	private TimerHandle? InputFeedbackReleaseTimer;

	protected UUISprite? CombinePressTipSprite;

	protected CSharpScript.Game.Input.EInputAction PressActionType = CSharpScript.Game.Input.EInputAction.None;

	private int LinkStatus;

	private bool HasBattleLinkEvent;

	private bool IsPlayingLinkEffect;

	private UUITexture? SkillTexture;

	private UUISprite? SkillSprite;

	private UUITextureTransitionComponent? SkillTextureTransitionComp;

	private UUISpriteTransition? SkillSpriteTransitionComp;

	private UTexture? DefaultSkillTextureData;

	private ULGUISpriteData_BaseObject? DefaultSkillSpriteData;

	private bool IsDefaultSkillTexture;

	private bool IsDefaultSkillSprite;

	private bool IsLoadingSkillIcon;

	protected bool HideCdText;

	protected int CdFixedPoint = 1;

	protected bool IsHideNumComp;

	private float TargetAlpha = 1f;

	private float BaseAlpha = 1f;

	protected UUIText? SkillNameText;

	protected int UltraComponentVisibleState;

	private int LayoutIndex;

	private Action? OnVisibleChangedCallback;

	private bool EnableSlideControl;

	private bool IsDisappearAnimFinished;

	protected BattleSkillUltraItem? UltraComponent;

	protected BattleSkillNumItem? NumComponent;

	protected BattleSkillDotIndicatorItem? DotIndicatorComponent;

	protected SkillItemDisappear? ButtonDisappearComponent;

	protected BattleSkillSwitchComponent? SwitchComponent;

	private BattleSkillVehicleIntegrationCircleItem? VehicleIntegrationCircleComponent;

	protected BattleSkillLongPressItem? LongPressComponent;

	protected BattleSkillConfigLongPressItem? ConfigLongPressComponent;

	protected BattleSkillExtraEffectItem? ExtraEffectComponent;

	protected ULGUIPlayTweenComponent? AlphaTweenComp;

	protected BattleSkillUltraItem GetUltraComponent
	{
		get
		{
			if (UltraComponent == null)
			{
				UUIItem item = GetItem(8);
				UltraComponent = new BattleSkillUltraItem(item);
			}
			return UltraComponent;
		}
	}

	protected BattleSkillNumItem? GetNumComponent
	{
		get
		{
			if (IsHideNumComp)
			{
				return null;
			}
			if (NumComponent == null)
			{
				UUIItem item = GetItem(8);
				NumComponent = new BattleSkillNumItem(item);
			}
			return NumComponent;
		}
	}

	protected BattleSkillDotIndicatorItem? GetDotIndicatorComponent
	{
		get
		{
			ISkillButtonData? skillButtonData = SkillButtonData;
			if (skillButtonData == null || !skillButtonData.IsEnableDotIndicator)
			{
				return null;
			}
			if (DotIndicatorComponent == null)
			{
				UUIItem item = GetItem(8);
				DotIndicatorComponent = new BattleSkillDotIndicatorItem(item);
			}
			return DotIndicatorComponent;
		}
	}

	protected BattleSkillSwitchComponent GetSwitchComponent
	{
		get
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			if (SwitchComponent == null)
			{
				UUIItem item = GetItem(8);
				SwitchComponent = new BattleSkillSwitchComponent();
				UniTaskExtensions.Forget(SwitchComponent.CreateByResourceIdAsync("UiItem_BattleSkillSwitchItem", item));
			}
			return SwitchComponent;
		}
	}

	protected BattleSkillLongPressItem GetLongPressComponent
	{
		get
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			if (LongPressComponent == null)
			{
				UUIItem item = GetItem(8);
				LongPressComponent = new BattleSkillLongPressItem();
				UniTaskExtensions.Forget(LongPressComponent.CreateByResourceIdAsync("UiItem_BattleSkillLongPressItem", item));
			}
			return LongPressComponent;
		}
	}

	protected BattleSkillConfigLongPressItem GetConfigLongPressComponent
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			if (ConfigLongPressComponent == null)
			{
				UUIItem item = GetItem(8);
				ConfigLongPressComponent = new BattleSkillConfigLongPressItem();
				ConfigLongPressComponent.SetInputFeedbackOnly(IsInputFeedbackOnly);
				UniTaskExtensions.Forget(ConfigLongPressComponent.CreateByResourceIdAsync("UiItem_BattleSkillLongPressItem", item));
			}
			return ConfigLongPressComponent;
		}
	}

	protected bool IsHiddenByButtonDisappear => IsDisappearAnimFinished;

	protected SkillItemDisappear? GetButtonDisappearComponent
	{
		get
		{
			if (ButtonDisappearComponent != null)
			{
				return ButtonDisappearComponent;
			}
			SkillButtonData obj = SkillButtonData as SkillButtonData;
			if (obj == null || !obj.IsButtonDisappear)
			{
				return null;
			}
			UUIItem item = GetItem(8);
			string iconPath = (SkillButtonData as SkillButtonData)?.ButtonDisappearIconPath;
			ButtonDisappearComponent = new SkillItemDisappear(item, iconPath);
			ButtonDisappearComponent.SetOnDisappearFinishedCallback(OnButtonDisappearAnimFinished);
			ButtonDisappearComponent.SetOnDisappearStartCallback(OnButtonDisappearAnimStart);
			return ButtonDisappearComponent;
		}
	}

	protected UUIItem? GetExtraContainer()
	{
		return GetItem(8);
	}

	protected virtual UUIButtonComponent? GetPointEventButton()
	{
		return SkillButton;
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUINiagara));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUINiagara));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((14, typeof(UUISprite)));
			ComponentRegisterInfos.Add((15, typeof(UUIItem)));
		}
	}

	public override void Initialize(object? param = null)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		base.Initialize(param);
		if (param is int inputIndex)
		{
			InputIndex = inputIndex;
		}
		SkillButton = GetButton(5);
		CoolDownUiItem = GetItem(0);
		CoolDownUiText = GetText(2);
		CoolDownBarUiSprite = GetSprite(1);
		SkillTexture = GetTexture(4);
		SkillSprite = GetSprite(3);
		UActorComponent componentByClass = ((UActorComponent)SkillTexture).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextureTransitionComponent.StaticClass()));
		SkillTextureTransitionComp = (UUITextureTransitionComponent?)(object)((componentByClass is UUITextureTransitionComponent) ? componentByClass : null);
		UActorComponent componentByClass2 = ((UActorComponent)SkillSprite).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteTransition.StaticClass()));
		SkillSpriteTransitionComp = (UUISpriteTransition?)(object)((componentByClass2 is UUISpriteTransition) ? componentByClass2 : null);
		DefaultSkillTextureData = ((UUITextureBase)SkillTexture).GetTexture();
		DefaultSkillSpriteData = ((UUISpriteBase)SkillSprite).GetSprite();
		IsDefaultSkillTexture = true;
		IsDefaultSkillSprite = true;
		SkillNameText = GetText(11);
		ClickEffect = new BattleUiNiagaraItem(GetUiNiagara(10));
		DynamicEffect = new BattleSkillItemDynamicEffect(GetUiNiagara(7));
		GetUiNiagara(6).SetNiagaraUIActive(false, false);
		GetUiNiagara(7).SetNiagaraUIActive(false, true);
		AddEvents();
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__94))]
	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void Refresh(ISkillButtonData? skillButtonData)
	{
		if (SkillButtonData != skillButtonData)
		{
			ResetInputFeedback();
			TryReleaseButton();
			ClickEffect?.Stop();
			ExtraEffectComponent?.Stop();
			BattleUiModel.Instance.SlideControlData.OnRelease(RootItem);
			ResetButtonDisappearStateForReuse();
		}
		if (skillButtonData != null)
		{
			SkillButtonData = skillButtonData;
			InitVehicleHandle();
			RefreshVisible();
			RefreshSkillIcon();
			RefreshSkillName();
			RefreshCdCompletedEffect();
			RefreshDynamicEffect();
			RefreshKey();
			RefreshTimeDilation();
			RefreshSkillCoolDown();
			RefreshLimitCount(refreshVisible: true);
			RefreshDotIndicator();
			RefreshConfigLongPress();
			RefreshAttribute(bBurstMaxEffect: false);
			if (RefreshSwitchComponentVisible())
			{
				RefreshEquipExplore();
			}
			RefreshSkillButtonLongPress();
			RefreshSlideControl();
			if (HasBattleLinkEvent)
			{
				RefreshLinkStatus(LinkStatus);
			}
		}
	}

	public virtual void Deactivate()
	{
		ResetInputFeedback();
		TryReleaseButton();
		ResetSkillCoolDown();
		RemoveLongPressTimer();
		RemoveEquipEffectTimer();
		BattleUiModel.Instance.SlideControlData.OnRelease(RootItem);
		ResetButtonDisappearStateForReuse();
		SkillButtonData = null;
		SetTextureHandleId = 0;
		OnCoolDownFinishedCallback = null;
		KeyItem?.SetActive(visibility: false);
		KeyItem?.ResetLongPress();
		KeyActionName = null;
		KeyOperationType = null;
		PressActionType = CSharpScript.Game.Input.EInputAction.None;
		ClickEffect?.Stop();
		LinkStatus = 0;
		DynamicEffect?.Reset();
		CancelLoadCdCompletedNiagara();
		HideAndClearSkillSprite("休眠技能按钮");
		HideAndClearSkillTexture();
		SkillIconPath = null;
		if (UltraComponent != null)
		{
			UltraComponent.Destroy();
			UltraComponent = null;
		}
		if (NumComponent != null)
		{
			NumComponent.Destroy();
			NumComponent = null;
		}
		if (DotIndicatorComponent != null)
		{
			DotIndicatorComponent.Destroy();
			DotIndicatorComponent = null;
		}
		if (SwitchComponent != null)
		{
			SwitchComponent.Destroy();
			SwitchComponent = null;
		}
		if (VehicleIntegrationCircleComponent != null)
		{
			VehicleIntegrationCircleComponent.SetComponentActive(visibility: false);
			VehicleIntegrationCircleComponent.Destroy();
			VehicleIntegrationCircleComponent = null;
		}
		if (LongPressComponent != null)
		{
			LongPressComponent.Destroy();
			LongPressComponent = null;
		}
		if (ExtraEffectComponent != null)
		{
			ExtraEffectComponent.Stop();
			ExtraEffectComponent.Destroy();
			ExtraEffectComponent = null;
		}
		OnRefreshVisible(bIsVisible: false);
		OnDeactivate();
	}

	protected override void OnShowBattleChildView()
	{
		UUIItem? parentItem = ParentItem;
		if (parentItem != null)
		{
			parentItem.SetUIActive(true);
		}
	}

	protected override void OnHideBattleChildView()
	{
		ResetInputFeedback();
		UUIItem? parentItem = ParentItem;
		if (parentItem != null)
		{
			parentItem.SetUIActive(false);
		}
	}

	public void UpdateAlpha()
	{
		BaseAlpha = RootItem.GetAlpha();
		if (BaseAlpha > TargetAlpha)
		{
			RootItem.SetAlpha(TargetAlpha);
		}
		else
		{
			TargetAlpha = BaseAlpha;
		}
	}

	public override void Reset()
	{
		SetInputFeedbackOnly(enabled: false);
		RemoveEvents();
		Deactivate();
		SkillButton = null;
		KeyItem = null;
		ClickEffect = null;
		SkillIconPath = null;
		AlphaTweenComp = null;
		SkillTexture = null;
		SkillSprite = null;
		SkillTextureTransitionComp = null;
		SkillSpriteTransitionComp = null;
		DefaultSkillTextureData = null;
		DefaultSkillSpriteData = null;
		OnVisibleChangedCallback = null;
		base.Reset();
	}

	public virtual void Tick(float delta)
	{
		TickSkillCoolDown(delta);
		ConfigLongPressComponent?.Tick(delta);
	}

	protected void AddEvents()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsAddedEvents)
		{
			GetPointEventButton().OnPointDownCallBack.Bind((Action)OnPlayerButtonPressed);
			GetPointEventButton().OnPointUpCallBack.Bind((Action)OnSkillButtonPointUp);
			GetPointEventButton().OnPointCancelCallBack.Bind((Action)OnSkillButtonCancel);
			UActorComponent componentByClass = ((UActorComponent)GetPointEventButton()).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
			DraggableComponent = (UUIDraggableComponent?)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
			int[] touchIdList = new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
			InputDistributeController.Instance.BindTouches(touchIdList, OnPlayerTouch);
			if (BattleLinkModel.Instance.CheckInBattleLink())
			{
				HasBattleLinkEvent = true;
				EventSystem.Instance.Add<ELinkStatus>(EEventName.OnBattleLinkStatusChanged, OnBattleLinkStatusChanged);
			}
			EventSystem.Instance.Add(EEventName.OnSwitchSelfCenteredMode, (Delegate)new Action<ESelfCenteredMode, float>(OnSelfCenteredMode));
			EventSystem.Instance.Add(EEventName.OnChangeSelectedExploreId, (Action)RefreshVehicleIntegrationCircleIcon);
			IsAddedEvents = true;
		}
	}

	protected void RemoveEvents()
	{
		if (IsAddedEvents)
		{
			if (GetPointEventButton() != null)
			{
				((FScriptDelegate)GetPointEventButton().OnPointDownCallBack).Unbind();
				((FScriptDelegate)GetPointEventButton().OnPointUpCallBack).Unbind();
				((FScriptDelegate)GetPointEventButton().OnPointCancelCallBack).Unbind();
			}
			int[] touchIdList = new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
			InputDistributeController.Instance.UnBindTouches(touchIdList, OnPlayerTouch);
			if (HasBattleLinkEvent)
			{
				HasBattleLinkEvent = false;
				EventSystem.Instance.Remove(EEventName.OnBattleLinkStatusChanged, (Delegate)new Action<ELinkStatus>(OnBattleLinkStatusChanged));
			}
			EventSystem.Instance.Remove(EEventName.OnSwitchSelfCenteredMode, (Delegate)new Action<ESelfCenteredMode, float>(OnSelfCenteredMode));
			EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, (Action)RefreshVehicleIntegrationCircleIcon);
			IsAddedEvents = false;
		}
	}

	protected void OnSelfCenteredMode(ESelfCenteredMode selfCenteredMode, float dilation)
	{
		if (TimerSystem.Instance.Has(ChangeCoolDownRefreshTimerId))
		{
			TimerSystem.Instance.ChangeDilation(ChangeCoolDownRefreshTimerId, 1f / dilation, (string)null);
		}
	}

	protected void OnBattleLinkStatusChanged(ELinkStatus status)
	{
		RefreshLinkStatus((int)status);
	}

	protected bool AllowShowLinkEffect()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (SkillButtonData == null)
		{
			return false;
		}
		CSharpScript.Game.Input.EInputAction actionType = SkillButtonData.GetActionType();
		int valueOrDefault = LinkHighLightTypeMap.GetValueOrDefault(actionType, -1);
		if (valueOrDefault == -1)
		{
			return false;
		}
		Nullable linkConfig = BattleLinkModel.Instance.GetLinkConfig();
		object obj;
		if (!linkConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			LinkData valueOrDefault2 = linkConfig.GetValueOrDefault();
			obj = valueOrDefault2.GetHighLightButtonsArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		int[] array = (int[])obj;
		foreach (int num in array)
		{
			if (valueOrDefault == num || num == 0)
			{
				return true;
			}
		}
		return false;
	}

	protected void RefreshLinkStatus(int? status = null)
	{
		int num = (LinkStatus = status ?? LinkStatus);
		if (SkillButtonData == null)
		{
			return;
		}
		CSharpScript.Game.Input.EInputAction actionType = SkillButtonData.GetActionType();
		if (!AllowShowLinkEffect())
		{
			if (IsPlayingLinkEffect)
			{
				GetUiNiagara(12).SetNiagaraUIActive(false, true);
				IsPlayingLinkEffect = false;
			}
			return;
		}
		if (actionType == CSharpScript.Game.Input.EInputAction.大招)
		{
			SetUltraComponentVisible(num != 4, EUltraComponentVisibleReason.Link);
		}
		if (num == 4)
		{
			GetUiNiagara(12).SetNiagaraUIActive(true, true);
			IsPlayingLinkEffect = true;
		}
		else
		{
			GetUiNiagara(12).SetNiagaraUIActive(false, true);
			IsPlayingLinkEffect = false;
		}
	}

	private void OnPlayerButtonPressed()
	{
		if (!IsInputFeedbackOnly)
		{
			OnSkillButtonPressed();
		}
	}

	private void OnPlayerTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification inputIdentification)
	{
		if (!IsInputFeedbackOnly)
		{
			OnTouch(touchIdName, touchData, inputIdentification);
		}
	}

	protected virtual void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification inputIdentification)
	{
		if (!IsLongPress && !EnableSlideControl)
		{
			return;
		}
		InputDistributeDefine.ETouchType touchType = touchData.TouchType;
		int fingerIndex = int.Parse(touchIdName);
		TouchFingerData? touchFingerData = TouchFingerManager.Instance.GetTouchFingerData((EFingerIndex)fingerIndex);
		object obj;
		if (touchFingerData == null)
		{
			obj = null;
		}
		else
		{
			ULGUIPointerEventData? pointerEventData = touchFingerData.GetPointerEventData();
			obj = ((pointerEventData != null) ? pointerEventData.pressComponent : null);
		}
		USceneComponent val = (USceneComponent)obj;
		if (val != null && ((UActorComponent)val).GetOwner() == ((UActorComponent)SkillButton).GetOwner())
		{
			if (EnableSlideControl)
			{
				BattleUiModel.Instance.SlideControlData.OnTouch(touchData);
			}
			else if (touchType == InputDistributeDefine.ETouchType.TouchMove)
			{
				ControlScreenController.Instance.ExecuteCameraRotation((EFingerIndex)fingerIndex);
			}
		}
	}

	protected virtual void OnSkillButtonPressed()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Invalid comparison between Unknown and I4
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		if (SkillButtonData == null)
		{
			return;
		}
		if (SkillButtonData.IsEnableSlideControl)
		{
			FVector relativeLocation = ((USceneComponent)RootItem).RelativeLocation;
			FVector relativeScale3D = ((USceneComponent)RootItem).RelativeScale3D;
			BattleUiModel.Instance.SlideControlData.OnPress(RootItem, relativeLocation.X - 120f * relativeScale3D.X, relativeLocation.Y + 120f * relativeScale3D.Y);
			EnableSlideControl = true;
			return;
		}
		EnableSlideControl = false;
		if (SkillButtonData.IsEnableInput() && TargetAlpha != 0f)
		{
			CSharpScript.Game.Input.EInputAction actionType = SkillButtonData.GetActionType();
			OnInputAction();
			PressActionType = actionType;
			if ((int)Info.Instance.OperationType == 1)
			{
				string text = SkillButtonData.GetInputAction();
				if (text == "走跑切换")
				{
					text = "下降";
				}
				InputDistributeController.Instance.InputAction(text, bPress: true);
			}
			else
			{
				InputController.Instance.InputAction(actionType, EInputState.Press);
			}
		}
		if (IsNeedLongPress())
		{
			double longPressTime = SkillButtonData.GetLongPressTime();
			if (longPressTime <= 0.0)
			{
				SkillButtonData.RefreshLongPressTime();
				longPressTime = SkillButtonData.GetLongPressTime();
			}
			if (!(longPressTime <= 0.0))
			{
				LongPressTimerId = TimerSystem.Instance.Delay((TTimerAction)OnLongPress, (float)longPressTime * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
			}
		}
	}

	protected virtual bool IsNeedLongPress()
	{
		return SkillButtonData.GetIsLongPressControlCamera().Value;
	}

	protected void OnSkillButtonPointUp()
	{
		if (!IsInputFeedbackOnly)
		{
			OnSkillButtonReleased();
		}
	}

	protected virtual void OnSkillButtonReleased()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		if (SkillButtonData == null)
		{
			return;
		}
		if (EnableSlideControl)
		{
			BattleUiModel.Instance.SlideControlData.OnRelease(RootItem);
			EnableSlideControl = false;
		}
		if (PressActionType != CSharpScript.Game.Input.EInputAction.None)
		{
			CSharpScript.Game.Input.EInputAction actionType = SkillButtonData.GetActionType();
			if (PressActionType == actionType)
			{
				if ((int)Info.Instance.OperationType == 1)
				{
					string text = SkillButtonData.GetInputAction();
					if (text == "走跑切换")
					{
						text = "下降";
					}
					InputDistributeController.Instance.InputAction(text, bPress: false);
				}
				else
				{
					InputController.Instance.InputAction(actionType, EInputState.Release);
				}
			}
			else if ((int)Info.Instance.OperationType == 1)
			{
				InputDistributeController.Instance.InputAction(PressActionType.Name, bPress: false);
			}
			else
			{
				InputController.Instance.InputAction(PressActionType, EInputState.Release);
			}
		}
		PressActionType = CSharpScript.Game.Input.EInputAction.None;
		RemoveLongPressTimer();
		IsLongPress = false;
	}

	protected virtual void OnSkillButtonCancel()
	{
		if (!IsInputFeedbackOnly)
		{
			OnSkillButtonReleased();
		}
	}

	public void TryReleaseButton()
	{
		if (PressActionType != CSharpScript.Game.Input.EInputAction.None)
		{
			OnSkillButtonReleased();
		}
	}

	protected virtual void OnLongPress(float _)
	{
		IsLongPress = true;
		OnLongPressButton();
	}

	protected virtual void OnLongPressButton()
	{
	}

	public void SetSkillIcon(string? skillIconPath)
	{
		RefreshVehicleIntegrationCircleIcon();
		if (string.IsNullOrEmpty(skillIconPath) || SkillIconPath == skillIconPath)
		{
			return;
		}
		if (SetTextureHandleId != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SetTextureHandleId);
		}
		IsLoadingSkillIcon = true;
		UUITexture skillTexture = SkillTexture;
		UUISprite skillSprite = SkillSprite;
		SkillIconPath = skillIconPath;
		if (CheckSkillIconIsTexture(skillIconPath))
		{
			if (skillSprite != null)
			{
				HideAndClearSkillSprite("资源类型是Texture");
			}
			SetTextureHandleId = ResourceSystem.Instance.LoadAsync<UTexture>(skillIconPath, (Action<UTexture, string>)((UTexture? skillIconTexture, string _) =>
			{
				IsLoadingSkillIcon = false;
				if (skillTexture != null && !(SkillIconPath != skillIconPath))
				{
					if (skillIconTexture == null)
					{
						HideAndClearSkillTexture();
					}
					else
					{
						ShowAndSetSkillTexture(skillIconTexture);
					}
				}
			}), 103, "js_undefined");
			SkillIconPath = skillIconPath;
			if (IsLoadingSkillIcon)
			{
				((UUIItem)skillTexture).SetUIActive(false);
			}
			return;
		}
		HideAndClearSkillTexture();
		SetTextureHandleId = ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(skillIconPath, (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? skillIconSprite, string _) =>
		{
			IsLoadingSkillIcon = false;
			if (skillSprite != null && !(SkillIconPath != skillIconPath))
			{
				if (skillIconSprite == null)
				{
					HideAndClearSkillSprite("技能图标加载资源失败");
				}
				else
				{
					ShowAndSetSkillSprite(skillIconSprite);
				}
			}
		}), 103, "js_undefined");
		if (IsLoadingSkillIcon)
		{
			((UUIItem)skillSprite).SetUIActive(false);
		}
	}

	protected virtual bool CheckSkillIconIsTexture(string skillIconPath)
	{
		return skillIconPath.Contains("Image/");
	}

	protected void HideAndClearSkillTexture()
	{
		if (SkillTexture == null)
		{
			return;
		}
		if (!IsDefaultSkillTexture)
		{
			((UUITextureBase)SkillTexture).SetTexture(DefaultSkillTextureData);
			UUITextureTransitionComponent? skillTextureTransitionComp = SkillTextureTransitionComp;
			if (skillTextureTransitionComp != null)
			{
				skillTextureTransitionComp.SetAllStateTexture(DefaultSkillTextureData);
			}
			IsDefaultSkillTexture = true;
		}
		((UUIItem)SkillTexture).SetUIActive(false);
	}

	protected void ShowAndSetSkillTexture(UTexture textureData)
	{
		((UUITextureBase)SkillTexture).SetTexture(textureData);
		UUITextureTransitionComponent? skillTextureTransitionComp = SkillTextureTransitionComp;
		if (skillTextureTransitionComp != null)
		{
			skillTextureTransitionComp.SetAllStateTexture(textureData);
		}
		IsDefaultSkillTexture = false;
		((UUIItem)SkillTexture).SetUIActive(true);
	}

	protected void HideAndClearSkillSprite(string reason)
	{
		if (SkillSprite == null)
		{
			return;
		}
		if (!IsDefaultSkillSprite)
		{
			((UUISpriteBase)SkillSprite).SetSprite(DefaultSkillSpriteData, true);
			UUISpriteTransition? skillSpriteTransitionComp = SkillSpriteTransitionComp;
			if (skillSpriteTransitionComp != null)
			{
				skillSpriteTransitionComp.SetAllTransitionSprite(DefaultSkillSpriteData);
			}
			IsDefaultSkillSprite = true;
		}
		((UUIItem)SkillSprite).SetUIActive(false);
	}

	protected void ShowAndSetSkillSprite(ULGUISpriteData_BaseObject spriteData)
	{
		((UUISpriteBase)SkillSprite).SetSprite(spriteData, true);
		UUISpriteTransition? skillSpriteTransitionComp = SkillSpriteTransitionComp;
		if (skillSpriteTransitionComp != null)
		{
			skillSpriteTransitionComp.SetAllTransitionSprite(spriteData);
		}
		IsDefaultSkillSprite = false;
		((UUIItem)SkillSprite).SetUIActive(true);
	}

	private void RefreshVehicleIntegrationCircleIcon()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		ISkillButtonData skillButtonData = SkillButtonData;
		bool flag = skillButtonData != null && skillButtonData.GetButtonType() == ESkillButtonType.幻象1 && skillButtonData.GetActionType() == CSharpScript.Game.Input.EInputAction.幻象1 && RouletteModel.Instance.CurrentExploreSkillId == 7013;
		if (flag && VehicleIntegrationCircleComponent == null)
		{
			UUIItem extraContainer = GetExtraContainer();
			if (extraContainer == null)
			{
				return;
			}
			VehicleIntegrationCircleComponent = new BattleSkillVehicleIntegrationCircleItem();
			UniTaskExtensions.Forget(VehicleIntegrationCircleComponent.CreateByResourceIdAsync("UiItem_SkillChange", extraContainer));
		}
		VehicleIntegrationCircleComponent?.SetComponentActive(flag);
	}

	public virtual void RefreshSkillIcon()
	{
		if (SkillButtonData != null)
		{
			if (SkillButtonData.IsMultiStageSkill() == true)
			{
				string multiSkillTexturePath = SkillButtonData.GetMultiSkillTexturePath();
				SetSkillIcon(multiSkillTexturePath);
			}
			else
			{
				string skillTexturePath = SkillButtonData.GetSkillTexturePath();
				SetSkillIcon(skillTexturePath);
			}
		}
	}

	public virtual void RefreshSkillName()
	{
		int? num = SkillButtonData?.GetSkillId();
		if (!num.HasValue)
		{
			((UUIItem)SkillNameText).SetUIActive(false);
			return;
		}
		string skillIconName = SkillButtonData.GetSkillIconName();
		if (!string.IsNullOrEmpty(skillIconName))
		{
			LguiUtil.Instance.SetLocalTextNew(SkillNameText, skillIconName);
			((UUIItem)SkillNameText).SetUIActive(true);
			return;
		}
		string skillNameBySkillId = SkillButtonUiModel.Instance.GetSkillNameBySkillId(num.Value);
		if (!string.IsNullOrEmpty(skillNameBySkillId))
		{
			LguiUtil.Instance.SetLocalTextNew(SkillNameText, skillNameBySkillId);
			((UUIItem)SkillNameText).SetUIActive(true);
		}
		else
		{
			((UUIItem)SkillNameText).SetUIActive(false);
		}
	}

	protected void SetSkillItemEnable(bool bVisible, bool bForce = false)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (SkillButton != null && (bForce || ((UUISelectableComponent)SkillButton).GetSelfInteractive() != bVisible))
		{
			((UUISelectableComponent)SkillButton).SetSelfInteractive(bVisible);
			if (IsInputFeedbackOnly)
			{
				UUIItem val = ((ULGUIBehaviour)SkillButton).RootUIComp.Get();
				SetInputRaycastTarget(val, val.IsRaycastTarget());
			}
		}
	}

	public virtual void RefreshKey()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		EOperationType operationType = Info.Instance.OperationType;
		if ((int)operationType != 2)
		{
			return;
		}
		string actionName = SkillButtonData.GetActionName();
		if (!(KeyActionName == actionName) || KeyOperationType != (Nullable)operationType)
		{
			if (KeyItem != null)
			{
				InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
				{
					ActionOrAxisName = actionName
				};
				KeyItem.RefreshByActionOrAxis(actionOrAxisKeyItem);
				KeyItem.SetActive(visibility: true);
			}
			KeyOperationType = operationType;
			KeyActionName = actionName;
		}
	}

	public void PauseGame(int flag)
	{
		switch (flag)
		{
		case 1:
			if (TimerSystem.Instance.Has(ChangeCoolDownRefreshTimerId) && !TimerSystem.Instance.IsPause(ChangeCoolDownRefreshTimerId))
			{
				TimerSystem.Instance.Pause(ChangeCoolDownRefreshTimerId, (string)null);
			}
			if (TimerSystem.Instance.Has(HideCdTimerId) && !TimerSystem.Instance.IsPause(HideCdTimerId))
			{
				TimerSystem.Instance.Pause(HideCdTimerId, (string)null);
			}
			break;
		case 0:
			if (TimerSystem.Instance.Has(ChangeCoolDownRefreshTimerId) && TimerSystem.Instance.IsPause(ChangeCoolDownRefreshTimerId))
			{
				TimerSystem.Instance.Resume(ChangeCoolDownRefreshTimerId);
			}
			if (TimerSystem.Instance.Has(HideCdTimerId) && TimerSystem.Instance.IsPause(HideCdTimerId))
			{
				TimerSystem.Instance.Resume(HideCdTimerId);
			}
			break;
		}
	}

	public void RefreshSkillCoolDownOnShow()
	{
		if (!(CurrentCoolDownTime <= 0.0) && !(TotalCoolDownTime <= 0.0) && CoolDownBarUiSprite != null)
		{
			RefreshSkillCoolDown();
		}
	}

	public virtual void RefreshSkillCoolDown()
	{
		if (SkillButtonData != null)
		{
			if (SkillButtonData.TotalCoolDownCustom > 0)
			{
				RefreshLimitCount(refreshVisible: true);
				PlaySkillCd(SkillButtonData.GetRemainingCoolDownCustom(), SkillButtonData.TotalCoolDownCustom, SkillButtonData.HideCoolDownTextCustom);
				RefreshEnable();
			}
			else if (IsSkillInItemUseBuffCd() && TryRefreshItemUseBuffCd())
			{
				RefreshEnable();
			}
			else if (IsSkillInItemUseSkillCd() && TryRefreshItemUseSkillCd())
			{
				RefreshEnable();
			}
			else if (SkillButtonData.IsMultiStageSkill() == true && TryRefreshMultiSkillCoolDown())
			{
				RefreshEnable();
			}
			else if (IsVehicleSkillInCd() && TryRefreshVehicleSkillCd())
			{
				RefreshLimitCount();
				RefreshEnable();
			}
			else
			{
				RefreshLimitCount();
				TryRefreshCommonSkillCoolDown();
				RefreshEnable();
			}
		}
	}

	public bool TryRefreshMultiSkillCoolDown()
	{
		MultiSkillInfo multiSkillInfo = SkillButtonData.GetMultiSkillInfo();
		if (multiSkillInfo == null || multiSkillInfo.NextSkillId == 0)
		{
			return false;
		}
		double remainingStartTime = multiSkillInfo.RemainingStartTime;
		float startTime = multiSkillInfo.StartTime;
		if (remainingStartTime > 0.0)
		{
			PlaySkillCd((float)remainingStartTime, startTime);
		}
		else
		{
			PlaySkillCd((float)multiSkillInfo.RemainingStopTime, multiSkillInfo.StopTime - startTime, hideCdText: true);
		}
		return true;
	}

	private void TryRefreshCommonSkillCoolDown()
	{
		if (SkillButtonData.GetSkillId() == -1)
		{
			PlaySkillCd(0f, 0f);
			return;
		}
		GroupSkillCdInfo groupSkillCdInfo = SkillButtonData.GetGroupSkillCdInfo();
		if (groupSkillCdInfo == null)
		{
			if (!SkillButtonData.HasCdComponent())
			{
				PlaySkillCd(0f, 0f);
			}
		}
		else if (IsHideNumComp && groupSkillCdInfo.RemainingCount > 0)
		{
			PlaySkillCd(0f, 0f);
		}
		else
		{
			float curRemainingCd = groupSkillCdInfo.CurRemainingCd;
			float curMaxCd = groupSkillCdInfo.CurMaxCd;
			PlaySkillCd(curRemainingCd, curMaxCd);
		}
	}

	protected void PlaySkillCd(float remainingCoolDown, float totalCoolDown, bool hideCdText = false)
	{
		HideCdText = hideCdText;
		if (remainingCoolDown > 0f && totalCoolDown > 0f)
		{
			if (SkillButtonData.IsCdVisible())
			{
				PlayCommonCd(remainingCoolDown, totalCoolDown);
			}
			else
			{
				PlayHideCd(remainingCoolDown);
			}
		}
		else
		{
			FinishSkillCoolDown();
		}
	}

	private void PlayCommonCd(double remainingCoolDown, double totalCoolDown, Action? additionalCdFinishedCb = null)
	{
		int? skillId = SkillButtonData?.GetSkillId();
		if (ShouldListenUltraAttribute())
		{
			RefreshMaxEnergyEffect(refreshMaxEffectTip: true, null, true);
		}
		PlaySkillTimeDown(remainingCoolDown, totalCoolDown, OnSkillCoolDownFinished);
		void OnSkillCoolDownFinished()
		{
			if (SkillButtonData.IsMultiStageSkill() == true)
			{
				TryRefreshMultiSkillCoolDown();
			}
			bool flag = skillId == SkillButtonData?.GetSkillId();
			SkillButtonData.RefreshIsEnable();
			if (ShouldListenUltraAttribute())
			{
				RefreshAttributePercent(bBurstMaxEffect: false);
				RefreshMaxEnergyEffect(flag, null, false);
			}
			else if (flag)
			{
				ActivateCdCompletedNiagara();
			}
			if (SkillButtonData.IsVehicleSkillInCd())
			{
				TryRefreshVehicleSkillCd();
			}
			additionalCdFinishedCb?.Invoke();
		}
	}

	private void PlayHideCd(float remainingCoolDown)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		ResetSkillCoolDown();
		HideCdTimerId = TimerSystem.Instance.Delay((TTimerAction)OnHideCdFinish, remainingCoolDown * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		RefreshTimeDilationAtTimerCreate(HideCdTimerId);
		void OnHideCdFinish(float _)
		{
			SkillButtonData.RefreshIsEnable();
			FinishSkillCoolDown();
		}
	}

	private void ActivateCdCompletedNiagara()
	{
		if (SkillButtonData != null && SkillButtonData.GetCdCompletedEffectId() >= 0 && TargetAlpha != 0f)
		{
			UUINiagara uiNiagara = GetUiNiagara(6);
			if (!((UUIItem)uiNiagara).bIsUIActive)
			{
				((UUIItem)uiNiagara).SetUIActive(true);
			}
			uiNiagara.ActivateSystem(true);
		}
	}

	protected void PlaySkillTimeDown(double coolDownTime, double totalCoolDown, Action? onCoolDownFinished = null)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		ResetCoolDownTimer();
		CurrentCoolDownTime = 0.0;
		if (coolDownTime <= 0.0)
		{
			CoolDownUiItem.SetUIActive(false);
			return;
		}
		CurrentCoolDownTime = coolDownTime;
		TotalCoolDownTime = totalCoolDown;
		CoolDownStartTime = Time.Instance.FlowTime * TimeUtil.Instance.Millisecond - (totalCoolDown - coolDownTime);
		OnCoolDownFinishedCallback = onCoolDownFinished;
		CoolDownUiText.SetText(HideCdText ? string.Empty : CurrentCoolDownTime.ToString($"F{CdFixedPoint}"), true);
		ChangeCoolDownRefreshTimerId = TimerSystem.Instance.Forever((TTimerAction)OnSkillCoolDownRefresh, 100f, 1f, (Stat)null, (string)null, true);
		RefreshTimeDilationAtTimerCreate(ChangeCoolDownRefreshTimerId);
		CoolDownUiItem.SetUIActive(true);
		if (SkillCdController.Instance.IsPause())
		{
			UUISprite? coolDownBarUiSprite = CoolDownBarUiSprite;
			if (coolDownBarUiSprite != null)
			{
				coolDownBarUiSprite.SetFillAmount((float)((totalCoolDown - coolDownTime) / totalCoolDown));
			}
		}
	}

	private void OnSkillCoolDownRefresh(float delta)
	{
		CurrentCoolDownTime -= 0.1;
		CurrentCoolDownTime = (float)Math.Round(CurrentCoolDownTime * 10.0) / 10f;
		if (CurrentCoolDownTime > 0.0)
		{
			if (!HideCdText)
			{
				CoolDownUiText.SetText(CurrentCoolDownTime.ToString($"F{CdFixedPoint}"), true);
			}
		}
		else
		{
			FinishSkillCoolDown();
		}
	}

	protected void FinishSkillCoolDown()
	{
		ResetSkillCoolDown();
		if (OnCoolDownFinishedCallback != null)
		{
			Action? onCoolDownFinishedCallback = OnCoolDownFinishedCallback;
			OnCoolDownFinishedCallback = null;
			onCoolDownFinishedCallback();
		}
	}

	private void TickSkillCoolDown(float _)
	{
		if (!(CurrentCoolDownTime <= 0.0) && !(TotalCoolDownTime <= 0.0) && CoolDownBarUiSprite != null)
		{
			double num = (Time.Instance.FlowTime * TimeUtil.Instance.Millisecond - CoolDownStartTime) / TotalCoolDownTime;
			CoolDownBarUiSprite.SetFillAmount((float)num);
		}
	}

	public void ResetSkillCoolDown()
	{
		CoolDownUiItem.SetUIActive(false);
		ResetCoolDownTimer();
		CurrentCoolDownTime = 0.0;
	}

	private void ResetCoolDownTimer()
	{
		if (TimerSystem.Instance.Has(ChangeCoolDownRefreshTimerId))
		{
			TimerSystem.Instance.Remove(ChangeCoolDownRefreshTimerId);
		}
		if (TimerSystem.Instance.Has(HideCdTimerId))
		{
			TimerSystem.Instance.Remove(HideCdTimerId);
		}
	}

	public virtual void RefreshEnable(bool bForce = false)
	{
		if (SkillButtonData == null)
		{
			return;
		}
		bool flag = IsInputEnable();
		SetSkillItemEnable(flag, bForce);
		if (IsInputFeedbackPressed & flag)
		{
			UUIButtonComponent? skillButton = SkillButton;
			if (skillButton != null)
			{
				((UUISelectableComponent)skillButton).SetSelectionState((EUISelectableSelectionState)2);
			}
		}
	}

	public void DisableButton()
	{
		SetSkillItemEnable(bVisible: false, bForce: true);
	}

	public virtual void RefreshVisible()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null && ((UnrealObject)rootItem).IsValid())
		{
			bool flag = IsVisible();
			if (flag != RootItem.bIsUIActive || (ParentItem != null && flag != ParentItem.bIsUIActive))
			{
				OnRefreshVisible(flag);
			}
		}
	}

	protected void OnRefreshVisible(bool bIsVisible)
	{
		if (bIsVisible)
		{
			if (!IsShowOrShowing)
			{
				Show();
				RefreshEnable(bForce: true);
				OnVisibleChangedCallback?.Invoke();
			}
		}
		else if (!IsHideOrHiding)
		{
			TryReleaseButton();
			Hide();
			OnVisibleChangedCallback?.Invoke();
		}
	}

	public UUIItem[]? GetGuideItem()
	{
		if (!IsCreateOrCreating)
		{
			UUIItem val = (UUIItem)(object)GetTexture(4);
			if (val == null)
			{
				return null;
			}
			if (!ObjectUtils.IsValid((UObject)(object)val) || !val.IsUIActiveInHierarchy())
			{
				val = (UUIItem)(object)GetSprite(3);
				if (val == null)
				{
					return null;
				}
			}
			return new UUIItem[2] { RootItem, val };
		}
		return null;
	}

	public UUIItem[]? GetSpriteGuideItem()
	{
		if (!IsCreateOrCreating)
		{
			UUISprite sprite = GetSprite(3);
			if (sprite == null)
			{
				return null;
			}
			if (!ObjectUtils.IsValid((UObject)(object)sprite))
			{
				return null;
			}
			return new UUIItem[2]
			{
				RootItem,
				(UUIItem)sprite
			};
		}
		return null;
	}

	public UUIItem[]? GetTextureGuideItem()
	{
		if (!IsCreateOrCreating)
		{
			UUITexture texture = GetTexture(4);
			if (texture == null)
			{
				return null;
			}
			if (!ObjectUtils.IsValid((UObject)(object)texture))
			{
				return null;
			}
			return new UUIItem[2]
			{
				RootItem,
				(UUIItem)texture
			};
		}
		return null;
	}

	protected void RefreshCdCompletedEffect()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (SkillButtonData == null || SkillButtonData.GetCdCompletedEffectId() <= 0 || (int)SkillButtonData.AttributeId > 0)
		{
			return;
		}
		Nullable cdCompletedEffectConfig = SkillButtonData.GetCdCompletedEffectConfig();
		if (!cdCompletedEffectConfig.HasValue)
		{
			return;
		}
		SkillButtonEffect value = cdCompletedEffectConfig.Value;
		string niagaraPath = value.NiagaraPath;
		if (string.IsNullOrEmpty(niagaraPath) || (!string.IsNullOrEmpty(CdCompletedEffectPath) && CdCompletedEffectPath == niagaraPath))
		{
			return;
		}
		CancelLoadCdCompletedNiagara();
		LoadCdCompletedNiagaraHandleId = ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(niagaraPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? effectObject, string _) =>
		{
			if (effectObject != null && ((UnrealObject)effectObject).IsValid())
			{
				UUINiagara? uiNiagara = GetUiNiagara(6);
				if (uiNiagara != null)
				{
					uiNiagara.SetNiagaraSystem(effectObject);
				}
			}
		}), 100, "js_undefined");
		CdCompletedEffectPath = niagaraPath;
	}

	protected void CancelLoadCdCompletedNiagara()
	{
		if (LoadCdCompletedNiagaraHandleId.HasValue)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadCdCompletedNiagaraHandleId.Value);
			LoadCdCompletedNiagaraHandleId = null;
		}
	}

	protected virtual Nullable GetDynamicEffectConfig()
	{
		return SkillButtonData?.GetDynamicEffectConfig();
	}

	protected void CancelLoadDynamicEffectNiagara()
	{
		DynamicEffect.CancelLoadDynamicEffectNiagara();
	}

	public virtual void RefreshDynamicEffect()
	{
		Nullable dynamicEffectConfig = GetDynamicEffectConfig();
		DynamicEffect.RefreshDynamicEffect(dynamicEffectConfig);
	}

	protected void SetDynamicEffectVisible(bool visible)
	{
		DynamicEffect.SetDynamicEffectVisible(visible);
	}

	public void RefreshTimeDilation()
	{
		SetTimeDilation(GetTimeDilation());
	}

	private float GetTimeDilation()
	{
		if (SkillCdController.Instance.IsPause())
		{
			return 0f;
		}
		return Time.Instance.TimeDilation;
	}

	private void RefreshTimeDilationAtTimerCreate(TimerHandle timerId)
	{
		float num = GetTimeDilation() * CharacterModel.Instance.InverseSelfCenteredTimeDilation;
		if (num != 1f)
		{
			if (num > 0f)
			{
				TimerSystem.Instance.ChangeDilation(timerId, num, (string)null);
			}
			else
			{
				TimerSystem.Instance.Pause(timerId, (string)null);
			}
		}
	}

	private void SetTimeDilation(float timeDilation)
	{
		if (TimerSystem.Instance.Has(ChangeCoolDownRefreshTimerId))
		{
			if (timeDilation > 0f)
			{
				if (TimerSystem.Instance.IsPause(ChangeCoolDownRefreshTimerId))
				{
					TimerSystem.Instance.Resume(ChangeCoolDownRefreshTimerId);
				}
				TimerSystem.Instance.ChangeDilation(ChangeCoolDownRefreshTimerId, timeDilation * CharacterModel.Instance.InverseSelfCenteredTimeDilation, (string)null);
			}
			else if (!TimerSystem.Instance.IsPause(ChangeCoolDownRefreshTimerId))
			{
				TimerSystem.Instance.Pause(ChangeCoolDownRefreshTimerId, (string)null);
			}
		}
		if (!TimerSystem.Instance.Has(HideCdTimerId))
		{
			return;
		}
		if (timeDilation > 0f)
		{
			if (TimerSystem.Instance.IsPause(HideCdTimerId))
			{
				TimerSystem.Instance.Resume(HideCdTimerId);
			}
			TimerSystem.Instance.ChangeDilation(HideCdTimerId, timeDilation, (string)null);
		}
		else if (!TimerSystem.Instance.IsPause(HideCdTimerId))
		{
			TimerSystem.Instance.Pause(HideCdTimerId, (string)null);
		}
	}

	private void RemoveLongPressTimer()
	{
		if (LongPressTimerId != null && TimerSystem.Instance.Has(LongPressTimerId))
		{
			TimerSystem.Instance.Remove(LongPressTimerId);
			LongPressTimerId = null;
		}
	}

	private bool RefreshSwitchComponentVisible()
	{
		ISkillButtonData? skillButtonData = SkillButtonData;
		bool flag = skillButtonData != null && skillButtonData.GetButtonType() == ESkillButtonType.幻象1 && !SkillButtonData.HasConfigFollower();
		if (SwitchComponent != null)
		{
			GetSwitchComponent.SetComponentActive(flag);
		}
		else if (flag)
		{
			GetSwitchComponent.SetComponentActive(flag);
		}
		return flag;
	}

	public void RefreshAttribute(bool bBurstMaxEffect = true)
	{
		ISkillButtonData? skillButtonData = SkillButtonData;
		if (skillButtonData != null && skillButtonData.AttributeUsageMode == ESkillButtonAttributeUsageMode.RecoverWithStack)
		{
			ConfigLongPressComponent?.RefreshAttributeValue(SkillButtonData.GetAttribute());
			return;
		}
		bool flag = HasListenAttribute();
		bool? flag2 = UltraComponent?.Visible;
		if (flag2 != flag)
		{
			SetUltraComponentVisible(flag, EUltraComponentVisibleReason.Attribute);
			if (flag2 == true)
			{
				DeactivateMaxEnergyEffect();
			}
		}
		if (flag)
		{
			RefreshFrameSprite();
			LoadMaxAttributeEffect();
			LoadMaxAttributeBurstEffect();
			RefreshAttributePercent(bBurstMaxEffect);
		}
		RefreshEnable();
	}

	private void SetUltraComponentVisible(bool visible, EUltraComponentVisibleReason reason)
	{
		UltraComponentVisibleState = VisibleStateUtil.SetVisible(UltraComponentVisibleState, visible, (int)reason);
		bool visible2 = VisibleStateUtil.GetVisible(UltraComponentVisibleState);
		if (UltraComponent != null)
		{
			GetUltraComponent.SetComponentActive(visible2);
		}
		else if (visible2)
		{
			GetUltraComponent.SetComponentActive(visible2);
		}
	}

	protected void RefreshFrameSprite()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (ShouldListenUltraAttribute())
		{
			Nullable frameSpriteColor = SkillButtonData.GetFrameSpriteColor();
			GetUltraComponent.SetFrameSprite(frameSpriteColor.Value);
		}
	}

	private void RefreshAttributePercent(bool bBurstMaxEffect = true)
	{
		float attribute = SkillButtonData.GetAttribute();
		float maxAttribute = SkillButtonData.GetMaxAttribute();
		if (maxAttribute == 0f)
		{
			SetEnergyPercent(1f, bBurstMaxEffect);
			RefreshMaxEnergyEffect(bBurstMaxEffect, false, null);
		}
		else
		{
			SetEnergyPercent(attribute / maxAttribute, bBurstMaxEffect);
			RefreshMaxEnergyEffect(bBurstMaxEffect, attribute < maxAttribute, null);
		}
	}

	private void RefreshMaxEnergyEffect(bool refreshMaxEffectTip, bool? energyNoEnough, bool? inCoolDown)
	{
		bool? flag = energyNoEnough;
		bool? flag2 = inCoolDown;
		if (flag != true || flag2 == true)
		{
			if (!energyNoEnough.HasValue)
			{
				float attribute = SkillButtonData.GetAttribute();
				float maxAttribute = SkillButtonData.GetMaxAttribute();
				flag = attribute < maxAttribute;
			}
			bool valueOrDefault = flag2 == true;
			if (!flag2.HasValue)
			{
				valueOrDefault = SkillButtonData.GetSkillRemainingCoolDown() > 0f;
				flag2 = valueOrDefault;
			}
		}
		bool flag3 = flag != true && flag2 != true;
		SetMaxEnergyEffectEnable(flag3);
		if (refreshMaxEffectTip)
		{
			SetMaxEnergyEffectBurst(flag3);
		}
	}

	private bool IsSkillInItemUseBuffCd()
	{
		ISkillButtonData? skillButtonData = SkillButtonData;
		if (skillButtonData == null || skillButtonData.GetButtonType() != ESkillButtonType.幻象1)
		{
			return false;
		}
		return SkillButtonData.IsSkillInItemUseBuffCd();
	}

	private bool TryRefreshItemUseBuffCd()
	{
		var (num, totalCoolDown) = SkillButtonData.GetEquippedItemUsingBuffCd();
		if (num > 0.0)
		{
			PlayCommonCd(num, totalCoolDown, () =>
			{
				EventSystem.Instance.Emit(EEventName.OnChangeSelectedExploreId);
				RefreshEnable();
			});
			return true;
		}
		return false;
	}

	private bool IsSkillInItemUseSkillCd()
	{
		ISkillButtonData? skillButtonData = SkillButtonData;
		if (skillButtonData == null || skillButtonData.GetButtonType() != ESkillButtonType.幻象1)
		{
			return false;
		}
		return SkillButtonData.IsSkillInItemUseSkillCd();
	}

	private bool TryRefreshItemUseSkillCd()
	{
		var (num, totalCoolDown) = SkillButtonData.GetEquippedItemUsingSkillCd();
		if (num > 0.0)
		{
			PlayCommonCd(num, totalCoolDown, () =>
			{
				EventSystem.Instance.Emit(EEventName.OnChangeSelectedExploreId);
				RefreshEnable();
			});
			return true;
		}
		return false;
	}

	private bool IsVehicleSkillInCd()
	{
		ISkillButtonData? skillButtonData = SkillButtonData;
		if (skillButtonData == null || skillButtonData.GetButtonType() != ESkillButtonType.闪避)
		{
			return false;
		}
		return SkillButtonData.IsVehicleSkillInCd();
	}

	private bool TryRefreshVehicleSkillCd()
	{
		var (num, totalCoolDown) = SkillButtonData.GetVehicleSkillCd();
		if (num > 0.0)
		{
			PlayCommonCd(num, totalCoolDown, () =>
			{
				RefreshEnable();
			});
			return true;
		}
		return false;
	}

	public void RefreshEquipExplore()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		UUIItem item = GetItem(9);
		if (item.IsUIActiveSelf())
		{
			item.SetUIActive(false);
		}
		if (SkillButtonData.GetExploreSkillChange())
		{
			item.SetUIActive(true);
			SkillButtonData.SetExploreSkillChange(isExploreSkillChange: false);
			RemoveEquipEffectTimer();
			EquipEffectTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				EquipEffectTimerId = null;
				item.SetUIActive(false);
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
		GetSwitchComponent.RefreshSwitch();
		ISkillButtonData? skillButtonData = SkillButtonData;
		if (skillButtonData == null || !skillButtonData.IsExploreAsFight)
		{
			ISkillButtonData? skillButtonData2 = SkillButtonData;
			if (skillButtonData2 == null || !skillButtonData2.IsSkillIdChangeByTag())
			{
				bool flag = RouletteModel.Instance.IsExploreSkillHasNum();
				if (!flag)
				{
					GetSwitchComponent.UpdateNumPanel(flag);
				}
				else
				{
					int exploreSkillShowNum = RouletteModel.Instance.GetExploreSkillShowNum();
					GetSwitchComponent.UpdateNumPanel(flag, exploreSkillShowNum);
				}
				int currentExploreSkillId = RouletteModel.Instance.CurrentExploreSkillId;
				bool flag2 = RouletteModel.Instance.IsExploreSkillHasSetNum(currentExploreSkillId);
				if (!flag2)
				{
					GetSwitchComponent.UpdatePointPanel(flag2);
					return;
				}
				var (value, value2) = RouletteModel.Instance.GetExploreSkillShowSetNumById((ERouletteExploreId)currentExploreSkillId);
				GetSwitchComponent.UpdatePointPanel(flag2, value2, value);
				return;
			}
		}
		GetSwitchComponent.UpdateNumPanel(bVisible: false);
		GetSwitchComponent.UpdatePointPanel(bVisible: false);
	}

	private void RemoveEquipEffectTimer()
	{
		if (EquipEffectTimerId != null)
		{
			TimerSystem.Instance.Remove(EquipEffectTimerId);
			EquipEffectTimerId = null;
		}
	}

	public void SetMaxEnergyEffectEnable(bool bEnable)
	{
		GetUltraComponent.SetUltraEffectEnable(bEnable);
	}

	private void SetMaxEnergyTipEffectEnable(bool bEnable)
	{
	}

	private void SetEnergyUpEffectEnable(bool bEnable)
	{
		GetUltraComponent.SetUltraUpEffectEnable(bEnable);
	}

	public void SetEnergyPercent(float energyPercent, bool bPlayUpEffect)
	{
		GetUltraComponent.SetBarPercent(energyPercent, bPlayUpEffect);
	}

	private void SetMaxEnergyEffectBurst(bool bBurst)
	{
		if (HasEruptedMaxEffect != bBurst)
		{
			HasEruptedMaxEffect = bBurst;
			if (bBurst)
			{
				ActivateBurstMaxEnergyEffect();
			}
			else
			{
				DeactivateMaxEnergyEffect();
			}
		}
	}

	private void ActivateBurstMaxEnergyEffect()
	{
		SetMaxEnergyTipEffectEnable(bEnable: true);
	}

	private void DeactivateMaxEnergyEffect()
	{
		if (UltraComponent != null)
		{
			SetMaxEnergyTipEffectEnable(bEnable: false);
			SetMaxEnergyEffectEnable(bEnable: false);
			SetEnergyUpEffectEnable(bEnable: false);
		}
	}

	private void LoadMaxAttributeEffect()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (ShouldListenUltraAttribute())
		{
			string maxAttributeEffectPath = SkillButtonData.GetMaxAttributeEffectPath();
			if (!string.IsNullOrEmpty(maxAttributeEffectPath))
			{
				GetUltraComponent.RefreshUltraEffect(maxAttributeEffectPath, SkillButtonData.GetMaxAttributeColor().Value);
			}
			if (BattleLinkModel.Instance.CheckInDreamLink())
			{
				GetUltraComponent.RefreshUltraDynamicEffect("/Game/Aki/Effect/UI/Niagaras/Common/NS_Fx_LGUI_Fight_Link.NS_Fx_LGUI_Fight_Link");
			}
			else
			{
				GetUltraComponent.StopUltraDynamicEffect();
			}
		}
	}

	private void LoadMaxAttributeBurstEffect()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (SkillButtonData == null || SkillButtonData.GetMaxAttributeBurstEffectId() <= 0)
		{
			return;
		}
		Nullable maxAttributeBurstEffectConfig = SkillButtonData.GetMaxAttributeBurstEffectConfig();
		if (maxAttributeBurstEffectConfig.HasValue)
		{
			SkillButtonEffect value = maxAttributeBurstEffectConfig.Value;
			string niagaraPath = value.NiagaraPath;
			if (!string.IsNullOrEmpty(niagaraPath))
			{
				GetUltraComponent.RefreshUltraTipsEffect(niagaraPath);
			}
		}
	}

	public void SetLimitUseSkillCount(int remainingUseCount)
	{
		GetNumComponent?.SetRemainingCount(remainingUseCount);
	}

	public void RefreshLimitCount(bool refreshVisible = false)
	{
		if (SkillButtonData == null)
		{
			return;
		}
		int limitUseSkillCount = 0;
		bool flag;
		if (SkillButtonData.IsLimitCountCustom)
		{
			flag = true;
			limitUseSkillCount = SkillButtonData.RemainingCountCustom;
		}
		else if (SkillButtonData.IsLimitCountVehicleSkill)
		{
			flag = true;
			limitUseSkillCount = SkillButtonData.RemainingCountVehicleSkill;
		}
		else
		{
			GroupSkillCdInfo groupSkillCdInfo = SkillButtonData.GetGroupSkillCdInfo();
			flag = groupSkillCdInfo != null && groupSkillCdInfo.LimitCount > 1;
			if (flag)
			{
				limitUseSkillCount = groupSkillCdInfo.RemainingCount;
			}
		}
		if (((NumComponent?.TargetActive ?? false) != flag) | refreshVisible)
		{
			if (NumComponent != null)
			{
				GetNumComponent?.SetComponentActive(flag);
			}
			else if (flag)
			{
				GetNumComponent?.SetComponentActive(flag);
			}
		}
		if (flag)
		{
			SetLimitUseSkillCount(limitUseSkillCount);
		}
	}

	public void RefreshSkillButtonLongPress()
	{
		if (SkillButtonData == null)
		{
			return;
		}
		bool flag = SkillButtonData.IsShowLongPress();
		if (flag)
		{
			BattleSkillLongPressItem getLongPressComponent = GetLongPressComponent;
			getLongPressComponent.SetComponentActive(flag);
			getLongPressComponent.SetAction(SkillButtonData.GetActionType());
			SkillButtonData.RefreshLongPressDuration();
			getLongPressComponent.SetDuration((float)SkillButtonData.GetLongPressDuration());
			if (SkillButtonData.GetIsLongPressing())
			{
				getLongPressComponent.StartProgress();
			}
		}
		else
		{
			LongPressComponent?.SetComponentActive(visibility: false);
		}
	}

	private void RefreshDotIndicator(bool show = true)
	{
		if (SkillButtonData == null)
		{
			return;
		}
		bool flag = SkillButtonData.IsEnableDotIndicator & show;
		bool flag2 = DotIndicatorComponent?.IsComponentActive ?? false;
		if (flag != flag2)
		{
			if (DotIndicatorComponent != null)
			{
				DotIndicatorComponent.SetComponentActive(flag);
			}
			else
			{
				GetDotIndicatorComponent?.SetComponentActive(flag);
			}
		}
		if (flag && DotIndicatorComponent != null)
		{
			DotIndicatorComponent.SetCount(SkillButtonData.DotIndicatorCount);
			string iconPath = (SkillButtonData as SkillButtonData)?.DotIndicatorIconPath ?? "";
			DotIndicatorComponent.SetIconPath(iconPath);
		}
	}

	public void RefreshCustomHdData(int from = -1, int param = 0)
	{
		switch (from)
		{
		case 101:
			RefreshConfigLongPress(from, param);
			break;
		case 5:
			RefreshDotIndicator();
			break;
		case 6:
		case 7:
			RefreshConfigLongPress(from, param);
			break;
		case 8:
			RefreshFrameSprite();
			LoadMaxAttributeEffect();
			break;
		case 10:
			RefreshButtonDisappear();
			break;
		}
	}

	public void InitVehicleHandle()
	{
		SkillButtonData?.InitVehicleHandle();
	}

	public void RefreshConfigLongPress(int from = -1, int param = 0)
	{
		if (SkillButtonData != null)
		{
			if (!SkillButtonData.GetIsConfigShowLongPress())
			{
				ConfigLongPressComponent?.SetComponentActive(visibility: false);
				return;
			}
			BattleSkillConfigLongPressItem getConfigLongPressComponent = GetConfigLongPressComponent;
			getConfigLongPressComponent.SetComponentActive(visibility: true);
			getConfigLongPressComponent.SetAction(SkillButtonData.GetActionType());
			getConfigLongPressComponent.SetDuration((float)SkillButtonData.GetLongPressTime());
			getConfigLongPressComponent.SetSharedFxActions(SkillButtonData.GetValidSharedHoldRingFxActions());
			getConfigLongPressComponent.SetCustomLogicParam(SkillButtonData as SkillButtonData, from, param);
		}
	}

	protected void ResetButtonDisappearStateForReuse()
	{
		if (ButtonDisappearComponent == null && !IsDisappearAnimFinished)
		{
			return;
		}
		ButtonDisappearComponent?.Destroy();
		ButtonDisappearComponent = null;
		IsDisappearAnimFinished = false;
		EBattleSkillItem[] dISAPPEAR_HIDE_ITEMS = DISAPPEAR_HIDE_ITEMS;
		foreach (EBattleSkillItem name in dISAPPEAR_HIDE_ITEMS)
		{
			UUISprite? sprite = GetSprite((int)name);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
		}
		if (UltraComponent != null)
		{
			UltraComponent.SetComponentActive(VisibleStateUtil.GetVisible(UltraComponentVisibleState));
		}
	}

	private void RefreshButtonDisappear()
	{
		if (SkillButtonData == null)
		{
			return;
		}
		bool flag = (SkillButtonData as SkillButtonData)?.IsButtonDisappear ?? false;
		GetButtonDisappearComponent?.SetDisappear(flag);
		if (flag)
		{
			return;
		}
		EBattleSkillItem[] dISAPPEAR_HIDE_ITEMS = DISAPPEAR_HIDE_ITEMS;
		foreach (EBattleSkillItem name in dISAPPEAR_HIDE_ITEMS)
		{
			UUISprite? sprite = GetSprite((int)name);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
		}
		if (UltraComponent != null)
		{
			UltraComponent.SetComponentActive(VisibleStateUtil.GetVisible(UltraComponentVisibleState));
		}
		if (IsDisappearAnimFinished)
		{
			IsDisappearAnimFinished = false;
			RefreshVisible();
		}
	}

	private void OnButtonDisappearAnimStart()
	{
		SkillButtonData obj = SkillButtonData as SkillButtonData;
		if (obj == null || !obj.IsButtonDisappear)
		{
			return;
		}
		EBattleSkillItem[] dISAPPEAR_HIDE_ITEMS = DISAPPEAR_HIDE_ITEMS;
		foreach (EBattleSkillItem name in dISAPPEAR_HIDE_ITEMS)
		{
			UUISprite? sprite = GetSprite((int)name);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		if (UltraComponent != null)
		{
			UltraComponent.SetComponentActive(visibility: false);
		}
	}

	private void OnButtonDisappearAnimFinished()
	{
		SkillButtonData obj = SkillButtonData as SkillButtonData;
		if (obj != null && obj.IsButtonDisappear)
		{
			IsDisappearAnimFinished = true;
			RefreshVisible();
		}
	}

	public void RefreshExtraEffect()
	{
		if (SkillButtonData == null)
		{
			return;
		}
		SkillButtonTypeFormationData formationData = SkillButtonData.GetFormationData();
		if (formationData == null || formationData.ExtraEffect == ESkillButtonExtraEffect.None)
		{
			if (ExtraEffectComponent != null)
			{
				ExtraEffectComponent.SetComponentActive(visibility: false);
			}
			return;
		}
		if (ExtraEffectComponent != null)
		{
			if (ExtraEffectComponent.GetEffectType() == formationData.ExtraEffect)
			{
				ExtraEffectComponent.SetComponentActive(visibility: true);
				ExtraEffectComponent.Refresh(formationData.ExtraEffectDuration);
				return;
			}
			ExtraEffectComponent.Destroy();
			ExtraEffectComponent = null;
		}
		if (formationData.ExtraEffect == ESkillButtonExtraEffect.Rhythm)
		{
			ExtraEffectComponent = new BattleSkillExtraEffectRhythmItem();
			ExtraEffectComponent.Init(GetExtraContainer());
			ExtraEffectComponent.SetComponentActive(visibility: true);
			ExtraEffectComponent.Refresh(formationData.ExtraEffectDuration);
		}
		ExtraEffectComponent?.SetEffectType(formationData.ExtraEffect);
	}

	public void RefreshSlideControl()
	{
		if (SkillButtonData != null && SkillButtonData.IsEnableSlideControl)
		{
			BattleUiModel.Instance.SlideControlData.Preload();
		}
	}

	private bool IsInputEnable()
	{
		if (SkillButtonData == null)
		{
			return false;
		}
		return SkillButtonData.IsEnable();
	}

	public virtual bool IsVisible()
	{
		if (SkillButtonData == null)
		{
			return false;
		}
		if (IsDisappearAnimFinished)
		{
			return false;
		}
		return SkillButtonData.IsVisible();
	}

	public EAttributeType GetAttributeId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return SkillButtonData.AttributeId;
	}

	public bool HasListenAttribute()
	{
		if (SkillButtonData != null)
		{
			return SkillButtonData.HasAttribute();
		}
		return false;
	}

	public bool ShouldListenUltraAttribute()
	{
		if (SkillButtonData == null)
		{
			return false;
		}
		if (SkillButtonData.HasAttribute())
		{
			return SkillButtonData.AttributeUsageMode == ESkillButtonAttributeUsageMode.Ultra;
		}
		return false;
	}

	public SkillButtonData? GetSkillButtonData()
	{
		return SkillButtonData as SkillButtonData;
	}

	public int GetInputIndex()
	{
		return InputIndex;
	}

	public void SetInputFeedbackOnly(bool enabled)
	{
		if (IsInputFeedbackOnly == enabled)
		{
			return;
		}
		ResetInputFeedback();
		if (enabled)
		{
			BlockInputFeedbackRaycasts(RootItem);
		}
		else
		{
			foreach (var (val2, raycastTarget) in InputFeedbackRaycastStates)
			{
				if (((UnrealObject)val2).IsValid())
				{
					val2.SetRaycastTarget(raycastTarget);
				}
			}
			InputFeedbackRaycastStates.Clear();
		}
		IsInputFeedbackOnly = enabled;
		ConfigLongPressComponent?.SetInputFeedbackOnly(enabled);
	}

	private void BlockInputFeedbackRaycasts(UUIItem item)
	{
		InputFeedbackRaycastStates[item] = item.IsRaycastTarget();
		item.SetRaycastTarget(false);
		TArray<UUIItem> attachUIChildren = item.GetAttachUIChildren();
		int i = 0;
		for (int num = attachUIChildren.Num(); i < num; i++)
		{
			BlockInputFeedbackRaycasts(attachUIChildren.Get(i));
		}
	}

	private void SetInputRaycastTarget(UUIItem item, bool raycast)
	{
		if (IsInputFeedbackOnly)
		{
			InputFeedbackRaycastStates[item] = raycast;
			item.SetRaycastTarget(false);
		}
		else
		{
			item.SetRaycastTarget(raycast);
		}
	}

	public void SetInputFeedback(string actionName, bool isPressed)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (SkillButtonData == null)
		{
			return;
		}
		ConfigLongPressComponent?.SetInputFeedback(actionName, isPressed);
		if ((isPressed ? SkillButtonData.GetActionName() : InputFeedbackActionName) != actionName)
		{
			return;
		}
		if (isPressed)
		{
			if (SkillButtonData.IsEnable() && SkillButtonData.IsVisible() && TargetAlpha != 0f)
			{
				if (InputFeedbackReleaseTimer != null)
				{
					RemoveInputFeedbackReleaseTimer();
					ReleaseInputFeedback();
				}
				IsInputFeedbackPressed = true;
				InputFeedbackActionName = actionName;
				InputFeedbackPressTime = Time.Instance.SystemNow;
				OnInputAction();
				UUIButtonComponent? skillButton = SkillButton;
				if (skillButton != null)
				{
					((UUISelectableComponent)skillButton).SetSelectionState((EUISelectableSelectionState)2);
				}
			}
		}
		else
		{
			if (!IsInputFeedbackPressed)
			{
				return;
			}
			RemoveInputFeedbackReleaseTimer();
			double num = 80.0 - (Time.Instance.SystemNow - InputFeedbackPressTime);
			if (num > 0.0)
			{
				InputFeedbackReleaseTimer = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
				{
					InputFeedbackReleaseTimer = null;
					ReleaseInputFeedback();
				}), (float)Math.Max(num, 20.0), (Stat)null, (string)null, true, 1f);
			}
			else
			{
				ReleaseInputFeedback();
			}
		}
	}

	public void ResetInputFeedback()
	{
		RemoveInputFeedbackReleaseTimer();
		ReleaseInputFeedback();
		ConfigLongPressComponent?.ResetInputFeedback();
	}

	private void ReleaseInputFeedback()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (IsInputFeedbackPressed)
		{
			IsInputFeedbackPressed = false;
			InputFeedbackActionName = null;
			if (SkillButton != null)
			{
				((UUISelectableComponent)SkillButton).SetSelectionState(((UUISelectableComponent)SkillButton).GetSelectionState());
			}
		}
	}

	private void RemoveInputFeedbackReleaseTimer()
	{
		if (InputFeedbackReleaseTimer != null)
		{
			TimerSystem.RealTimeInstance.Remove(InputFeedbackReleaseTimer);
			InputFeedbackReleaseTimer = null;
		}
	}

	public virtual void OnInputAction(bool bForcePlayClickEffect = false)
	{
		if (bForcePlayClickEffect || (SkillButtonData != null && SkillButtonData.IsEnable() && SkillButtonData.IsVisible()))
		{
			ClickEffect?.Play();
		}
	}

	public void SetVisibleByExploreMode(bool visible, bool anim = false)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		bool raycast = false;
		if (visible)
		{
			TargetAlpha = BaseAlpha;
			raycast = true;
		}
		else
		{
			TargetAlpha = 0f;
		}
		if (RootItem == null)
		{
			return;
		}
		SetInputRaycastTarget(RootItem, raycast);
		GetItem(8).SetUIActive(visible);
		if (!anim)
		{
			if (AlphaTweenComp != null)
			{
				AlphaTweenComp.Stop();
			}
			RootItem.SetAlpha(TargetAlpha);
			return;
		}
		if (AlphaTweenComp == null)
		{
			UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
			AlphaTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass is ULGUIPlayTweenComponent) ? componentByClass : null);
		}
		else
		{
			AlphaTweenComp.Stop();
		}
		ULGUIPlayTween playTween = AlphaTweenComp.GetPlayTween();
		ULGUIPlayTween obj = ((playTween is ULGUIPlayTween_Float) ? playTween : null);
		((ULGUIPlayTween_Float)obj).from = RootItem.GetAlpha();
		((ULGUIPlayTween_Float)obj).to = TargetAlpha;
		AlphaTweenComp.Play();
	}

	protected void OnDeactivate()
	{
	}

	public void SetOnVisibleChangedCallback(Action callback)
	{
		OnVisibleChangedCallback = callback;
	}

	public void SetSkillItemLayout(SkillItemLayout layout)
	{
		if (LayoutIndex != layout.Index)
		{
			LayoutIndex = layout.Index;
			UUIItem? rootItem = RootItem;
			UUIItem val = ((rootItem != null) ? rootItem.GetParentAsUIItem() : null);
			if (val != null)
			{
				val.SetUIParent(layout.Item, false);
			}
			if (layout.Index == 0 && val != null)
			{
				val.SetHierarchyIndex(1);
			}
		}
	}

	public InputMultiKeyItem? GetKeyItem()
	{
		return KeyItem;
	}

	public bool GetSkillButtonInteractive()
	{
		UUIButtonComponent? skillButton = SkillButton;
		if (skillButton == null)
		{
			return false;
		}
		return ((UUISelectableComponent)skillButton).IsSelfInteractive;
	}
}

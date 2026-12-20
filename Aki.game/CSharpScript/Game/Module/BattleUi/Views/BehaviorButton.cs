using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.SkillButtonUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BehaviorButton : BattleChildView
{
	private enum EChildType
	{
		BehaviorButton,
		IconSprite,
		ClickEffectNiagara,
		DynamicEffectNiagara,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BehaviorButton _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BehaviorButton behaviorButton = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				if (!Info.Instance.IsInTouch())
				{
					UUIItem item = behaviorButton.GetItem(4);
					behaviorButton.KeyItem = new InputMultiKeyItem();
					UniTask val2 = behaviorButton.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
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

	private BehaviorButtonData? BehaviorButtonData;

	private string SkillIconPath = string.Empty;

	private int? LoadIconHandleId;

	private UUISpriteTransition? SpriteTransition;

	protected string? KeyActionName;

	public EBehaviorType BehaviorType = EBehaviorType.Aim;

	private InputMultiKeyItem? KeyItem;

	private BattleUiNiagaraItem? ClickEffect;

	private ULGUIPlayTweenComponent? AlphaTweenComp;

	private float TargetAlpha = 1f;

	private float BaseAlpha = 1f;

	private Action? OnVisibleChangedCallback;

	private BattleSkillItemDynamicEffect? DynamicEffect;

	private bool IsInputFeedbackOnly;

	private readonly Dictionary<UUIItem, bool> InputFeedbackRaycastStates = new Dictionary<UUIItem, bool>();

	private IBehaviorButtonExtension? Extension;

	private bool IsPressed;

	private CSharpScript.Game.Input.EInputAction PressAction = CSharpScript.Game.Input.EInputAction.None;

	private int? PressEntityId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((4, typeof(UUIItem)));
		}
	}

	public override void Initialize(object? paramsObj = null)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		base.Initialize(paramsObj);
		if (!(paramsObj is EBehaviorType behaviorType))
		{
			throw new InvalidCastException();
		}
		BehaviorType = behaviorType;
		AddEvents();
		UUISprite sprite = GetSprite(1);
		UActorComponent componentByClass = ((UActorComponent)sprite).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteTransition.StaticClass()));
		SpriteTransition = (UUISpriteTransition?)(object)((componentByClass is UUISpriteTransition) ? componentByClass : null);
		ClickEffect = new BattleUiNiagaraItem(GetUiNiagara(2));
		DynamicEffect = new BattleSkillItemDynamicEffect(GetUiNiagara(3));
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__22))]
	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Reset()
	{
		CancelInteraction();
		SetInputFeedbackOnly(enabled: false);
		base.Reset();
	}

	protected override void OnHideBattleChildView()
	{
		CancelInteraction();
	}

	protected override void OnBeforeDestroy()
	{
		RegisterExtension(null);
		BehaviorButtonData = null;
		KeyItem = null;
		ClickEffect?.Stop();
		ClickEffect = null;
		if (LoadIconHandleId.HasValue)
		{
			LguiSpriteManager.Instance.CancelAsyncLoad(LoadIconHandleId.Value);
			LoadIconHandleId = null;
		}
		DynamicEffect?.Reset();
		DynamicEffect = null;
		RemoveEvents();
		AlphaTweenComp = null;
		OnVisibleChangedCallback = null;
	}

	private void AddEvents()
	{
		UUIButtonComponent? button = GetButton(0);
		button.OnPointDownCallBack.Bind((Action)OnPressBehaviorButton);
		button.OnPointUpCallBack.Bind((Action)OnReleaseBehaviorButton);
		button.OnPointCancelCallBack.Bind((Action)CancelInteraction);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChanged);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChanged));
		UUIButtonComponent button = GetButton(0);
		if (button != null && ((UnrealObject)button).IsValid())
		{
			((FScriptDelegate)button.OnPointDownCallBack).Unbind();
			((FScriptDelegate)button.OnPointUpCallBack).Unbind();
			((FScriptDelegate)button.OnPointCancelCallBack).Unbind();
		}
	}

	private void OnInputControllerChanged(EInputControllerType previous, EInputControllerType current)
	{
		CancelInteraction();
	}

	public void RegisterExtension(IBehaviorButtonExtension? extension)
	{
		if (Extension == extension)
		{
			return;
		}
		CancelInteraction();
		Extension?.Detach();
		Extension = extension;
		if (Extension != null)
		{
			AActor owner = ((UActorComponent)GetButton(0)).GetOwner();
			Extension.Attach(new BehaviorButtonContext(owner, () => IsPressed, CanInteract));
		}
	}

	private bool CanInteract()
	{
		if (BehaviorButtonData == null || IsInputFeedbackOnly || TargetAlpha == 0f || IsDestroyOrDestroying)
		{
			return false;
		}
		if (IsPressed && (PressAction != BehaviorButtonData.InputAction || PressEntityId != ((ObjectBase)(BehaviorButtonData.EntityHandle?.Entity?)).Id))
		{
			return false;
		}
		return IsUiActiveInHierarchy();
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

	private void OnPressBehaviorButton()
	{
		bool flag = CanInteract();
		if (IsPressed || !flag)
		{
			return;
		}
		IsPressed = true;
		PressAction = BehaviorButtonData.InputAction;
		PressEntityId = ((ObjectBase)(BehaviorButtonData.EntityHandle?.Entity?)).Id;
		InputAction(PressAction, EInputState.Press);
		if (IsPressed)
		{
			EventSystem.Instance.Emit(EEventName.OnPressOrReleaseBehaviorButton, p1: true, BehaviorType);
			if (IsPressed)
			{
				Extension?.OnPressed();
			}
		}
	}

	private void OnReleaseBehaviorButton()
	{
		EndInteraction(canceled: false);
	}

	public void CancelInteraction()
	{
		EndInteraction(canceled: true);
	}

	private void EndInteraction(bool canceled)
	{
		bool isPressed = IsPressed;
		CSharpScript.Game.Input.EInputAction pressAction = PressAction;
		IsPressed = false;
		PressAction = CSharpScript.Game.Input.EInputAction.None;
		PressEntityId = null;
		if (canceled)
		{
			Extension?.Cancel();
		}
		else
		{
			Extension?.OnReleased();
		}
		if (isPressed)
		{
			if (canceled)
			{
				InputController.Instance.InputAction(pressAction, EInputState.Release);
			}
			else
			{
				InputAction(pressAction, EInputState.Release);
			}
			EventSystem.Instance.Emit(EEventName.OnPressOrReleaseBehaviorButton, p1: false, BehaviorType);
		}
	}

	public void Refresh(BehaviorButtonData? behaviorButtonData)
	{
		if (IsPressed && (behaviorButtonData == null || BehaviorButtonData != behaviorButtonData || PressAction != behaviorButtonData.InputAction || PressEntityId != ((ObjectBase)(behaviorButtonData.EntityHandle?.Entity?)).Id))
		{
			CancelInteraction();
		}
		BehaviorButtonData = behaviorButtonData;
		RefreshVisible();
		if (behaviorButtonData != null)
		{
			RefreshEnable(bForce: true);
			RefreshSkillIcon();
			RefreshDynamicEffect();
			RefreshKey();
		}
	}

	public void RefreshAll()
	{
		if (BehaviorButtonData != null)
		{
			Refresh(BehaviorButtonData);
		}
	}

	private void InputAction(CSharpScript.Game.Input.EInputAction inputAction, EInputState inputState)
	{
		OnInputAction();
		InputController.Instance.InputAction(inputAction, inputState);
	}

	public void OnInputAction()
	{
		if (TargetAlpha != 0f)
		{
			ClickEffect?.Play();
		}
	}

	public void SetInputFeedbackOnly(bool enabled)
	{
		if (IsInputFeedbackOnly == enabled)
		{
			return;
		}
		IsInputFeedbackOnly = enabled;
		if (enabled)
		{
			CancelInteraction();
			BlockInputFeedbackRaycasts(RootItem);
			return;
		}
		foreach (var (val2, raycastTarget) in InputFeedbackRaycastStates)
		{
			if (((UnrealObject)val2).IsValid())
			{
				val2.SetRaycastTarget(raycastTarget);
			}
		}
		InputFeedbackRaycastStates.Clear();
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

	public void RefreshSkillIcon()
	{
		if (BehaviorButtonData != null)
		{
			string skillTexturePath = BehaviorButtonData.GetSkillTexturePath();
			SetSkillIcon(skillTexturePath);
		}
	}

	private void SetSkillIcon(string skillIconPath)
	{
		if (string.IsNullOrEmpty(skillIconPath) || SkillIconPath == skillIconPath)
		{
			return;
		}
		if (LoadIconHandleId.HasValue)
		{
			LguiSpriteManager.Instance.CancelAsyncLoad(LoadIconHandleId.Value);
		}
		UUISprite skillSprite = GetSprite(1);
		bool loading = true;
		LoadIconHandleId = LguiSpriteManager.Instance.LoadAsync(skillIconPath, (ULGUISpriteData_BaseObject? skillIconSprite) =>
		{
			loading = false;
			LoadIconHandleId = null;
			if (skillSprite != null && skillIconSprite != null)
			{
				((UUISpriteBase)skillSprite).SetSprite(skillIconSprite, false);
				if (!((UUIItem)skillSprite).bIsUIActive)
				{
					((UUIItem)skillSprite).SetUIActive(true);
				}
				if (SpriteTransition != null)
				{
					SpriteTransition.SetAllTransitionSprite(skillIconSprite);
				}
			}
		}, 100);
		SkillIconPath = skillIconPath;
		if (!loading)
		{
			LoadIconHandleId = null;
		}
	}

	public void RefreshVisible()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem == null || !((UnrealObject)rootItem).IsValid())
		{
			return;
		}
		bool flag = IsVisible();
		if (flag != RootItem.bIsUIActive)
		{
			if (flag)
			{
				Show();
				RefreshEnable(bForce: true);
			}
			else
			{
				Hide();
			}
			OnVisibleChangedCallback?.Invoke();
		}
	}

	public bool IsVisible()
	{
		if (BehaviorButtonData == null)
		{
			return false;
		}
		if (BehaviorType == EBehaviorType.LockTarget && !FunctionModel.Instance.IsOpen(10031))
		{
			return false;
		}
		return BehaviorButtonData.IsVisible();
	}

	public void RefreshEnable(bool bForce)
	{
	}

	public void SetVisibleByExploreMode(bool visible, bool anim = false)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (visible)
		{
			TargetAlpha = BaseAlpha;
			flag = true;
		}
		else
		{
			TargetAlpha = 0f;
			CancelInteraction();
		}
		if (RootItem == null)
		{
			return;
		}
		if (IsInputFeedbackOnly)
		{
			InputFeedbackRaycastStates[RootItem] = flag;
		}
		RootItem.SetRaycastTarget(flag && !IsInputFeedbackOnly);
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

	public void SetOnVisibleChangedCallback(Action callback)
	{
		OnVisibleChangedCallback = callback;
	}

	public void RefreshDynamicEffect()
	{
		Nullable dynamicEffectConfig = GetDynamicEffectConfig();
		DynamicEffect?.RefreshDynamicEffect(dynamicEffectConfig);
	}

	protected Nullable GetDynamicEffectConfig()
	{
		if (BehaviorButtonData == null)
		{
			return null;
		}
		return BehaviorButtonData.GetDynamicEffectConfig();
	}

	public InputMultiKeyItem? GetKeyItem()
	{
		return KeyItem;
	}

	public void RefreshKey()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		string actionName = BehaviorButtonData.GetActionName();
		if ((int)Info.Instance.OperationType != 2)
		{
			KeyActionName = actionName;
		}
		else if (!(KeyActionName == actionName))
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
			KeyActionName = actionName;
		}
	}

	public string? GetActionName()
	{
		return KeyActionName;
	}
}

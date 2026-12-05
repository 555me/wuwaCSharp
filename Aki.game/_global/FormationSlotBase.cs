using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class FormationSlotBase : UiPanelBase, IDraggableSlot, IRoleSlotView, ISlotMountPoint
{
	public Action<ULGUIPointerEventData?, int, int, int>? OnPointDown;

	public Action<UUIItem, int, int, int>? OnGamePadDown;

	public Func<bool>? CanStartDrag;

	public Action? OnDragStart;

	public Action<ULGUIPointerEventData?>? OnDragMove;

	public Action<bool>? OnDragEnd;

	public bool IsDragDisabled;

	protected Action<int>? OnSelectRole;

	protected int? ConfigId;

	protected int? SkinId;

	protected int? PlayerInternal;

	protected int? OnlineIndex;

	protected bool IsSelfSlot;

	protected bool IsThirdPartyVisibleInternal;

	protected List<ISlotExtension> Extensions = new List<ISlotExtension>();

	private bool NeedTick;

	protected bool StartDrag;

	private float StartDragTime;

	private bool HaveCustomShield;

	protected readonly int Position;

	protected readonly IFormationProvider Provider;

	protected abstract string LogTag { get; }

	protected FormationSlotBase(int position, IFormationProvider provider)
	{
		Position = position;
		Provider = provider;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
	}

	protected override void OnBeforeDestroy()
	{
		SlotExtensionRegistry.DetachAll(Extensions);
		Extensions = new List<ISlotExtension>();
	}

	protected void OnClickChooseButton()
	{
		if (!(StartDragTime > 250f) && FormationViewDragController.DraggingIndex == 0)
		{
			OnSelectRole?.Invoke(Position);
		}
	}

	public void BindOnSelectRole(Action<int> onSelectRole)
	{
		OnSelectRole = onSelectRole;
	}

	public int? GetConfigId()
	{
		return ConfigId;
	}

	public int? GetPlayer()
	{
		return PlayerInternal;
	}

	public int GetPlayerId()
	{
		return PlayerInternal.GetValueOrDefault();
	}

	public int? GetOnlineIndex()
	{
		return OnlineIndex;
	}

	protected void BindDragCallbacks(UUIDraggableComponent draggableComponent)
	{
		draggableComponent.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
		draggableComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
		draggableComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDown);
		draggableComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDrag);
	}

	private void OnPointerUp(ULGUIPointerEventData? eventData)
	{
		if (FormationViewDragController.DraggingIndex == Position)
		{
			FormationViewDragController.DraggingIndex = 0;
			NeedTick = false;
			EndShowDragItem();
			StopMove();
		}
	}

	private void OnPointerDown(ULGUIPointerEventData? eventData)
	{
		StartDragTime = 0f;
		if (ConfigId.HasValue && ConfigId != 0 && IsSelfSlot && !IsDragDisabled)
		{
			if (FormationViewDragController.DraggingIndex != 0)
			{
				Log.Instance.Info((ELogModule)45, (ELogAuthor)108, LogTag + "-CanDragStart-false", default(ReadOnlySpan<(string, object)>));
				return;
			}
			FormationViewDragController.DraggingIndex = Position;
			NeedTick = true;
			OnPointDown?.Invoke(eventData, ConfigId.GetValueOrDefault(), SkinId.GetValueOrDefault(), Position);
		}
	}

	private void OnPointerDrag(ULGUIPointerEventData? eventData)
	{
		if (eventData != null && StartDrag)
		{
			OnDragMove?.Invoke(eventData);
		}
	}

	public void GamePadPress()
	{
		StartDragTime = 0f;
		if (ConfigId.HasValue && ConfigId != 0 && IsSelfSlot && !IsDragDisabled)
		{
			NeedTick = true;
			OnGamePadDown?.Invoke(GetRootItem(), ConfigId.GetValueOrDefault(), SkinId.GetValueOrDefault(), Position);
		}
	}

	public void GamePadRelease()
	{
		if (!StartDrag)
		{
			if (StartDragTime <= 250f)
			{
				OnSelectRole?.Invoke(Position);
			}
			GamePadUp();
		}
	}

	public void GamePadUp(bool isCancel = false)
	{
		if (ConfigId.HasValue && ConfigId != 0)
		{
			NeedTick = false;
			EndShowDragItem();
			StopMove(isCancel);
		}
	}

	public void MouseCancelDrag()
	{
		if (ConfigId.HasValue && ConfigId != 0)
		{
			FormationViewDragController.DraggingIndex = 0;
			NeedTick = false;
			EndShowDragItem();
			StopMove(isCancel: true);
		}
	}

	public void OnTick(float delta)
	{
		if (NeedTick)
		{
			StartDragTime += delta;
			if (StartDragTime > 750f)
			{
				StartMoveDragItem();
			}
			else if (StartDragTime > 250f)
			{
				StartShowDragItem();
			}
		}
	}

	private void StartShowDragItem()
	{
		if (!HaveCustomShield)
		{
			FormationViewDragController.SetCustomShield(active: false);
			HaveCustomShield = true;
		}
		OnDragShowProgress((StartDragTime - 250f) / 500f);
	}

	public void EndShowDragItem()
	{
		if (HaveCustomShield)
		{
			FormationViewDragController.SetCustomShield(active: true);
			HaveCustomShield = false;
		}
		OnDragShowEnd();
	}

	private void StartMoveDragItem()
	{
		if (!StartDrag && (CanStartDrag == null || CanStartDrag()))
		{
			StartDrag = true;
			SlotExtensionRegistry.InvokeStartMove(Extensions);
			EndShowDragItem();
			OnDragStart?.Invoke();
			OnEnterMoveState();
		}
	}

	private void StopMove(bool isCancel = false)
	{
		if (ConfigId.HasValue && ConfigId != 0 && StartDrag)
		{
			StartDrag = false;
			OnExitMoveState();
			SlotExtensionRegistry.InvokeStopMove(Extensions);
			OnDragEnd?.Invoke(isCancel);
		}
	}

	private void OnInputAnyKey(bool bPress, FKey key)
	{
		if ((StartDrag & bPress) && !Info.Instance.IsInGamepad())
		{
			MouseCancelDrag();
		}
	}

	protected abstract void OnDragShowProgress(float fill);

	protected abstract void OnDragShowEnd();

	protected virtual void OnEnterMoveState()
	{
	}

	protected virtual void OnExitMoveState()
	{
	}

	protected void RefreshName(string name)
	{
		UUIText nameText = GetNameText();
		if (nameText != null)
		{
			if (name == "")
			{
				((UUIItem)nameText).SetUIActive(false);
				return;
			}
			((UUIItem)nameText).SetUIActive(true);
			nameText.SetText(name, true);
		}
	}

	protected void RefreshLevel(int level)
	{
		UUIArtText? levelArtText = GetLevelArtText();
		if (levelArtText != null)
		{
			levelArtText.SetText(level.ToString());
		}
	}

	public void RefreshPing(ENetPingState ping)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		string text = null;
		if ((int)ping != 0)
		{
			if ((int)ping == 3)
			{
				text = "SP_SignalPoor";
			}
		}
		else
		{
			text = "SP_SignalUnknown";
		}
		UUISprite pingSprite = GetPingSprite();
		if (text == null)
		{
			((UUIItem)pingSprite).SetUIActive(false);
			return;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
		SetSpriteByPath(resourcePath, pingSprite, setSize: false);
		((UUIItem)pingSprite).SetUIActive(true);
	}

	protected abstract UUISprite? GetPingSprite();

	protected abstract UUIText? GetNameText();

	protected abstract UUIArtText? GetLevelArtText();

	public abstract void Refresh(IRoleSlotDisplayData data);

	public abstract void ResetRole();

	public abstract void ShowOtherItemUpState();

	public abstract void RefreshLockItemState(bool isDrag);

	public virtual void Reset()
	{
		OnSelectRole = null;
		ResetRole();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		return SlotExtensionRegistry.QueryGuideItem(Extensions, configParams);
	}

	public abstract AActor GetRoleItemOwner();

	public virtual AActor GetPanelRoleItemOwner()
	{
		return GetRoleItemOwner();
	}

	public abstract AActor? GetLikeItemOwner();

	public abstract AActor? GetTrialRoleItemOwner();

	public abstract UUIItem? GetChooseButtonRoot();

	public abstract AActor? GetSkillBranchToggleItemOwner();

	public IFormationProvider GetProvider()
	{
		return Provider;
	}
}

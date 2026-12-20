using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using UnrealEngine;

internal sealed class DiceGameBattleBadgeItem : DiceGameEntryGrid<DiceGameBadgeDataComponent?>
{
	private enum EComponents
	{
		BadgeIconTexture = 0,
		LockRoot = 1,
		ActivationRoot = 2,
		BadgeButton = 4
	}

	private readonly DiceGameBattleInfoPanel OwnerPanel;

	private DiceGameBadgeDataComponent? EntityData;

	private DiceGameBadgeViewComponent? BoundView;

	private LevelSequencePlayer? AnimationPlayer;

	private string IconPath = string.Empty;

	internal Action<bool>? PointerChanged;

	internal DiceGameBattleBadgeItem(DiceGameBattleInfoPanel ownerPanel)
	{
		OwnerPanel = ownerPanel;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		AnimationPlayer = new LevelSequencePlayer(RootItem);
		UUIButtonComponent? button = GetButton(4);
		button.OnClickCallBack.Bind((Action)OnBadgeClicked);
		button.OnPointEnterCallBack.Bind((Action)OnPointerEnter);
		button.OnPointExitCallBack.Bind((Action)OnPointerExit);
	}

	public override void Refresh(DiceGameBadgeDataComponent? entityData, bool selected, int index)
	{
		GridIndex = index;
		if (EntityData != entityData)
		{
			UnbindEntityView();
			EntityData = entityData;
		}
		RefreshData();
	}

	internal int GetEntityIncId()
	{
		return EntityData?.IncId ?? 0;
	}

	internal UUIItem? GetGuideButtonUiItem()
	{
		if (IsDestroyOrDestroying)
		{
			return null;
		}
		UUIButtonComponent? button = GetButton(4);
		if (button == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)button).GetRootComponent();
	}

	internal void RefreshData()
	{
		string text = EntityData?.GetIcon() ?? string.Empty;
		UUITexture texture = GetTexture(0);
		((UUIItem)texture).SetUIActive(!string.IsNullOrEmpty(text));
		if (IconPath != text)
		{
			IconPath = text;
			if (!string.IsNullOrEmpty(text))
			{
				SetTextureByPath(text, texture);
			}
		}
		GetItem(1).SetUIActive(false);
		UUIItem? item = GetItem(2);
		DiceGameBadgeDataComponent? entityData = EntityData;
		item.SetUIActive(entityData != null && entityData.Effects.Count > 0);
		((UUIBatchGeometryRenderable)texture).SetIsGray(EntityData?.Locked ?? false);
		((UUISelectableComponent)GetButton(4)).SetSelfInteractive(EntityData != null);
	}

	internal void BindEntityView()
	{
		if (EntityData != null && !IsDestroyOrDestroying && !OwnerPanel.IsHideOrHiding && OwnerPanel.IsPlayerBound(EntityData.OwnerPlayer))
		{
			DiceGameBadgeViewComponent diceGameBadgeViewComponent = EntityData.GetEntity()?.GetComponent<DiceGameBadgeViewComponent>();
			if (BoundView != diceGameBadgeViewComponent)
			{
				UnbindEntityView();
				BoundView = diceGameBadgeViewComponent;
			}
			diceGameBadgeViewComponent?.Bind(this);
		}
	}

	internal void UnbindEntityView()
	{
		BoundView?.UnbindFrom(this);
		BoundView = null;
	}

	public override void Clear()
	{
		UnbindEntityView();
		EntityData = null;
		RefreshData();
	}

	internal UniTask PlayLockAnimAsync(float? playRate = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		float valueOrDefault = playRate.GetValueOrDefault();
		if (!playRate.HasValue)
		{
			valueOrDefault = DiceGameMatchModel.Instance.PlaybackSpeed;
			playRate = valueOrDefault;
		}
		return AnimationPlayer.PlaySequenceAsync("Lock", new CustomPromise<bool>(), blockClick: false, playReverse: false, playRate);
	}

	internal UniTask PlayActivateAnimAsync(float? playRate = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		float valueOrDefault = playRate.GetValueOrDefault();
		if (!playRate.HasValue)
		{
			valueOrDefault = DiceGameMatchModel.Instance.PlaybackSpeed;
			playRate = valueOrDefault;
		}
		return AnimationPlayer.PlaySequenceAsync("Activate", new CustomPromise<bool>(), blockClick: false, playReverse: false, playRate);
	}

	protected override void OnBeforeHide()
	{
		UnbindEntityView();
		OnPointerExit();
	}

	protected override void OnBeforeDestroy()
	{
		UnbindEntityView();
		EntityData = null;
		AnimationPlayer?.Clear();
		AnimationPlayer = null;
		UUIButtonComponent? button = GetButton(4);
		((FScriptDelegate)button.OnClickCallBack).Unbind();
		((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
		((FScriptDelegate)button.OnPointExitCallBack).Unbind();
		OnPointerExit();
		PointerChanged = null;
	}

	private void OnBadgeClicked()
	{
		if (EntityData != null)
		{
			DiceGameBattleTipsView.ShowEntity(EntityData);
		}
	}

	private void OnPointerEnter()
	{
		PointerChanged?.Invoke(obj: true);
	}

	private void OnPointerExit()
	{
		PointerChanged?.Invoke(obj: false);
	}
}

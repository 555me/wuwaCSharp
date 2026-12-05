using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi;
using UnrealEngine;

public class LockCursorUnit : HudUnitBase
{
	private enum EChildType
	{
		Item1,
		Item2,
		Item3,
		BarSprite,
		AnimSprite,
		Item4
	}

	private enum ELockState
	{
		None,
		ForceLock,
		LookAt,
		NormalLock
	}

	private enum EVisibleReason
	{
		Default = 0,
		Tag = 2
	}

	private float UnlockTimeDown = -1f;

	private float CurrentTime;

	private ELockState LockState;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool HasHiddenTag;

	private int LockEntityId;

	private int LockAudioEntityId;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RootItem.SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
		GetItem(1).SetUIActive(true);
		GetItem(2).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		SetBarPercent(1f);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Tick(float delta)
	{
		if (!(UnlockTimeDown < 0f))
		{
			if (CurrentTime > UnlockTimeDown)
			{
				SetBarPercent(1f);
				return;
			}
			float barPercent = CurrentTime / UnlockTimeDown;
			SetBarPercent(barPercent);
			CurrentTime += delta;
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
	}

	public void Activate()
	{
		SetVisible(bVisible: true);
	}

	public void Deactivate()
	{
		SetLockState(ELockState.None);
		SetVisible(bVisible: false);
	}

	public override void SetActive(bool visibility)
	{
		if (!visibility)
		{
			DeactivateUnlockTimeDown();
		}
		SetBarSpriteVisible(!HasHiddenTag);
		GetItem(1).SetUIActive(!HasHiddenTag);
		((UUIItem)GetSprite(4)).SetUIActive(!HasHiddenTag);
		base.SetActive(visibility);
	}

	public bool IsForceLockState()
	{
		return LockState == ELockState.ForceLock;
	}

	public void ActivateUnlockTimeDown(float time)
	{
		UnlockTimeDown = time;
		CurrentTime = 0f;
	}

	public void DeactivateUnlockTimeDown()
	{
		UnlockTimeDown = -1f;
		CurrentTime = 0f;
		SetBarPercent(1f);
	}

	public void Refresh(EntityHandle? lockTarget, EntityHandle? selfEntity, bool isPlayerLock)
	{
		int valueOrDefault = (((ObjectBase)(lockTarget?.Entity?)).Id).GetValueOrDefault();
		LockEntityId = valueOrDefault;
		object obj;
		if (lockTarget == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = lockTarget.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		HasHiddenTag = baseTagComponent != null && (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身.隐藏锁定UI"]) || baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏界面功能.隐藏锁定UI"]));
		SetVisible(!HasHiddenTag, 2);
		ELockState lockState = RefreshLockState(selfEntity, isPlayerLock);
		RefreshLockAudio(lockState);
		SetLockState(lockState);
	}

	private ELockState RefreshLockState(EntityHandle? selfEntity, bool isPlayerLock)
	{
		if (HasHiddenTag)
		{
			return ELockState.None;
		}
		if (!isPlayerLock)
		{
			return ELockState.NormalLock;
		}
		if (selfEntity == null || !selfEntity.Valid)
		{
			return ELockState.None;
		}
		BaseTagComponent component = ((Entity)selfEntity.Entity).GetComponent<BaseTagComponent>();
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态.注视方向"]))
		{
			return ELockState.ForceLock;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态.看向方向"]))
		{
			return ELockState.LookAt;
		}
		return ELockState.NormalLock;
	}

	private void RefreshLockAudio(ELockState lockState)
	{
		if (lockState == ELockState.ForceLock)
		{
			if (lockState != LockState)
			{
				PlayForceLockAudio();
				LockAudioEntityId = LockEntityId;
			}
			else if (LockAudioEntityId != LockEntityId)
			{
				LockAudioEntityId = LockEntityId;
				PlaySwitchForceLockAudio();
			}
		}
	}

	private void SetLockState(ELockState lockState)
	{
		if (lockState != LockState)
		{
			if (LockState == ELockState.None)
			{
				PlayStartSequence();
			}
			else if (LockState == ELockState.LookAt)
			{
				PlayLookAtUnlockSequence();
			}
			if (lockState == ELockState.LookAt)
			{
				PlayLookAtLockSequence();
			}
			LockState = lockState;
			UUIItem item = GetItem(2);
			UUIItem item2 = GetItem(5);
			switch (lockState)
			{
			case ELockState.ForceLock:
				item.SetUIActive(true);
				item2.SetUIActive(false);
				break;
			case ELockState.LookAt:
				item.SetUIActive(false);
				item2.SetUIActive(true);
				break;
			default:
				item.SetUIActive(false);
				item2.SetUIActive(false);
				break;
			}
		}
	}

	private void SetBarSpriteVisible(bool bVisible)
	{
		UUISprite sprite = GetSprite(3);
		if (((UUIItem)sprite).IsUIActiveSelf() != bVisible)
		{
			((UUIItem)sprite).SetUIActive(bVisible);
		}
	}

	public void SetBarPercent(float percent)
	{
		GetSprite(3).SetFillAmount(percent);
	}

	private void PlayStartSequence()
	{
		LevelSequencePlayer.PlaySequencePurely("Start");
	}

	private void PlayLookAtLockSequence()
	{
		LevelSequencePlayer.PlaySequencePurely("Lock");
	}

	private void PlayLookAtUnlockSequence()
	{
		LevelSequencePlayer.PlaySequencePurely("Unlock");
	}

	private void PlayForceLockAudio()
	{
		BattleUiModel.Instance.AudioData?.PlayAudio(EBattleUiAudioType.ForceLock, EBattleUiChild.BattleHud);
	}

	private void PlaySwitchForceLockAudio()
	{
		BattleUiModel.Instance.AudioData?.PlayAudio(EBattleUiAudioType.SwitchForceLock, EBattleUiChild.BattleHud);
	}
}

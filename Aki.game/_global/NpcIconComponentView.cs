using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NpcIconComponentView : UiPanelBase
{
	protected FRotator RootActorRotation;

	private bool IsRotationCacheValid;

	private const float ROTATION_CACHE_TOLERANCE = 0.05f;

	private FVectorDouble RootActorLocationOffset;

	private bool IsHeadInfoNameActive;

	private bool HasNameText;

	private bool HasOccupationText;

	private bool IsNameTextActive;

	private bool IsPlayerInfoItemActive;

	public Action? BeforeShowContentCallback;

	private bool IsRootItemActive;

	private bool ForceHideRootItemInner;

	private bool IsHeadItemActive;

	private bool IsTrackEffectActive;

	private bool IsHeadIconActive;

	private bool IsDialogActive;

	private bool IsDialogRedDotActive;

	private bool ForceHideDialogInner;

	private bool? PendingQuestTrackCellActive;

	private UUIText? NameText;

	private UUIText? OccupationText;

	private UUIItem? NameMessageItem;

	private UUITexture? HeadIcon;

	private FVectorDouble CurrentHeadScale = new FVectorDouble(1.0, 1.0, 1.0);

	private double CacheHeadScale;

	private UUIItem? HeadItem;

	private UUIItem? QuestTrackCellItem;

	private UUISprite? PlayerInfoItem;

	private UUIItem? RedDotItem;

	private FVectorDouble CurrentDialogScale = new FVectorDouble(1.0, 1.0, 1.0);

	private double CacheDialogScale;

	private UUIItem? DialogItem;

	private UUIItem? DialogPanel;

	private int TrackedEffect;

	private EHeadIconType? HeadIconType;

	private bool IsQuestTrackCellActive;

	private bool IsPlayingHiddenSequence;

	private BattleUiTweenAnimPlayer? TweenAnimPlayer;

	private static readonly FVector UnitScale = new FVector(1f, 1f, 1f);

	private static readonly FVector DialogStartScale = new FVector(0.9f, 0.9f, 0.9f);

	public bool ForceHideRootItem
	{
		get
		{
			return ForceHideRootItemInner;
		}
		set
		{
			bool flag = ForceHideRootItemInner != value;
			ForceHideRootItemInner = value;
			if (flag)
			{
				SetRootItemState(IsRootItemActive, force: true);
			}
		}
	}

	public bool ForceHideDialog
	{
		get
		{
			return ForceHideDialogInner;
		}
		set
		{
			bool flag = ForceHideDialogInner != value;
			ForceHideDialogInner = value;
			if (flag)
			{
				SetDialogueActive(IsDialogActive, IsDialogRedDotActive, force: true);
			}
		}
	}

	public bool KeepActorOnDestroy { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		InitTweenAnim();
		RootActorRotation = ((AActor)RootActor).K2_GetActorRotation();
		RootActorLocationOffset = new FVectorDouble(0.0, 0.0, 0.0);
		HeadItem = GetItem(6);
		CacheHeadScale = ((USceneComponent)HeadItem).D_K2_GetComponentScale().X;
		DialogItem = GetItem(2);
		CacheDialogScale = ((USceneComponent)DialogItem).D_K2_GetComponentScale().X;
		DialogPanel = DialogItem.GetParentAsUIItem();
		NameText = GetText(0);
		OccupationText = GetText(1);
		IsNameTextActive = ((UUIItem)NameText).bIsUIActive;
		NameMessageItem = GetItem(5);
		HeadIcon = GetTexture(4);
		RedDotItem = GetItem(8);
		QuestTrackCellItem = GetItem(10);
		PlayerInfoItem = GetSprite(11);
		IsHeadIconActive = ((UUIItem)HeadIcon).bIsUIActive;
		IsHeadItemActive = HeadItem.bIsUIActive;
		IsRootItemActive = RootItem.bIsUIActive;
		IsHeadInfoNameActive = NameMessageItem.bIsUIActive;
		IsQuestTrackCellActive = QuestTrackCellItem.bIsUIActive;
		ForceHideDialogInner = false;
		IsDialogActive = false;
		IsDialogRedDotActive = false;
		DialogItem.SetUIActive(false);
		SetPlayerInfoItemState(bState: false);
	}

	private void InitTweenAnim()
	{
		TweenAnimPlayer = new BattleUiTweenAnimPlayer();
		TweenAnimPlayer.InitTweenAnim(12, GetItem(12));
		TweenAnimPlayer.InitTweenAnim(13, GetItem(13));
		TweenAnimPlayer.InitTweenAnim(14, GetItem(14));
		TweenAnimPlayer.InitTweenAnim(17, GetItem(17));
		TweenAnimPlayer.InitTweenAnim(18, GetItem(18));
		TweenAnimPlayer.InitTweenAnim(15, GetItem(15));
		TweenAnimPlayer.InitTweenAnim(16, GetItem(16));
		TweenAnimPlayer.RegisterOnComplete(14, () =>
		{
			DialogItem.SetUIActive(false);
		});
		TweenAnimPlayer.RegisterOnComplete(18, () =>
		{
			if (IsPlayingHiddenSequence)
			{
				IsPlayingHiddenSequence = false;
				HeadItem.SetUIActive(false);
				if (PendingQuestTrackCellActive.HasValue)
				{
					SetQuestTrackCellState(PendingQuestTrackCellActive.Value);
					PendingQuestTrackCellActive = null;
				}
			}
		});
	}

	protected override void OnBeforeShow()
	{
		PrepareToShowContent(rootWillShow: true);
	}

	private void PrepareToShowContent(bool rootWillShow = false)
	{
		if (!IsRootItemActive || ForceHideRootItem || UiLayer.Instance.IsForceHideUi())
		{
			return;
		}
		if (!rootWillShow)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem == null || !rootItem.IsUIActiveInHierarchy())
			{
				return;
			}
		}
		BeforeShowContentCallback?.Invoke();
	}

	public bool HasVisibleContent()
	{
		if (!IsRootItemActive || ForceHideRootItem || UiLayer.Instance.IsForceHideUi() || RootItem == null || !RootItem.IsUIActiveInHierarchy())
		{
			return false;
		}
		if (!ForceHideDialog)
		{
			UUIItem? dialogItem = DialogItem;
			if (dialogItem != null && dialogItem.IsUIActiveInHierarchy())
			{
				return true;
			}
		}
		if (IsHeadIconActive)
		{
			UUITexture? headIcon = HeadIcon;
			if (headIcon != null && ((UUIItem)headIcon).IsUIActiveInHierarchy())
			{
				goto IL_0089;
			}
		}
		if (IsPlayerInfoItemActive)
		{
			UUISprite? playerInfoItem = PlayerInfoItem;
			if (playerInfoItem != null && ((UUIItem)playerInfoItem).IsUIActiveInHierarchy())
			{
				goto IL_0089;
			}
		}
		if (HasNameText && IsNameTextActive)
		{
			UUIText? nameText = NameText;
			if (nameText != null && ((UUIItem)nameText).IsUIActiveInHierarchy())
			{
				return true;
			}
		}
		if (HasOccupationText)
		{
			UUIText? occupationText = OccupationText;
			if (occupationText == null)
			{
				return false;
			}
			return ((UUIItem)occupationText).IsUIActiveInHierarchy();
		}
		return false;
		IL_0089:
		return true;
	}

	public void SetNpcName(string? name)
	{
		bool flag = !StringUtils.IsEmpty(name);
		if (flag && (!HasNameText || !IsNameTextActive))
		{
			PrepareToShowContent();
		}
		HasNameText = flag;
		IsNameTextActive = flag;
		UUIText text = GetText(0);
		if (!flag)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		text.SetText(name, true);
	}

	public void InitItemLocation(FVectorDouble location, double offsetZ)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		RootActorLocationOffset = location;
		FVectorDouble rootActorLocationOffset = RootActorLocationOffset;
		rootActorLocationOffset.Z = location.Z + offsetZ;
		((AActor)RootActor).D_K2_SetActorLocation(rootActorLocationOffset, false, ref WorldGlobal.SweepHitResult, false);
	}

	public void UpdateRotation(float yaw, float pitch, bool canUseCache = false)
	{
		float num = pitch - 90f;
		float num2 = yaw + 90f;
		if (!canUseCache || !IsRotationCacheValid || !(Math.Abs(RootActorRotation.Roll - num) < 0.05f) || !(Math.Abs(RootActorRotation.Yaw - num2) < 0.05f))
		{
			RootActorRotation.Roll = num;
			RootActorRotation.Pitch = 0f;
			RootActorRotation.Yaw = num2;
			RootItem.SetUIWorldRotation(ref RootActorRotation);
			IsRotationCacheValid = canUseCache;
		}
	}

	public void InvalidateRotationCache()
	{
		IsRotationCacheValid = false;
	}

	public void SetDialogueActive(bool bActive, bool redDot = false, bool force = false)
	{
		if (ForceHideDialog)
		{
			if (DialogItem.bIsUIActive)
			{
				DialogItem.SetUIActive(false);
			}
			IsDialogActive = bActive;
		}
		else
		{
			if (bActive == IsDialogActive && !force)
			{
				return;
			}
			if (bActive)
			{
				PrepareToShowContent();
			}
			IsDialogActive = bActive;
			if (bActive)
			{
				TweenAnimPlayer.StopTweenAnim(14);
				UUIItem? dialogPanel = DialogPanel;
				if (dialogPanel != null)
				{
					dialogPanel.SetAlpha(0f);
				}
				UUIItem? dialogPanel2 = DialogPanel;
				if (dialogPanel2 != null)
				{
					dialogPanel2.SetUIRelativeScale3D(ref DialogStartScale);
				}
				DialogItem.SetUIActive(true);
				TweenAnimPlayer.PlayTweenAnim(13);
				RedDotItem.SetUIActive(redDot);
				IsDialogRedDotActive = redDot;
			}
			else
			{
				TweenAnimPlayer.StopTweenAnim(13);
				TweenAnimPlayer.PlayTweenAnim(14);
			}
		}
	}

	public bool GetDialogueActive()
	{
		return IsDialogActive;
	}

	public void SetDialogueText(string text)
	{
		GetText(3).SetText(text, true);
	}

	public void SetHeadItemState(bool bState)
	{
		if (IsHeadItemActive == bState)
		{
			return;
		}
		if (bState)
		{
			PrepareToShowContent();
		}
		IsHeadItemActive = bState;
		if (bState)
		{
			HeadItem.SetUIActive(true);
			if (IsPlayingHiddenSequence)
			{
				TweenAnimPlayer.StopAll();
				IsPlayingHiddenSequence = false;
			}
			TweenAnimPlayer.PlayTweenAnim(17);
			if (IsHeadIconActive)
			{
				if (HeadIconType == EHeadIconType.Function)
				{
					TweenAnimPlayer.PlayTweenAnim(12);
				}
				else if (HeadIconType == EHeadIconType.Quest)
				{
					TweenAnimPlayer.PlayTweenAnim(15);
				}
			}
		}
		else
		{
			TweenAnimPlayer.PlayTweenAnim(18);
			TweenAnimPlayer.PlayTweenAnim(16);
			IsPlayingHiddenSequence = true;
		}
	}

	public bool GetHeadItemState()
	{
		return IsHeadItemActive;
	}

	public bool GetHeadIconActive()
	{
		return IsHeadIconActive;
	}

	public void SetQuestTrackCellState(bool bState)
	{
		if (IsQuestTrackCellActive != bState)
		{
			if (TweenAnimPlayer != null && TweenAnimPlayer.CheckIsPlaying(18))
			{
				PendingQuestTrackCellActive = bState;
				return;
			}
			IsQuestTrackCellActive = bState;
			QuestTrackCellItem.SetUIActive(bState);
		}
	}

	public void SetPlayerInfoItemState(bool bState)
	{
		if (bState && !IsPlayerInfoItemActive)
		{
			PrepareToShowContent();
		}
		IsPlayerInfoItemActive = bState;
		((UUIItem)PlayerInfoItem).SetUIActive(bState);
	}

	public void SetNameTextItemState(bool bState)
	{
		if (bState && !IsNameTextActive)
		{
			PrepareToShowContent();
		}
		IsNameTextActive = bState;
		((UUIItem)NameText).SetUIActive(bState);
	}

	public void SetRootItemState(bool bState, bool force = false)
	{
		if (ForceHideRootItem)
		{
			if (RootItem.bIsUIActive)
			{
				SetActive(visibility: false);
			}
			IsRootItemActive = bState;
		}
		else if (IsRootItemActive != bState || force)
		{
			IsRootItemActive = bState;
			SetActive(bState && !UiLayer.Instance.IsForceHideUi());
		}
	}

	public bool GetRootItemState()
	{
		return IsRootItemActive;
	}

	public void SetGlobalVisibility(bool visible)
	{
		bool flag = visible && IsRootItemActive && !ForceHideRootItem && !UiLayer.Instance.IsForceHideUi();
		if (flag)
		{
			PrepareToShowContent(rootWillShow: true);
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(flag);
		}
	}

	public void SetTrackEffectState(bool bState)
	{
		if (IsTrackEffectActive != bState)
		{
			IsTrackEffectActive = bState;
			EffectSystem.Instance.SetEffectHidden(TrackedEffect, bState, "NpcIconComponentView");
		}
	}

	public void SetHeadInfoNameState(bool bState)
	{
		if (IsHeadInfoNameActive != bState)
		{
			if (bState)
			{
				PrepareToShowContent();
			}
			IsHeadInfoNameActive = bState;
			NameMessageItem.SetUIActive(bState);
			DialogItem.SetUIActive(bState && IsDialogActive);
		}
	}

	public bool GetHeadInfoNameState()
	{
		return IsHeadInfoNameActive;
	}

	public void SetNpcQuestIconState(bool bState)
	{
		SetHeadIconState(bState);
	}

	public void SetNpcSecondName(string? name)
	{
		bool flag = !string.IsNullOrEmpty(name);
		if (flag && !HasOccupationText)
		{
			PrepareToShowContent();
		}
		HasOccupationText = flag;
		UUIText occupationText = OccupationText;
		if (flag)
		{
			((UUIItem)occupationText).SetUIActive(true);
			occupationText.ShowTextNew(name);
		}
		else
		{
			((UUIItem)occupationText).SetUIActive(false);
		}
	}

	public void SetFunctionIcon(string? path, Action<bool>? doneCallback = null)
	{
		if (!string.IsNullOrEmpty(path))
		{
			SetHeadIconState(state: true);
			SetTextureByPath(path, HeadIcon, null, doneCallback);
			HeadIconType = EHeadIconType.Function;
		}
		else
		{
			SetHeadIconState(state: false);
		}
	}

	public void SetNpcQuestIcon(string? path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			SetTextureByPath(path, HeadIcon);
			SetHeadIconState(state: true);
			HeadIconType = EHeadIconType.Quest;
		}
		else
		{
			SetHeadIconState(state: false);
		}
	}

	public void SetPlayerInfoIcon(string? path, Action<bool>? callback)
	{
		if (!string.IsNullOrEmpty(path) && PlayerInfoItem != null)
		{
			SetSpriteByPath(path, PlayerInfoItem, setSize: true, null, callback);
		}
	}

	public void SnapSizeFromTexture()
	{
		UUITexture? headIcon = HeadIcon;
		if (headIcon != null)
		{
			((UUITextureBase)headIcon).SetSizeFromTexture();
		}
	}

	public void SetHeadWorldScale3D(float scale, bool force = false)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if ((IsHeadItemActive || force) && (force || !MathUtils.Instance.IsNearlyEqual(CacheHeadScale, (double)scale, (double?)0.01)))
		{
			CacheHeadScale = scale;
			CurrentHeadScale.X = scale;
			CurrentHeadScale.Y = scale;
			CurrentHeadScale.Z = scale;
			((USceneComponent)HeadItem).D_SetWorldScale3D(CurrentHeadScale);
		}
	}

	public void SetDialogWorldScale3D(float scale)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (CacheDialogScale != (double)scale)
		{
			CacheDialogScale = scale;
			CurrentDialogScale.X = scale;
			CurrentDialogScale.Y = scale;
			CurrentDialogScale.Z = scale;
			((USceneComponent)DialogItem).D_SetWorldScale3D(CurrentDialogScale);
		}
	}

	private void SetHeadIconState(bool state)
	{
		if (state != IsHeadIconActive)
		{
			if (state)
			{
				PrepareToShowContent();
			}
			IsHeadIconActive = state;
			((UUIItem)HeadIcon).SetUIActive(state);
		}
	}

	protected override void OnBeforeDestroy()
	{
		BeforeShowContentCallback = null;
		if (EffectSystem.Instance.IsValid(TrackedEffect))
		{
			EffectSystem.Instance.StopEffectById(TrackedEffect, "[NpcIconComponentView.OnBeforeDestroy]", immediately: true);
			TrackedEffect = 0;
		}
		if (KeepActorOnDestroy)
		{
			ResetForReuse();
		}
		TweenAnimPlayer?.Clear();
	}

	protected override bool DestroyOverride()
	{
		return KeepActorOnDestroy;
	}

	private void ResetForReuse()
	{
		if (TweenAnimPlayer != null)
		{
			if (TweenAnimPlayer.CheckIsPlaying(12))
			{
				TweenAnimPlayer.ForceCompleteTweenAnim(12);
			}
			TweenAnimPlayer.StopAll();
		}
		ResetAnimatedItem(NameMessageItem);
		UUITexture? headIcon = HeadIcon;
		ResetAnimatedItem((headIcon != null) ? ((UUIItem)headIcon).GetParentAsUIItem() : null);
		ResetAnimatedItem(DialogPanel);
		UUIItem? headItem = HeadItem;
		if (headItem != null)
		{
			headItem.SetUIRelativeScale3D(ref UnitScale);
		}
		UUIItem? dialogItem = DialogItem;
		if (dialogItem != null)
		{
			dialogItem.SetUIRelativeScale3D(ref UnitScale);
		}
		UUIText? text = GetText(3);
		StopOwnPlayTween((UUIItem?)(object)text);
		if (text != null)
		{
			text.SetText(string.Empty, true);
		}
		if (text != null)
		{
			((UUIItem)text).SetAlpha(1f);
		}
		UUIText? nameText = NameText;
		if (nameText != null)
		{
			nameText.SetText(string.Empty, true);
		}
		UUIText? occupationText = OccupationText;
		if (occupationText != null)
		{
			occupationText.SetText(string.Empty, true);
		}
		UUIText? nameText2 = NameText;
		if (nameText2 != null)
		{
			((UUIItem)nameText2).SetUIActive(true);
		}
		UUIText? occupationText2 = OccupationText;
		if (occupationText2 != null)
		{
			((UUIItem)occupationText2).SetUIActive(false);
		}
		UUIItem? nameMessageItem = NameMessageItem;
		if (nameMessageItem != null)
		{
			nameMessageItem.SetUIActive(true);
		}
		UUITexture? headIcon2 = HeadIcon;
		if (headIcon2 != null)
		{
			((UUIItem)headIcon2).SetUIActive(true);
		}
		UUIItem? headItem2 = HeadItem;
		if (headItem2 != null)
		{
			headItem2.SetUIActive(true);
		}
		UUIItem? dialogItem2 = DialogItem;
		if (dialogItem2 != null)
		{
			dialogItem2.SetUIActive(false);
		}
		UUIItem? redDotItem = RedDotItem;
		if (redDotItem != null)
		{
			redDotItem.SetUIActive(false);
		}
		UUIItem? questTrackCellItem = QuestTrackCellItem;
		if (questTrackCellItem != null)
		{
			questTrackCellItem.SetUIActive(true);
		}
		UUISprite? playerInfoItem = PlayerInfoItem;
		if (playerInfoItem != null)
		{
			((UUIItem)playerInfoItem).SetUIActive(false);
		}
	}

	private static void StopOwnPlayTween(UUIItem? item)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		if (val == null)
		{
			return;
		}
		TArray<UActorComponent> val2 = val.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val2.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val3 = val2.Get(i);
			UActorComponent obj = ((val3 is ULGUIPlayTweenComponent) ? val3 : null);
			if (obj != null)
			{
				((ULGUIPlayTweenComponent)obj).Stop();
			}
		}
	}

	private static void ResetAnimatedItem(UUIItem? item)
	{
		if (item != null)
		{
			item.SetAlpha(1f);
			item.SetUIRelativeScale3D(ref UnitScale);
		}
	}

	public NpcIconComponentView()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
	}

	static NpcIconComponentView()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
	}
}

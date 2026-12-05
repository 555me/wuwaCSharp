using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleFavorContentItem : GridProxyAbstract<RoleFavorContentDataBase>
{
	private enum ERoleFavorContentItemDefine
	{
		LockItem,
		PlayVoiceItem,
		StopVoiceItem,
		TitleText,
		Toggle,
		RedDot,
		Button
	}

	public RoleFavorContentDataBase? ContentData;

	private UUIExtendToggle? Toggle;

	private UUIButtonComponent? Button;

	private TRoleFavorContentItemToggleFunction? ToggleFunction;

	private TRoleFavorContentItemButtonFunction? ButtonFunction;

	private EFavorPlayerStatus CurPlayerStatus = EFavorPlayerStatus.Stop;

	private EFavorItemStatus? FavorItemStatus;

	public FOnAkPostEventCallback CloseAudioDelegate;

	public Action<UAnimMontage?, bool>? OnMontageCompleted;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action<EToggleState>(OnToggleClick)),
			(6, new Action(OnButtonClick))
		};
	}

	protected override void OnStart()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Toggle = GetExtendToggle(4);
		Button = GetButton(6);
		UUIButtonComponent? button = Button;
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
	}

	public override void Refresh(RoleFavorContentDataBase data, bool isSelected, int gridIndex)
	{
		ContentData = data;
		GridIndex = gridIndex;
		DisplayIndex = gridIndex;
		RefreshContentItem();
	}

	public void RefreshContentItem()
	{
		switch (ContentData.FavorContentType)
		{
		case EFavorContentType.Action:
			InitActionInfo();
			if (Toggle != null)
			{
				Toggle.bToggleOnSelect = false;
			}
			break;
		case EFavorContentType.ExperienceFile:
		case EFavorContentType.ExperienceStory:
			InitExperienceInfo();
			break;
		case EFavorContentType.Voice:
			InitVoiceInfo();
			if (Toggle != null)
			{
				Toggle.bToggleOnSelect = false;
			}
			break;
		case EFavorContentType.PreciousItem:
			InitPreciousItem();
			break;
		}
	}

	public void BindToggleFunction(TRoleFavorContentItemToggleFunction toggleFunction)
	{
		ToggleFunction = toggleFunction;
	}

	public void BindButtonFunction(TRoleFavorContentItemButtonFunction buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (ToggleFunction != null)
		{
			bool flag = (int)state == 1;
			UUIButtonComponent? button = Button;
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
			}
			ToggleFunction(flag, ContentData, this);
		}
	}

	private void OnButtonClick()
	{
		if (ButtonFunction != null)
		{
			ButtonFunction(ContentData, this);
		}
	}

	private void InitRoleBaseInfo()
	{
		LguiUtil.Instance.SetLocalText(GetText(3), "FavorBaseInfo");
		SetLockItemActive(active: false);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		FavorItemStatus = EFavorItemStatus.ItemUnLocked;
	}

	private void InitRolePowerFile()
	{
		LguiUtil.Instance.SetLocalText(GetText(3), "FavorPowerFile");
		SetLockItemActive(active: false);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		FavorItemStatus = EFavorItemStatus.ItemUnLocked;
	}

	private void InitExperienceInfo()
	{
		if (!(ContentData is RoleFavorRoleInfoContentData { FavorExperienceSubType: var favorExperienceSubType }))
		{
			InitRoleExperience();
			return;
		}
		switch (favorExperienceSubType)
		{
		case EFavorExperienceSubType.RoleBaseInfo:
			InitRoleBaseInfo();
			break;
		case EFavorExperienceSubType.RolePowerFile:
			InitRolePowerFile();
			break;
		default:
			InitRoleExperience();
			break;
		}
	}

	private void InitRoleExperience()
	{
		if (ContentData is RoleFavorStoryContentData roleFavorStoryContentData)
		{
			InitLockState();
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText(roleFavorStoryContentData.Title, true);
			}
			RefreshRedDot();
		}
	}

	private void InitActionInfo()
	{
		if (ContentData is RoleFavorActionContentData roleFavorActionContentData)
		{
			InitLockState();
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText(roleFavorActionContentData.Title, true);
			}
			if (FavorItemStatus == EFavorItemStatus.ItemUnLocked)
			{
				SetPlayerState(EFavorPlayerStatus.Stop);
			}
			InitMontageCompletedFunction();
			RefreshRedDot();
		}
	}

	private void InitVoiceInfo()
	{
		if (ContentData is RoleFavorVoiceContentData roleFavorVoiceContentData)
		{
			InitLockState();
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText(roleFavorVoiceContentData.Title, true);
			}
			if (FavorItemStatus != EFavorItemStatus.ItemLocked)
			{
				SetPlayerState(EFavorPlayerStatus.Stop);
			}
			InitAudioCompletedFunction();
			RefreshRedDot();
		}
	}

	private void InitPreciousItem()
	{
		if (ContentData is RoleFavorPreciousItemContentData roleFavorPreciousItemContentData)
		{
			InitLockState();
			UUIText text = GetText(3);
			if (text != null)
			{
				text.SetText(roleFavorPreciousItemContentData.Title, true);
			}
			if (FavorItemStatus != EFavorItemStatus.ItemUnLocked)
			{
				LguiUtil.Instance.SetLocalText(text, "Unknown");
			}
			RefreshRedDot();
		}
	}

	private void InitMontageCompletedFunction()
	{
		if (OnMontageCompleted != null)
		{
			return;
		}
		OnMontageCompleted = (UAnimMontage? montage, bool bInterrupted) =>
		{
			if (!bInterrupted)
			{
				EndPlay();
			}
		};
	}

	private void InitAudioCompletedFunction()
	{
		if (CloseAudioDelegate == null)
		{
			CloseAudioDelegate = DelegateUtils.ToManualReleaseDelegate<FOnAkPostEventCallback>((Delegate)new Action<EAkCallbackType, UAkCallbackInfo>(EndPlayDelegate));
		}
	}

	protected override void OnBeforeDestroy()
	{
		ContentData = null;
		Toggle = null;
		Button = null;
		ToggleFunction = null;
		ButtonFunction = null;
		CurPlayerStatus = EFavorPlayerStatus.Stop;
		FavorItemStatus = EFavorItemStatus.ItemLocked;
		if (CloseAudioDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EAkCallbackType, UAkCallbackInfo>(EndPlayDelegate));
			CloseAudioDelegate = null;
		}
		if (OnMontageCompleted != null)
		{
			OnMontageCompleted = null;
		}
	}

	private void InitLockState()
	{
		EFavorContentType favorContentType = ContentData.FavorContentType;
		int configId = ContentData.ConfigId;
		if (favorContentType == EFavorContentType.Action)
		{
			RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(ContentData.RoleId);
			if (roleInstanceById != null)
			{
				MotionModel.EMotionState roleMotionState = MotionModel.Instance.GetRoleMotionState(roleInstanceById.GetRoleId(), configId);
				FavorItemStatus = (EFavorItemStatus)roleMotionState;
				SetLockItemActive(FavorItemStatus != EFavorItemStatus.ItemUnLocked);
			}
		}
		else
		{
			RoleInstance roleInstanceById2 = RoleModel.Instance.GetRoleInstanceById(ContentData.RoleId);
			if (roleInstanceById2 != null)
			{
				EFavorItemStatus favorItemState = roleInstanceById2.GetFavorData().GetFavorItemState(configId, favorContentType);
				SetLockItemActive(favorItemState == EFavorItemStatus.ItemLocked);
				FavorItemStatus = favorItemState;
			}
		}
	}

	public void SetLockItemActive(bool active)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(active);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
	}

	private void SetPlayerState(EFavorPlayerStatus playerStatus)
	{
		if (ContentData == null)
		{
			return;
		}
		EFavorContentType favorContentType = ContentData.FavorContentType;
		if ((favorContentType == EFavorContentType.Action || favorContentType == EFavorContentType.Voice) && FavorItemStatus != EFavorItemStatus.ItemLocked)
		{
			CurPlayerStatus = playerStatus;
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(playerStatus == EFavorPlayerStatus.Play);
			}
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(playerStatus == EFavorPlayerStatus.Stop);
			}
		}
	}

	public EFavorPlayerStatus GetCurVoiceState()
	{
		return CurPlayerStatus;
	}

	public void EndPlayDelegate(EAkCallbackType type, UAkCallbackInfo? info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type == 0)
		{
			EndPlay();
		}
	}

	public void EndPlay()
	{
		SetPlayerState(EFavorPlayerStatus.Stop);
	}

	public void StartPlay()
	{
		SetPlayerState(EFavorPlayerStatus.Play);
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (Toggle != null)
		{
			Toggle.SetToggleState(state, false, false, false);
		}
	}

	public void SetButtonActive(bool active)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (Button != null)
		{
			((ULGUIBehaviour)Button).RootUIComp.Get().SetUIActive(active);
		}
	}

	private void RefreshRedDot()
	{
		EFavorItemStatus eFavorItemStatus = EFavorItemStatus.ItemLocked;
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(ContentData.RoleId);
		if (roleInstanceById != null)
		{
			RoleFavorData favorData = roleInstanceById.GetFavorData();
			eFavorItemStatus = ((ContentData.FavorContentType != EFavorContentType.Action) ? favorData.GetFavorItemState(ContentData.ConfigId, ContentData.FavorContentType) : ((EFavorItemStatus)MotionModel.Instance.GetRoleMotionState(roleInstanceById.GetRoleId(), ContentData.ConfigId)));
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(eFavorItemStatus == EFavorItemStatus.ItemCanUnLock);
			}
		}
	}
}

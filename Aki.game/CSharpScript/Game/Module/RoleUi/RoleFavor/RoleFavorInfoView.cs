using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.UiComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleFavor;

public class RoleFavorInfoView(UiViewInfo info) : UiViewBase(info)
{
	private enum ERoleFavorInfoViewDefine
	{
		CloseButton,
		ClassifyVerticalLayout,
		ClassifyIcon,
		ClassifyText,
		NameText,
		LockItem,
		DescItem,
		BaseInfoItem,
		PowerInfoItem,
		PreciousItem,
		DragItem,
		CVNameText,
		CVPanel,
		MaskPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleFavorInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleFavorInfoView roleFavorInfoView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_021d;
					}
					RoleFavorInfoViewParams roleFavorInfoViewParams = roleFavorInfoView.OpenParam as RoleFavorInfoViewParams;
					roleFavorInfoView.RoleId = roleFavorInfoViewParams.RoleId;
					roleFavorInfoView.FavorTabType = roleFavorInfoViewParams.FavorTabType;
					UiSceneUtils.SetSceneFloorReflection(isShow: true, isForce: true);
					List<UniTask> list = new List<UniTask>();
					roleFavorInfoView.RoleFavorLockComponent = new RoleFavorLockComponent();
					list.Add(roleFavorInfoView.RoleFavorLockComponent.CreateByActorAsync(((UActorComponent)roleFavorInfoView.GetItem(5)).GetOwner()));
					roleFavorInfoView.RoleFavorDescComponent = new RoleFavorDescComponent();
					list.Add(roleFavorInfoView.RoleFavorDescComponent.CreateByActorAsync(((UActorComponent)roleFavorInfoView.GetItem(6)).GetOwner()));
					roleFavorInfoView.RoleFavorBaseInfoComponent = new RoleFavorBaseInfoComponent();
					list.Add(roleFavorInfoView.RoleFavorBaseInfoComponent.CreateByActorAsync(((UActorComponent)roleFavorInfoView.GetItem(7)).GetOwner()));
					roleFavorInfoView.RoleFavorPowerInfoComponent = new RoleFavorPowerInfoComponent();
					list.Add(roleFavorInfoView.RoleFavorPowerInfoComponent.CreateByActorAsync(((UActorComponent)roleFavorInfoView.GetItem(8)).GetOwner()));
					roleFavorInfoView.RoleFavorPreciousItemComponent = new RoleFavorPreciousItemComponent();
					list.Add(roleFavorInfoView.RoleFavorPreciousItemComponent.CreateByActorAsync(((UActorComponent)roleFavorInfoView.GetItem(9)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				roleFavorInfoView.ClearVerticalLayout();
				roleFavorInfoView.ClassifyVerticalLayout = new GenericLayout<RoleFavorClassifyItem, RoleFavorClassifyDataBase>((UUILayoutBase)(object)roleFavorInfoView.GetVerticalLayout(1), roleFavorInfoView.CreateClassifyItem);
				roleFavorInfoView.InitClassifyItemDataList();
				val2 = roleFavorInfoView.ClassifyVerticalLayout.RefreshByDataAsync(roleFavorInfoView.ClassifyDataList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
					return;
				}
				goto IL_021d;
				IL_021d:
				val.GetResult();
				roleFavorInfoView.InitRoleFavorContentItemList();
				if (roleFavorInfoView.ClassifyDataList.Count > 0)
				{
					roleFavorInfoView.SelectedContentData = roleFavorInfoView.ClassifyDataList[0].GetContentDataByIndex(0);
				}
				else
				{
					Log.Instance.Error((ELogModule)65, (ELogAuthor)79, "好感度分类数据列表为空!", new ReadOnlySpan<(string, object)>(("角色Id", (object)roleFavorInfoView.RoleId)));
				}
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

	private GenericLayout<RoleFavorClassifyItem, RoleFavorClassifyDataBase>? ClassifyVerticalLayout;

	private List<RoleFavorClassifyDataBase> ClassifyDataList = new List<RoleFavorClassifyDataBase>();

	private readonly List<RoleFavorContentItem> RoleFavorContentItemList = new List<RoleFavorContentItem>();

	private RoleFavorContentDataBase? SelectedContentData;

	private RoleFavorContentItem? CurSelectedRoleFavorContentItem;

	private RoleFavorContentItem? LastSelectedRoleFavorContentItem;

	private string? VoicePath;

	private readonly int PlayFlag = 1;

	private RoleFavorDescComponent? RoleFavorDescComponent;

	private RoleFavorBaseInfoComponent? RoleFavorBaseInfoComponent;

	private RoleFavorPowerInfoComponent? RoleFavorPowerInfoComponent;

	private RoleFavorPreciousItemComponent? RoleFavorPreciousItemComponent;

	private RoleFavorLockComponent? RoleFavorLockComponent;

	private readonly PlayResult FavorInfoAudioResult = new PlayResult();

	private int RoleId;

	private EFavorTabType FavorTabType;

	private Dictionary<EFavorContentType, IContentHandler>? ContentHandlersMap;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIDraggableComponent)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickClose)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		GetItem(13).SetUIActive(true);
		if (SelectedContentData != null && SelectedContentData.FavorContentType == EFavorContentType.PreciousItem)
		{
			UiSceneManager.Instance.HideRoleSystemRoleActor();
		}
		RefreshView();
	}

	protected override void OnAfterHide()
	{
		if (SelectedContentData != null && SelectedContentData.FavorContentType == EFavorContentType.PreciousItem)
		{
			UiSceneManager.Instance.ShowRoleSystemRoleActor();
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (RoleFavorDescComponent != null)
		{
			RoleFavorDescComponent.Destroy();
			RoleFavorDescComponent = null;
		}
		if (RoleFavorBaseInfoComponent != null)
		{
			RoleFavorBaseInfoComponent.Destroy();
			RoleFavorBaseInfoComponent = null;
		}
		if (RoleFavorPowerInfoComponent != null)
		{
			RoleFavorPowerInfoComponent.Destroy();
			RoleFavorPowerInfoComponent = null;
		}
		if (RoleFavorPreciousItemComponent != null)
		{
			RoleFavorPreciousItemComponent.Destroy();
			RoleFavorPreciousItemComponent = null;
		}
		if (RoleFavorLockComponent != null)
		{
			RoleFavorLockComponent.Destroy();
			RoleFavorLockComponent = null;
		}
		ClearVerticalLayout();
		ClassifyDataList.Clear();
		SelectedContentData = null;
		AudioController.Instance.StopEvent(FavorInfoAudioResult, true, (int?)null);
	}

	private void RefreshView()
	{
		UpdateClassifyTitle();
		HideAllItem();
		if (SelectedContentData != null)
		{
			ShowItemByData(SelectedContentData);
		}
		else
		{
			ShowDefaultItem();
		}
	}

	private List<RoleFavorActionClassifyData> GetActionDataList()
	{
		List<RoleFavorActionClassifyData> list = new List<RoleFavorActionClassifyData>();
		int roleId = RoleModel.Instance.GetRoleInstanceById(RoleId).GetRoleId();
		IReadOnlyList<Motion> roleMotionByType = MotionConfig.Instance.GetRoleMotionByType(roleId, 1);
		IReadOnlyList<Motion> roleMotionByType2 = MotionConfig.Instance.GetRoleMotionByType(roleId, 2);
		if (roleMotionByType != null && roleMotionByType.Count > 0)
		{
			RoleFavorActionClassifyData item = ClassifyDataFactory.CreateClassifyData("FavorIdleAction", EFavorTabType.Action, roleId, EFavorActionType.IdleAction);
			list.Add(item);
		}
		if (roleMotionByType2 != null && roleMotionByType2.Count > 0)
		{
			RoleFavorActionClassifyData item2 = ClassifyDataFactory.CreateClassifyData("FavorFightAction", EFavorTabType.Action, roleId, EFavorActionType.FightAction);
			list.Add(item2);
		}
		return list;
	}

	private List<RoleFavorExperienceClassifyData> GetExperienceDataList()
	{
		List<RoleFavorExperienceClassifyData> list = new List<RoleFavorExperienceClassifyData>();
		int roleId = RoleModel.Instance.GetRoleInstanceById(RoleId).GetRoleId();
		RoleFavorExperienceClassifyData item = ClassifyDataFactory.CreateClassifyData("FavorRoleInfo", EFavorTabType.Experience, roleId, EFavorExperienceType.File);
		RoleFavorExperienceClassifyData item2 = ClassifyDataFactory.CreateClassifyData("FavorRoleStory", EFavorTabType.Experience, roleId, EFavorExperienceType.Story);
		list.Add(item);
		list.Add(item2);
		return list;
	}

	private List<RoleFavorPreciousItemClassifyData> GetPreciousItemDataList()
	{
		List<RoleFavorPreciousItemClassifyData> list = new List<RoleFavorPreciousItemClassifyData>();
		int roleId = RoleModel.Instance.GetRoleInstanceById(RoleId).GetRoleId();
		RoleFavorPreciousItemClassifyData item = ClassifyDataFactory.CreateClassifyData("FavorPreciousItem", EFavorTabType.PreciousItem, roleId);
		list.Add(item);
		return list;
	}

	private List<RoleFavorVoiceClassifyData> GetVoiceDataList()
	{
		List<RoleFavorVoiceClassifyData> list = new List<RoleFavorVoiceClassifyData>();
		int roleId = RoleModel.Instance.GetRoleInstanceById(RoleId).GetRoleId();
		IReadOnlyList<FavorWord> favorWordConfig = RoleFavorConfig.Instance.GetFavorWordConfig(roleId, 1);
		IReadOnlyList<FavorWord> favorWordConfig2 = RoleFavorConfig.Instance.GetFavorWordConfig(roleId, 2);
		if (favorWordConfig != null && favorWordConfig.Count > 0)
		{
			RoleFavorVoiceClassifyData item = ClassifyDataFactory.CreateClassifyData("FavorNatureVoice", EFavorTabType.Voice, roleId, EFavorVoiceType.FavorNatureVoice);
			list.Add(item);
		}
		if (favorWordConfig2 != null && favorWordConfig2.Count > 0)
		{
			RoleFavorVoiceClassifyData item2 = ClassifyDataFactory.CreateClassifyData("FavorFightVoice", EFavorTabType.Voice, roleId, EFavorVoiceType.FavorFightVoice);
			list.Add(item2);
		}
		return list;
	}

	protected EFavorItemStatus GetItemState(RoleFavorContentDataBase contentItemData)
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		RoleFavorData favorData = roleInstanceById.GetFavorData();
		EFavorItemStatus eFavorItemStatus = EFavorItemStatus.ItemLocked;
		if (contentItemData.FavorContentType == EFavorContentType.Action)
		{
			return (EFavorItemStatus)MotionModel.Instance.GetRoleMotionState(roleInstanceById.GetRoleId(), contentItemData.ConfigId);
		}
		return favorData.GetFavorItemState(contentItemData.ConfigId, contentItemData.FavorContentType);
	}

	private void UpdateClassifyTitle()
	{
		string textTableId = null;
		UUIText text = GetText(3);
		switch (SelectedContentData.FavorContentType)
		{
		case EFavorContentType.Action:
			textTableId = "FavorAction";
			break;
		case EFavorContentType.ExperienceFile:
		case EFavorContentType.ExperienceStory:
			textTableId = "FavorExperience";
			break;
		case EFavorContentType.PreciousItem:
			textTableId = "FavorPreciousItem";
			break;
		case EFavorContentType.Voice:
			textTableId = "FavorVoice";
			break;
		}
		LguiUtil.Instance.SetLocalText(text, textTableId);
	}

	private void UpdateCvPanel(bool isShow)
	{
		if (!isShow)
		{
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		string curLanguageCvName = RoleFavorUtil.GetCurLanguageCvName(RoleId);
		UUIText text = GetText(11);
		UUIItem item2 = GetItem(12);
		if (curLanguageCvName == "")
		{
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(text, curLanguageCvName);
	}

	protected void ShowDefaultItem()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int roleId = RoleModel.Instance.GetRoleInstanceById(RoleId).GetRoleId();
		Nullable favorRoleInfoConfig = RoleFavorConfig.Instance.GetFavorRoleInfoConfig(roleId);
		EFavorExperienceSubType favorExperienceSubType = EFavorExperienceSubType.RoleBaseInfo;
		RoleFavorRoleInfoContentData contentItemData = new RoleFavorRoleInfoContentData(RoleId, favorExperienceSubType, favorRoleInfoConfig.Value);
		ShowItemByData(contentItemData);
	}

	protected void ShowItemByData(RoleFavorContentDataBase contentItemData)
	{
		HideAllItem();
		EFavorItemStatus itemState = GetItemState(contentItemData);
		IContentHandler value;
		if (contentItemData.FavorContentType != EFavorContentType.ExperienceFile && itemState != EFavorItemStatus.ItemUnLocked)
		{
			HandleLockItemData();
		}
		else if (GetContentHandlersMap().TryGetValue(contentItemData.FavorContentType, out value))
		{
			value.ShowItem(contentItemData);
		}
	}

	protected void HandleLockItemData()
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		int configId = SelectedContentData.ConfigId;
		EFavorContentType favorContentType = SelectedContentData.FavorContentType;
		Nullable val = null;
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		RoleFavorData favorData = roleInstanceById.GetFavorData();
		switch (favorContentType)
		{
		case EFavorContentType.Action:
			if (LastSelectedRoleFavorContentItem != null)
			{
				ClearRoleMontage(LastSelectedRoleFavorContentItem);
			}
			switch ((EFavorItemStatus)MotionModel.Instance.GetRoleMotionState(roleInstanceById.GetRoleId(), configId))
			{
			case EFavorItemStatus.ItemCanUnLock:
				MotionController.Instance.RequestUnlockMotion(roleInstanceById.GetRoleId(), configId);
				break;
			case EFavorItemStatus.ItemLocked:
				ShowLockItem();
				break;
			}
			return;
		case EFavorContentType.ExperienceStory:
			val = (FavorItemType)1;
			break;
		case EFavorContentType.PreciousItem:
			val = (FavorItemType)2;
			break;
		case EFavorContentType.Voice:
			val = (FavorItemType)0;
			if (LastSelectedRoleFavorContentItem != null)
			{
				ClearAudio(LastSelectedRoleFavorContentItem);
			}
			break;
		}
		switch (favorData.GetFavorItemState(SelectedContentData.ConfigId, favorContentType))
		{
		case EFavorItemStatus.ItemCanUnLock:
			RoleController.Instance.SendRoleFavorUnLockRequest(val.Value, roleInstanceById.GetRoleId(), configId);
			break;
		case EFavorItemStatus.ItemLocked:
			ShowLockItem();
			break;
		}
	}

	private void ShowActionItem(RoleFavorActionContentData contentData)
	{
		UpdateCvPanel(isShow: false);
		RoleFavorDescComponent.SetData(contentData);
	}

	private void ShowRoleInfoItem(RoleFavorRoleInfoContentData contentData)
	{
		UpdateCvPanel(isShow: true);
		switch (contentData.FavorExperienceSubType)
		{
		case EFavorExperienceSubType.RoleBaseInfo:
			RoleFavorBaseInfoComponent.SetData(contentData);
			break;
		case EFavorExperienceSubType.RolePowerFile:
			RoleFavorPowerInfoComponent.SetData(contentData);
			break;
		}
	}

	private void ShowRoleStoryItem(RoleFavorStoryContentData contentData)
	{
		RoleFavorDescComponent.SetData(contentData);
	}

	private void ShowPreciousItem(RoleFavorPreciousItemContentData contentData)
	{
		UpdateCvPanel(isShow: false);
		RoleFavorDescComponent.SetData(contentData);
		RoleFavorPreciousItemComponent.SetData(contentData);
		RoleFavorPreciousItemComponent.SetLockState(isLock: false);
	}

	private void ShowVoiceItem(RoleFavorVoiceContentData contentData)
	{
		UpdateCvPanel(isShow: true);
		RoleFavorDescComponent.SetData(contentData);
	}

	protected void ShowLockItem()
	{
		HideAllItem();
		RoleFavorLockComponent.SetData(SelectedContentData);
		RoleFavorContentDataBase? selectedContentData = SelectedContentData;
		if (selectedContentData != null && selectedContentData.FavorContentType == EFavorContentType.PreciousItem)
		{
			RoleFavorPreciousItemContentData contentData = SelectedContentData as RoleFavorPreciousItemContentData;
			RoleFavorPreciousItemComponent.SetData(contentData);
			RoleFavorPreciousItemComponent.SetLockState(isLock: true);
		}
	}

	private void HideAllItem()
	{
		RoleFavorLockComponent.SetComponentActive(active: false);
		RoleFavorDescComponent.SetComponentActive(active: false);
		RoleFavorBaseInfoComponent.SetComponentActive(active: false);
		RoleFavorPowerInfoComponent.SetComponentActive(active: false);
		RoleFavorPreciousItemComponent.SetComponentActive(active: false);
	}

	private void ResetAllRoleFavorContentItemToggle()
	{
		int count = RoleFavorContentItemList.Count;
		for (int i = 0; i < count; i++)
		{
			RoleFavorContentItem roleFavorContentItem = RoleFavorContentItemList[i];
			int num = roleFavorContentItem.ContentData?.InstanceId ?? (-1);
			if (SelectedContentData.InstanceId == num)
			{
				roleFavorContentItem.SetToggleState((EToggleState)1);
				roleFavorContentItem.SetButtonActive(active: true);
				CurSelectedRoleFavorContentItem = roleFavorContentItem;
			}
			else
			{
				roleFavorContentItem.SetToggleState((EToggleState)0);
				roleFavorContentItem.SetButtonActive(active: false);
			}
		}
	}

	protected void ClearVerticalLayout()
	{
		if (ClassifyVerticalLayout != null)
		{
			ClassifyVerticalLayout.ClearChildren();
		}
	}

	private void PlayVoice(RoleFavorVoiceContentData contentData, RoleFavorContentItem roleFavorContentItem)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (roleFavorContentItem.GetCurVoiceState() == EFavorPlayerStatus.Play)
		{
			ClearAudio(roleFavorContentItem);
			return;
		}
		if (LastSelectedRoleFavorContentItem != null && LastSelectedRoleFavorContentItem.GetCurVoiceState() == EFavorPlayerStatus.Play)
		{
			ClearAudio(LastSelectedRoleFavorContentItem);
		}
		int? currentValue = GameSettingsManager.Instance.GetCurrentValue(EFunction.MASTERVOLUMEFUNCTION);
		int? currentValue2 = GameSettingsManager.Instance.GetCurrentValue(EFunction.VOICEVOLUMEFUNCTION);
		if (!currentValue.HasValue || currentValue == 0 || !currentValue2.HasValue || currentValue2 == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("FavorVolume");
			return;
		}
		FavorWord configData = contentData.ConfigData;
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		RoleController.Instance.SetRoleMorphType(roleSystemRoleActor, (EUiModelMorphType)configData.Morph);
		PlayVoiceByConfig(roleFavorContentItem, configData);
	}

	private void PlayVoiceByConfig(RoleFavorContentItem roleFavorContentItem, FavorWord config)
	{
		VoicePath = config.Voice;
		if (VoicePath == "")
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "配置的语音路径为空", new ReadOnlySpan<(string, object)>(("this.VoicePath", (object)VoicePath)));
			return;
		}
		string voicePath = VoicePath;
		PlayResult audioResult = FavorInfoAudioResult;
		int playFlag = PlayFlag;
		AudioController.Instance.LoadAndAddCallback(VoicePath, (Action)loadedCallback, FavorInfoAudioResult);
		void loadedCallback()
		{
			roleFavorContentItem.StartPlay();
			AudioController.Instance.PostEventByUi(voicePath, audioResult, (int?)playFlag, roleFavorContentItem.CloseAudioDelegate);
		}
	}

	private void PlayRoleMontage(RoleFavorActionContentData contentData, RoleFavorContentItem roleFavorContentItem)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Motion configData = contentData.ConfigData;
		if (roleFavorContentItem.GetCurVoiceState() == EFavorPlayerStatus.Play)
		{
			ClearRoleMontage(roleFavorContentItem);
			return;
		}
		if (LastSelectedRoleFavorContentItem != null && LastSelectedRoleFavorContentItem.GetCurVoiceState() == EFavorPlayerStatus.Play)
		{
			ClearRoleMontage(LastSelectedRoleFavorContentItem);
		}
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		RoleController.Instance.SetRoleMorphType(roleSystemRoleActor, (EUiModelMorphType)configData.Morph);
		PlayRoleMontageByConfig(roleFavorContentItem, configData);
	}

	private void PlayRoleMontageByConfig(RoleFavorContentItem roleFavorContentItem, Motion config)
	{
		ResourceSystem.Instance.LoadAsync<UAnimMontage>(config.AniMontage, (Action<UAnimMontage, string>)((UAnimMontage? montageObject, string _) =>
		{
			if (montageObject != null && ((UnrealObject)montageObject).IsValid())
			{
				TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
				if (roleSystemRoleActor != null)
				{
					UiModelBase model = roleSystemRoleActor.Model;
					UiModelUtil.Instance.SetVisible(model, visible: true);
					UiModelActorComponent uiModelActorComponent = model.CheckGetComponent<UiModelActorComponent>();
					USkeletalMeshComponent val = uiModelActorComponent?.MainMeshComponent;
					if (val != null)
					{
						roleFavorContentItem.StartPlay();
						ABP_PerformanceRole_C animInstanceFromSkeletalMesh = uiModelActorComponent.GetAnimInstanceFromSkeletalMesh(val);
						if (animInstanceFromSkeletalMesh != null && ((UnrealObject)animInstanceFromSkeletalMesh).IsValid())
						{
							animInstanceFromSkeletalMesh.TryForceEnterLoop();
							((UAnimInstance)animInstanceFromSkeletalMesh).Montage_Play(montageObject, 1f, (EMontagePlayReturnType)0, 0f, true);
							((UAnimInstance)animInstanceFromSkeletalMesh).OnMontageEnded.Add(roleFavorContentItem.OnMontageCompleted);
						}
					}
				}
			}
		}), 100, MemoryTag);
	}

	protected void ClearAudio(RoleFavorContentItem roleFavorContentItem)
	{
		AudioController.Instance.StopEvent(FavorInfoAudioResult, true, (int?)null);
		roleFavorContentItem.EndPlay();
	}

	protected void ClearRoleMontage(RoleFavorContentItem roleFavorContentItem)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		if (roleSystemRoleActor == null)
		{
			return;
		}
		UiModelBase model = roleSystemRoleActor.Model;
		UiModelUtil.Instance.SetVisible(model, visible: true);
		USkeletalMeshComponent val = model.CheckGetComponent<UiModelActorComponent>()?.MainMeshComponent;
		if (val != null)
		{
			UAnimInstance linkedAnimGraphInstanceByTag = val.GetAnimInstance().GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE);
			linkedAnimGraphInstanceByTag.StopSlotAnimation(0.25f, default(FName));
			if (roleFavorContentItem.OnMontageCompleted != null)
			{
				linkedAnimGraphInstanceByTag.OnMontageEnded.Remove(roleFavorContentItem.OnMontageCompleted);
			}
			roleFavorContentItem.EndPlay();
		}
	}

	private void InitClassifyItemDataList()
	{
		switch (FavorTabType)
		{
		case EFavorTabType.Action:
			ClassifyDataList = ConvertClassifyDataList(GetActionDataList());
			break;
		case EFavorTabType.Experience:
			ClassifyDataList = ConvertClassifyDataList(GetExperienceDataList());
			break;
		case EFavorTabType.PreciousItem:
			ClassifyDataList = ConvertClassifyDataList(GetPreciousItemDataList());
			break;
		case EFavorTabType.Voice:
			ClassifyDataList = ConvertClassifyDataList(GetVoiceDataList());
			break;
		}
	}

	private List<RoleFavorClassifyDataBase> ConvertClassifyDataList<T>(List<T> source) where T : RoleFavorClassifyDataBase
	{
		List<RoleFavorClassifyDataBase> list = new List<RoleFavorClassifyDataBase>(source.Count);
		for (int i = 0; i < source.Count; i++)
		{
			list.Add(source[i]);
		}
		return list;
	}

	private void InitRoleFavorContentItemList()
	{
		foreach (RoleFavorClassifyItem layoutItem in ClassifyVerticalLayout.GetLayoutItemList())
		{
			foreach (RoleFavorContentItem contentItem in layoutItem.GetContentItemList())
			{
				contentItem.BindToggleFunction(ContentItemToggleFunction);
				contentItem.BindButtonFunction(ContentItemButtonFunction);
				RoleFavorContentItemList.Add(contentItem);
			}
		}
	}

	private void ContentItemToggleFunction(bool isSelect, RoleFavorContentDataBase contentItemData, RoleFavorContentItem roleFavorContentItem)
	{
		if (isSelect)
		{
			HideAllItem();
			SelectedContentData = contentItemData;
			LastSelectedRoleFavorContentItem = CurSelectedRoleFavorContentItem;
			ResetAllRoleFavorContentItemToggle();
			OnContentItemToggleClick(roleFavorContentItem, SelectedContentData);
		}
	}

	protected void OnContentItemToggleClick(RoleFavorContentItem roleFavorContentItem, RoleFavorContentDataBase contentItemData)
	{
		EFavorItemStatus itemState = GetItemState(contentItemData);
		IContentHandler value;
		if (contentItemData.FavorContentType != EFavorContentType.ExperienceFile && itemState != EFavorItemStatus.ItemUnLocked)
		{
			HandleLockItemData();
		}
		else if (GetContentHandlersMap().TryGetValue(contentItemData.FavorContentType, out value))
		{
			value.ShowItem(contentItemData);
			if (new Action<RoleFavorContentDataBase, RoleFavorContentItem>(value.PlayContent) != null)
			{
				value.PlayContent(contentItemData, roleFavorContentItem);
			}
		}
	}

	private void ContentItemButtonFunction(RoleFavorContentDataBase contentItemData, RoleFavorContentItem roleFavorContentItem)
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		RoleFavorData favorData = roleInstanceById.GetFavorData();
		EFavorItemStatus eFavorItemStatus = EFavorItemStatus.ItemLocked;
		eFavorItemStatus = ((contentItemData.FavorContentType != EFavorContentType.Action) ? favorData.GetFavorItemState(contentItemData.ConfigId, contentItemData.FavorContentType) : ((EFavorItemStatus)MotionModel.Instance.GetRoleMotionState(roleInstanceById.GetRoleId(), contentItemData.ConfigId)));
		if ((contentItemData.FavorContentType == EFavorContentType.ExperienceFile || eFavorItemStatus == EFavorItemStatus.ItemUnLocked) && GetContentHandlersMap().TryGetValue(contentItemData.FavorContentType, out IContentHandler value) && new Action<RoleFavorContentDataBase, RoleFavorContentItem>(value.PlayContent) != null)
		{
			value.PlayContent(contentItemData, roleFavorContentItem);
		}
	}

	private RoleFavorClassifyItem CreateClassifyItem()
	{
		return new RoleFavorClassifyItem();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.UnLockRoleFavorItem, RoleFavorUnlock);
		EventSystem.Instance.Add<UiCameraDefine.IFinishData>(EEventName.OnPlayCameraAnimationFinish, OnCameraFinish);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UnLockRoleFavorItem, (Delegate)new Action<int, int>(RoleFavorUnlock));
		EventSystem.Instance.Remove(EEventName.OnPlayCameraAnimationFinish, (Delegate)new Action<UiCameraDefine.IFinishData>(OnCameraFinish));
	}

	private void RoleFavorUnlock(int roleId, int unlockId)
	{
		if (roleId != RoleId)
		{
			return;
		}
		foreach (RoleFavorContentItem roleFavorContentItem in RoleFavorContentItemList)
		{
			if (roleFavorContentItem.ContentData.ConfigId == unlockId)
			{
				roleFavorContentItem.RefreshContentItem();
				ContentItemToggleFunction(isSelect: true, roleFavorContentItem.ContentData, roleFavorContentItem);
			}
		}
		GenericPromptController.Instance.ShowPromptByCode("30001");
	}

	private void OnCameraFinish(UiCameraDefine.IFinishData finishData)
	{
		if (!(finishData.ToHandleData.GetViewName() != EUiViewName.RoleFavorInfoView))
		{
			GetItem(13).SetUIActive(false);
		}
	}

	private void OnClickClose()
	{
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		if (roleSystemRoleActor != null)
		{
			RoleController.Instance.SetRoleMorphType(roleSystemRoleActor, EUiModelMorphType.默认形态);
		}
		CloseMe();
	}

	protected override void OnHandleLoadScene()
	{
		(UiSceneManager.Instance.GetRoleSystemRoleActor()?.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
	}

	private Dictionary<EFavorContentType, IContentHandler> GetContentHandlersMap()
	{
		if (ContentHandlersMap == null)
		{
			ContentHandlersMap = new Dictionary<EFavorContentType, IContentHandler>
			{
				{
					EFavorContentType.Action,
					ContentHandlerFactory.CreateContentHandler<RoleFavorActionContentData>(ShowActionItem, PlayRoleMontage)
				},
				{
					EFavorContentType.ExperienceFile,
					ContentHandlerFactory.CreateContentHandler<RoleFavorRoleInfoContentData>(ShowRoleInfoItem)
				},
				{
					EFavorContentType.ExperienceStory,
					ContentHandlerFactory.CreateContentHandler<RoleFavorStoryContentData>(ShowRoleStoryItem)
				},
				{
					EFavorContentType.PreciousItem,
					ContentHandlerFactory.CreateContentHandler<RoleFavorPreciousItemContentData>(ShowPreciousItem)
				},
				{
					EFavorContentType.Voice,
					ContentHandlerFactory.CreateContentHandler<RoleFavorVoiceContentData>(ShowVoiceItem, PlayVoice)
				}
			};
		}
		return ContentHandlersMap;
	}
}

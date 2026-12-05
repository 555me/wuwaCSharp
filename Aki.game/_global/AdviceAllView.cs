using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceAllView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponents
	{
		public const int CanNotCreateTips = 0;

		public const int LeftBtn = 1;

		public const int RightBtn = 2;

		public const int BtnText = 3;

		public const int CreateBtn = 4;

		public const int SwitchBtn = 5;

		public const int SelectItem = 6;

		public const int MotionItem = 7;

		public const int WordItem = 8;

		public const int ContentItem = 9;

		public const int SwitchBtnRedPoint = 10;

		public const int ConfirmBtnText = 11;

		public const int SwitchContainer = 12;

		public const int RoleContainer = 13;

		public const int CreateLimitText = 14;

		public const int CreateLimitTipsText = 15;
	}

	private static class EViewState
	{
		public const int Normal = 0;

		public const int Motion = 1;
	}

	private const int CHECKTIMEER = 1000;

	private const int ANIMATIONGAP = 5000;

	private int EntityDisableHandle;

	private int? CurrentViewState = 0;

	private AdivceSelectItem? AdviceSelectItem;

	private AdviceSelectMotionItem? AdviceSelectMotionItem;

	private AdviceAllViewShowContent? AdviceAllViewShowContent;

	private AdviceCreateActor? AdviceCreateActor;

	private TimerHandle? Timer;

	private int CurrentRunningTime;

	private object? EnterFightTask;

	private bool IsPlayerEnterFight;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIText)),
			(15, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickChangeBtn)),
			(2, new Action(OnClickChangeBtn)),
			(5, new Action(OnClickSwitchButton)),
			(4, new Action(OnClickCreateButton))
		};
	}

	protected override void OnStart()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		AdviceSelectItem = new AdivceSelectItem(GetItem(6));
		AdviceSelectMotionItem = new AdviceSelectMotionItem(GetItem(7));
		AdviceSelectMotionItem.SetClickChangeRoleCall(OnClickChangeRole);
		AdviceAllViewShowContent = new AdviceAllViewShowContent(GetItem(8));
		Timer = TimerSystem.Instance.Forever((TTimerAction)OnTimer, 1000f, 1f, (Stat)null, (string)null, true);
		ListCurrentEntityBattleTag();
	}

	protected override void OnBeforeShow()
	{
		ChildPopView?.PopItem?.SetHelpButtonActive(state: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnClickAdviceSelectItem, (Action)OnClickAdviceSelectItem);
		EventSystem.Instance.Add(EEventName.OnClickAdviceMotion, (Action)OnClickMotion);
		EventSystem.Instance.Add(EEventName.OnDeleteAdviceSuccess, (Action)OnDeleteAdvice);
		EventSystem.Instance.Add(EEventName.OnSelectAdviceWord, (Action)RefreshConfirmBtn);
		EventSystem.Instance.Add(EEventName.OnChangeAdviceWord, (Action)RefreshConfirmBtn);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnClickAdviceSelectItem, (Action)OnClickAdviceSelectItem);
		EventSystem.Instance.Remove(EEventName.OnClickAdviceMotion, (Action)OnClickMotion);
		EventSystem.Instance.Remove(EEventName.OnDeleteAdviceSuccess, (Action)OnDeleteAdvice);
		EventSystem.Instance.Remove(EEventName.OnSelectAdviceWord, (Action)RefreshConfirmBtn);
		EventSystem.Instance.Remove(EEventName.OnChangeAdviceWord, (Action)RefreshConfirmBtn);
	}

	private void ListCurrentEntityBattleTag()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent != null)
		{
			IsPlayerEnterFight = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
			RemoveEnterFightTask();
			if (IsPlayerEnterFight)
			{
				CloseMe();
			}
			else
			{
				ListenPlayerEnterFight(getCurrentEntity);
			}
		}
	}

	private void RemoveEnterFightTask()
	{
		if (EnterFightTask != null)
		{
			((ITagTask)EnterFightTask).EndTask();
			EnterFightTask = null;
		}
	}

	private void ListenPlayerEnterFight(EntityHandle playerEntity)
	{
		WorldEntity? entity = playerEntity.Entity;
		BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent != null)
		{
			EnterFightTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnPlayerEnterFight);
		}
	}

	private void OnPlayerEnterFight(int tagId, bool tagExists)
	{
		IsPlayerEnterFight = tagExists;
		if (tagExists)
		{
			CloseMe();
		}
	}

	private void OnClickSwitchButton()
	{
		AdviceController.Instance.OpenAdviceView();
	}

	private void OnClickCreateButton()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (AdviceModel.Instance.GetIfCanCreateAdvice(AdviceModel.Instance.CurrentLineModel))
		{
			Vector val = Vector.Create();
			Rotator val2 = Rotator.Create();
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			if (baseCharacter?.CharacterActorComponent != null)
			{
				val.DeepCopy(baseCharacter.CharacterActorComponent.ActorLocationProxy);
				double z = val.Z;
				UCapsuleComponent capsuleComponent = ((ACharacter)baseCharacter.CharacterActorComponent.Actor).CapsuleComponent;
				val.Z = z - (double)((capsuleComponent != null) ? capsuleComponent.GetScaledCapsuleHalfHeight() : 0f);
				val2.DeepCopy(baseCharacter.CharacterActorComponent.ActorRotationProxy);
				AActor currentCameraActor = CameraModel.Instance.MainModel.CurrentCameraActor;
				if (currentCameraActor != null)
				{
					FTransformDouble val3 = currentCameraActor.D_GetTransform();
					val2.Yaw = val3.Rotator().Yaw + 90f;
				}
				AdviceController.Instance.RequestCreateAdvice(val, val2, AdviceModel.Instance.GetCreateAdviceContent(), () =>
				{
					CloseMe();
				});
			}
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("AdviceNeedFull");
		}
	}

	private void OnEnsureRole(int roleId)
	{
		RoleSelectionSelectedEvent(roleId);
	}

	private void OnClickChangeRole()
	{
		int preSelectRoleId = AdviceModel.Instance.PreSelectRoleId;
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(preSelectRoleId);
		if (roleInstanceById != null)
		{
			RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
			TeamRoleSelectViewData data = new TeamRoleSelectViewData(EFilterSortGroupId.Role, roleInstanceById.GetRoleId(), new List<RoleDataBase>(roleList), OnEnsureRole, null);
			RoleController.Instance.OpenTeamRoleSelectView(data);
		}
	}

	private void OnClickAdviceSelectItem()
	{
		switch ((EAdviceSelectItemEnum)AdviceModel.Instance.PreSelectAdviceItemId)
		{
		case EAdviceSelectItemEnum.SelectWord1:
			OnClickSelectWordBtn(0);
			break;
		case EAdviceSelectItemEnum.Conjunction:
			OnClickChangeConjunctionBtn();
			break;
		case EAdviceSelectItemEnum.SelectWord2:
			OnClickSelectWordBtn(1);
			break;
		case EAdviceSelectItemEnum.AddExpression:
			OnClickCurrentEmojiBtn();
			break;
		case EAdviceSelectItemEnum.ChangeWordBtn:
			OnClickChangeWordBtn();
			break;
		case EAdviceSelectItemEnum.AddOrDecreaseBtn:
			ChangeLineMode();
			break;
		}
		RefreshConfirmBtn();
	}

	private void OnClickSelectWordBtn(int wordIndex)
	{
		AdviceController.Instance.OpenAdviceWordSelectView(wordIndex);
	}

	private void OnClickChangeWordBtn()
	{
		AdviceController.Instance.OpenAdviceSentenceSelectView();
	}

	private void OnClickChangeConjunctionBtn()
	{
		AdviceController.Instance.OpenAdviceConjunctionSelectView();
	}

	private void ChangeLineMode()
	{
		if (AdviceModel.Instance.CurrentLineModel == ELineMode.SingleLine)
		{
			AdviceModel.Instance.CurrentLineModel = ELineMode.MutiLine;
		}
		else
		{
			AdviceModel.Instance.CurrentLineModel = ELineMode.SingleLine;
			AdviceModel.Instance.OnChangeSentence(1);
			AdviceModel.Instance.CurrentConjunctionId = 0;
		}
		RefreshView();
	}

	private void OnClickCurrentEmojiBtn()
	{
		AdviceController.Instance.OpenAdviceExpressionView();
	}

	protected override void OnAfterShow()
	{
		CurrentViewState = 0;
		AdviceModel.Instance.CurrentLineModel = ELineMode.SingleLine;
		RefreshView();
		ShowAdviceModel();
		RefreshTitle();
	}

	private void RefreshTitle()
	{
		ChildPopView?.SetTitleByTextIdAndArg("AdviceName");
	}

	private void OnTimer(float deltaTime)
	{
		CurrentRunningTime += 1000;
		if (CurrentRunningTime >= 5000 && CurrentViewState != 0)
		{
			OnClickMotion();
		}
	}

	private void ShowAdviceModel()
	{
		TryEnableEntity();
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity?.Entity != null)
		{
			EntityDisableHandle = ((Entity)getCurrentEntity.Entity).Disable("[AdviceCreate DisableCharacter]");
		}
		AdviceCreateActor = AdviceModel.Instance.GetAdviceCreateActor();
	}

	private void TryEnableEntity()
	{
		if (EntityDisableHandle <= 0)
		{
			return;
		}
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			if (entity != null)
			{
				((Entity)entity).Enable(EntityDisableHandle, "AdviceAllView.TryEnableEntity");
			}
		}
		EntityDisableHandle = 0;
	}

	private void OnClickMotion()
	{
		CurrentRunningTime = 0;
		if (AdviceModel.Instance.PreSelectMotionId == AdviceConfig.Instance.GetAdviceMotionDefaultConfigId())
		{
			AdviceCreateActor?.HideAnimation();
		}
		else
		{
			AdviceCreateActor?.PlayAnimation(AdviceModel.Instance.PreSelectMotionId);
		}
	}

	private void OnDeleteAdvice()
	{
		RefreshView();
		RefreshSwitchBtnRedPoint();
		RefreshConfirmBtn();
	}

	private void RoleSelectionSelectedEvent(int roleId)
	{
		AdviceModel.Instance.PreSelectRoleId = roleId;
		AdviceModel.Instance.PreSelectMotionId = AdviceConfig.Instance.GetAdviceMotionDefaultConfigId();
		AdviceModel.Instance.CurrentSelectMotionId = AdviceConfig.Instance.GetAdviceMotionDefaultConfigId();
		AdviceSelectMotionItem?.RefreshView(AdviceModel.Instance.GetMotionSelectData());
		OnClickMotion();
		EventSystem.Instance.Emit(EEventName.OnChangeAdviceRole);
		EventSystem.Instance.Emit(EEventName.OnClickAdviceMotion);
	}

	private void OnClickChangeBtn()
	{
		if (CurrentViewState == 0)
		{
			CurrentViewState = 1;
		}
		else
		{
			CurrentViewState = 0;
		}
		if (CurrentViewState == 0)
		{
			AdviceCreateActor?.HideAnimation();
		}
		else
		{
			OnClickMotion();
		}
		RefreshView();
	}

	private void RefreshView()
	{
		RefreshContentView();
		RefreshStateText();
		RefreshSwitchBtnRedPoint();
		RefreshConfirmBtn();
		AdviceAllViewShowContent?.RefreshView();
	}

	private void RefreshStateText()
	{
		if (CurrentViewState == 1)
		{
			LguiUtil.Instance.SetLocalText(GetText(3), "Motion");
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(3), "TextAndExpression");
		}
	}

	private void RefreshContentView()
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!AdviceModel.Instance.GetCreateConditionState())
		{
			if (AdviceModel.Instance.CheckIfMaxAdvice())
			{
				flag = false;
			}
			else
			{
				UUIItem? item = GetItem(0);
				if (item != null)
				{
					item.SetUIActive(true);
				}
				UUIItem? item2 = GetItem(9);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				UUIItem? item3 = GetItem(12);
				if (item3 != null)
				{
					item3.SetUIActive(false);
				}
				UUIButtonComponent? button = GetButton(4);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
				}
				AdviceAllViewShowContent?.SetActive(visibility: false);
				RefreshCreateLimitText();
				flag = true;
			}
		}
		if (flag)
		{
			return;
		}
		UUIItem? item4 = GetItem(12);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		UUIItem? item5 = GetItem(0);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
		UUIItem? item6 = GetItem(9);
		if (item6 != null)
		{
			item6.SetUIActive(true);
		}
		UUIButtonComponent? button2 = GetButton(4);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
		}
		AdviceAllViewShowContent?.SetActive(visibility: true);
		if (CurrentViewState == 1)
		{
			AdviceSelectItem?.SetActive(visibility: false);
			AdviceSelectMotionItem?.SetActive(visibility: true);
			UUIItem? item7 = GetItem(13);
			if (item7 != null)
			{
				item7.SetUIActive(true);
			}
			AdviceSelectMotionItem?.RefreshView(AdviceModel.Instance.GetMotionSelectData());
		}
		else
		{
			UUIItem? item8 = GetItem(13);
			if (item8 != null)
			{
				item8.SetUIActive(false);
			}
			AdviceSelectMotionItem?.SetActive(visibility: false);
			AdviceSelectItem?.SetActive(visibility: true);
			AdviceSelectItem?.RefreshView(AdviceModel.Instance.GetAdviceSelectData(AdviceModel.Instance.CurrentLineModel));
		}
	}

	private void RefreshCreateLimitText()
	{
		LguiUtil.Instance.SetLocalText(GetText(14), AdviceModel.Instance.GetCreateConditionFailText());
	}

	private void RefreshSwitchBtnRedPoint()
	{
		AdviceData[] adviceArray = AdviceModel.Instance.GetAdviceArray();
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("AdviceCreateLimit").GetValueOrDefault();
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(adviceArray != null && adviceArray.Length >= valueOrDefault);
		}
	}

	private void RefreshConfirmBtn()
	{
		AdviceData[] adviceArray = AdviceModel.Instance.GetAdviceArray();
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("AdviceCreateLimit").GetValueOrDefault();
		bool num = adviceArray != null && adviceArray.Length >= valueOrDefault;
		bool ifCanCreateAdvice = AdviceModel.Instance.GetIfCanCreateAdvice(AdviceModel.Instance.CurrentLineModel);
		if (num || !ifCanCreateAdvice)
		{
			UUIButtonComponent? button = GetButton(4);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
		}
		else
		{
			UUIButtonComponent? button2 = GetButton(4);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(true);
			}
		}
		if (num)
		{
			LguiUtil.Instance.SetLocalText(GetText(11), "Advice_Max");
		}
		else if (!ifCanCreateAdvice)
		{
			LguiUtil.Instance.SetLocalText(GetText(11), "AdviceNotFull");
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(11), "Advice_Publish");
		}
	}

	protected override void OnBeforeDestroy()
	{
		AdviceCreateActor?.Destroy();
		TryEnableEntity();
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
		}
	}
}

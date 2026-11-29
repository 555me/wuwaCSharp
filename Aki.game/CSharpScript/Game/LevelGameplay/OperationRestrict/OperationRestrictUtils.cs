using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.OperationRestrict;

public class OperationRestrictUtils : Singleton
{
	private readonly EBattleUiChild[] SkillButtonUiChildTypeList = new EBattleUiChild[3]
	{
		EBattleUiChild.SkillButton,
		EBattleUiChild.GamepadSkillButton,
		EBattleUiChild.MotorcycleMobileSkillButton
	};

	private EBattleUiChild[]? BattleUiChildrenControlledByUiOptionCache;

	private UiViewBase? BattleViewHiddenByOperationRestrict;

	private EntityHandle? PlayerAiControlledEntity;

	private int PlayerAiControlId;

	private readonly ISkillOptionToInputAction[] SkillOptionToInputAction = new ISkillOptionToInputAction[12]
	{
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableJump",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.跳跃
		},
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableShowClimb",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.攀爬
		},
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableAttack",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.攻击
		},
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableDodge",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.闪避
		},
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableSkill1",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.技能1
		},
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableUltimateSkill",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.大招
		},
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableExploreInput",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.幻象1
		},
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableSwitchRole1",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.切换角色1
		},
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableSwitchRole2",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.切换角色2
		},
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableSwitchRole3",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.切换角色3
		},
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableLock",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.锁定目标
		},
		new ISkillOptionToInputAction
		{
			OptionKey = "DisableAim",
			InputAction = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.瞄准
		}
	};

	private static OperationRestrictUtils? _instance;

	public bool IsPlayerAiControlled
	{
		get
		{
			EntityHandle? playerAiControlledEntity = PlayerAiControlledEntity;
			if (playerAiControlledEntity == null || !playerAiControlledEntity.Valid || PlayerAiControlId == 0)
			{
				return false;
			}
			WorldEntity? entity = PlayerAiControlledEntity.Entity;
			CharacterAiComponent characterAiComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAiComponent>() : null);
			if (characterAiComponent != null && characterAiComponent.IsPlayerBehaviorTreeControlled)
			{
				return characterAiComponent.PlayerBehaviorTreeControlId == PlayerAiControlId;
			}
			return false;
		}
	}

	private EBattleUiChild[] BattleUiChildrenControlledByUiOption
	{
		get
		{
			if (BattleUiChildrenControlledByUiOptionCache != null)
			{
				return BattleUiChildrenControlledByUiOptionCache;
			}
			BattleUiChildrenControlledByUiOptionCache = new List<EBattleUiChild>().ToArray();
			List<EBattleUiChild> list = new List<EBattleUiChild>();
			for (int i = 0; i < 48; i++)
			{
				if (i != 12 && i != 18 && i != 19 && i != 9 && i != 10 && i != 39 && i != 40 && i != 20 && i != 21)
				{
					list.Add((EBattleUiChild)i);
				}
			}
			BattleUiChildrenControlledByUiOptionCache = list.ToArray();
			return BattleUiChildrenControlledByUiOptionCache;
		}
	}

	public static OperationRestrictUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new OperationRestrictUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void SetOperationRestrictByOption(SetPlayerOperationRestriction option)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		EPlayerOperationType type = option.Type;
		switch ((int)type)
		{
		case 1:
			SetOperationRestrictByDisableOption((IDisableAllPlayerOperation)(object)((option is IDisableAllPlayerOperation) ? option : null));
			break;
		case 0:
			SetOperationRestrictEnableAll(((IEnableAllPlayerOperation)((option is IEnableAllPlayerOperation) ? option : null)).IsUiFadeEffect == true);
			break;
		case 2:
			SetOperationRestrictByDisableSectionalOption((IDisableModulePlayerOperation)(object)((option is IDisableModulePlayerOperation) ? option : null));
			break;
		}
	}

	public void SetOperationRestrictEnableAll(bool isUiFadeEffect = false)
	{
		RestorePlayerAiControl();
		SetInputUnlock();
		ClearInputLimitView();
		SetBattleUiEnableAll(bLockInput: false, isUiFadeEffect);
		SetInputBlockRestrict(enable: false);
		SetMoveEnableAll();
		SetInteractEnable(bLockInput: false);
		SetSkillEnableAll();
		InputDistributeController.Instance.RefreshInputTag();
		LevelGamePlayModel.Instance.LevelRestrictOperationBlockAll = false;
		PhoneMsgController.Instance.IsPhoneMsgTipEnable = true;
		EventSystem.Instance.Emit(EEventName.OnNewPhoneMsgNeedShowTips);
	}

	public void SetOperationRestrictByDisableOption(IDisableAllPlayerOperation option)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		SetInputDisableAll();
		ClearInputLimitView();
		if ((int)option.DisplayMode.GetValueOrDefault() == 1)
		{
			SetBattleUiDisableAll(bLockInput: true, option.IsUiFadeEffect == true);
		}
		else
		{
			SetBattleUiEnableAll(bLockInput: false);
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.BattleView))
		{
			SetInputBlockRestrict(enable: true);
		}
		else
		{
			SetInputBlockRestrict(enable: false);
		}
		SetMoveDisableAll();
		SetInteractDisable(bLockInput: true);
		SetSkillDisableAll();
		InputDistributeController.Instance.RefreshInputTag();
		LevelGamePlayModel.Instance.LevelRestrictOperationBlockAll = true;
		PhoneMsgController.Instance.IsPhoneMsgTipEnable = false;
	}

	public void SetOperationRestrictByDisableSectionalOption(IDisableModulePlayerOperation option)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		SetInputEnableAll();
		SetBattleUiEnableAll(bLockInput: false);
		ClearInputLimitView();
		SetBattleUiRestrictByUiOption(option.UiOption);
		SetInputBlockRestrict(enable: false);
		SetMoveRestrictByMoveOption(option.MoveOption);
		SetCameraRestrictByCameraOption(option.CameraOption);
		SetInteractRestrictByInteractOption(option.SceneInteractionOption);
		SetSkillRestrictBySkillOption(option.SkillOption);
		InputDistributeController.Instance.RefreshInputTag();
		LevelGamePlayModel.Instance.LevelRestrictOperationBlockAll = false;
		IPlayerAiControlBase playerAiOption = option.PlayerAiOption;
		IEnablePlayerAiControl val = (IEnablePlayerAiControl)(object)((playerAiOption is IEnablePlayerAiControl) ? playerAiOption : null);
		if (val != null && (int)((IPlayerAiControlBase)val).Type == 0)
		{
			SetPlayerAiControl(val);
			return;
		}
		IPlayerAiControlBase playerAiOption2 = option.PlayerAiOption;
		if (playerAiOption2 != null && (int)playerAiOption2.Type == 1)
		{
			RestorePlayerAiControl();
		}
	}

	private void SetPlayerAiControl(IEnablePlayerAiControl option)
	{
		RawAiBehaviorTreeConfigData aiBehaviorTreeData = AiBehaviorTreeConfig.Instance.GetAiBehaviorTreeData(option.BehaviorTree);
		if (aiBehaviorTreeData == null || aiBehaviorTreeData.BtType != "Player" || string.IsNullOrWhiteSpace(aiBehaviorTreeData.BtPath))
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "玩家AI接管行为树配置无效，必须使用玩家类型行为树", new ReadOnlySpan<(string, object)>(("BehaviorTreeId", (object)option.BehaviorTree)));
			return;
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		Entity val = (Entity)obj;
		EntityHandle entityHandle = ((val != null) ? CreatureModel.Instance.GetEntityById(((ObjectBase)val).Id) : null);
		UBehaviorTree val2 = ResourceSystem.Instance.Load<UBehaviorTree>(aiBehaviorTreeData.BtPath, "js_undefined");
		if (entityHandle == null || !entityHandle.Valid || val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BehaviorTreeId", option.BehaviorTree);
			buffer[1] = ("Path", aiBehaviorTreeData.BtPath);
			instance.Error((ELogModule)122, (ELogAuthor)40, "玩家AI接管资源或当前角色无效", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (IsPlayerAiControlled && PlayerAiControlledEntity.Id != entityHandle.Id)
		{
			if (!CharacterUtils.StopPlayerBehaviorTreeControl(PlayerAiControlledEntity, restorePlayerControl: false))
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "替换玩家AI接管时释放旧角色失败", new ReadOnlySpan<(string, object)>(("Entity", (object)PlayerAiControlledEntity)));
				return;
			}
			PlayerAiControlledEntity = null;
			PlayerAiControlId = 0;
		}
		if (!CharacterUtils.SetEntityPossessedByAi(entityHandle, "PlayerBehaviorTree", val2))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("BehaviorTreeId", option.BehaviorTree);
			buffer2[1] = ("Path", aiBehaviorTreeData.BtPath);
			instance2.Error((ELogModule)122, (ELogAuthor)40, "玩家AI接管失败", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			PlayerAiControlledEntity = entityHandle;
			PlayerAiControlId = ((Entity)entityHandle.Entity).GetComponent<CharacterAiComponent>().PlayerBehaviorTreeControlId;
		}
	}

	private bool RestorePlayerAiControl()
	{
		if (!IsPlayerAiControlled)
		{
			PlayerAiControlledEntity = null;
			PlayerAiControlId = 0;
			return true;
		}
		if (!CharacterUtils.StopPlayerBehaviorTreeControl(PlayerAiControlledEntity))
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "恢复操作限制持有的玩家AI接管失败", new ReadOnlySpan<(string, object)>(("Entity", (object)PlayerAiControlledEntity)));
			return false;
		}
		PlayerAiControlledEntity = null;
		PlayerAiControlId = 0;
		return true;
	}

	public void SetInputUnlock()
	{
		LevelEventLockInputState.Instance.Unlock();
	}

	public void SetInputLimitView(EUiViewName viewName, bool enable)
	{
		int num = LevelEventLockInputState.Instance.InputLimitView.IndexOf(viewName);
		bool flag = num != -1;
		if (enable)
		{
			if (!flag)
			{
				LevelEventLockInputState.Instance.InputLimitView.Add(viewName);
			}
		}
		else if (flag)
		{
			LevelEventLockInputState.Instance.InputLimitView.RemoveAt(num);
		}
	}

	public void ClearInputLimitView()
	{
		LevelEventLockInputState.Instance.InputLimitEsc = false;
		LevelEventLockInputState.Instance.InputLimitView.Clear();
	}

	public void SetInputEnableAll()
	{
		List<string> list = new List<string> { "FightInputRoot", "UiInputRoot", "InteractionRoot" };
		if (!LevelEventLockInputState.Instance.RealLockInput)
		{
			LevelEventLockInputState.Instance.Lock(list);
		}
		else
		{
			LevelEventLockInputState.Instance.InputTagNames = list;
		}
	}

	public void SetInputDisableAll()
	{
		if (!LevelEventLockInputState.Instance.RealLockInput)
		{
			LevelEventLockInputState.Instance.Lock(new List<string>());
		}
		else
		{
			LevelEventLockInputState.Instance.InputTagNames.Clear();
		}
	}

	public void SetInputRestrictByTag(string targetTagName, bool enable)
	{
		if (!LevelEventLockInputState.Instance.RealLockInput)
		{
			LevelEventLockInputState.Instance.Lock(new List<string> { "FightInputRoot", "UiInputRoot", "InteractionRoot" });
		}
		InputTagModifyUtils.Instance.SetEnableInputTag(LevelEventLockInputState.Instance.InputTagNames, targetTagName, enable);
	}

	public bool GetInputEnableByTag(string targetTagName)
	{
		if (!LevelEventLockInputState.Instance.RealLockInput)
		{
			return true;
		}
		return InputTagModifyUtils.Instance.GetIsInputTagEnable(LevelEventLockInputState.Instance.InputTagNames, targetTagName);
	}

	public void SetExploreSkillInputRestrict(bool enable)
	{
		BattleInputModel.Instance.SetInputEnable(AkiClient.Game.Aki.Character.Input.Enum.EInputAction.幻象1, !enable, EBattleInputReason.LevelEvent);
	}

	public void SetBattleUiEnableAll(bool bLockInput, bool isUiFadeEffect = false)
	{
		BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.LevelEvent, 1);
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.BattleView);
		if (viewByName != null && (isUiFadeEffect || viewByName == BattleViewHiddenByOperationRestrict))
		{
			viewByName.Show();
		}
		BattleViewHiddenByOperationRestrict = null;
		if (!bLockInput)
		{
			return;
		}
		SetInputRestrictByTag("UiInputRoot.ShortcutKeyTag", enable: true);
		LevelEventLockInputState.Instance.InputLimitEsc = false;
		ViewHotKeyHandle[] allViewHotKeyHandle = InputManager.Instance.GetAllViewHotKeyHandle();
		for (int i = 0; i < allViewHotKeyHandle.Length; i++)
		{
			EUiViewName? viewName = allViewHotKeyHandle[i].ViewName;
			if (viewName.HasValue)
			{
				SetInputLimitView(viewName.Value, enable: false);
			}
		}
	}

	public void SetBattleUiDisableAll(bool bLockInput, bool isUiFadeEffect = false)
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.BattleView);
		if (isUiFadeEffect && viewByName != null)
		{
			if (viewByName.IsShowOrShowing)
			{
				BattleViewHiddenByOperationRestrict = viewByName;
			}
			viewByName.Hide();
		}
		else
		{
			BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.LevelEvent, null, 1);
		}
		if (!bLockInput)
		{
			return;
		}
		SetInputRestrictByTag("UiInputRoot.ShortcutKeyTag", enable: false);
		LevelEventLockInputState.Instance.InputLimitEsc = true;
		ViewHotKeyHandle[] allViewHotKeyHandle = InputManager.Instance.GetAllViewHotKeyHandle();
		for (int i = 0; i < allViewHotKeyHandle.Length; i++)
		{
			EUiViewName? viewName = allViewHotKeyHandle[i].ViewName;
			if (viewName.HasValue)
			{
				SetInputLimitView(viewName.Value, enable: true);
			}
		}
	}

	public bool IsBattleViewHiddenByOperationRestrict()
	{
		if (BattleViewHiddenByOperationRestrict == null)
		{
			return false;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.BattleView);
		if (viewByName != null && viewByName == BattleViewHiddenByOperationRestrict)
		{
			return !viewByName.IsShowOrShowing;
		}
		return false;
	}

	public void SetBattleUiRestrictByUiOption(IUiOperationType? uiOption)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		if (uiOption != null && (int)uiOption.Type == 2)
		{
			SetBattleUiRestrictByDisableUiOption((IDisableUiOperation)(object)((uiOption is IDisableUiOperation) ? uiOption : null));
		}
		else if (uiOption != null && (int)uiOption.Type == 1)
		{
			SetBattleUiRestrictByEnableSectionalUiOption((IEnableSectionalUi)(object)((uiOption is IEnableSectionalUi) ? uiOption : null));
		}
		else
		{
			SetBattleUiRestrictByEnableUiOption((IEnableUiOperation?)(object)((uiOption is IEnableUiOperation) ? uiOption : null));
		}
	}

	public void SetBattleUiRestrictByEnableUiOption(IEnableUiOperation? uiOption)
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.LevelEvent, BattleUiChildrenControlledByUiOption, bVisible: true, dispatchEvent: true, 1);
		if (!LevelEventLockInputState.Instance.RealLockInput)
		{
			return;
		}
		SetInputRestrictByTag("UiInputRoot.ShortcutKeyTag", enable: true);
		LevelEventLockInputState.Instance.InputLimitEsc = false;
		ViewHotKeyHandle[] allViewHotKeyHandle = InputManager.Instance.GetAllViewHotKeyHandle();
		for (int i = 0; i < allViewHotKeyHandle.Length; i++)
		{
			EUiViewName? viewName = allViewHotKeyHandle[i].ViewName;
			if (viewName.HasValue)
			{
				SetInputLimitView(viewName.Value, enable: false);
			}
		}
	}

	public void SetBattleUiRestrictByDisableUiOption(IDisableUiOperation uiOption)
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.LevelEvent, BattleUiChildrenControlledByUiOption, bVisible: false, dispatchEvent: true, 1);
		SetInputRestrictByTag("UiInputRoot.ShortcutKeyTag", enable: false);
		LevelEventLockInputState.Instance.InputLimitEsc = true;
		ViewHotKeyHandle[] allViewHotKeyHandle = InputManager.Instance.GetAllViewHotKeyHandle();
		for (int i = 0; i < allViewHotKeyHandle.Length; i++)
		{
			EUiViewName? viewName = allViewHotKeyHandle[i].ViewName;
			if (viewName.HasValue)
			{
				SetInputLimitView(viewName.Value, enable: true);
			}
		}
	}

	public void SetBattleUiRestrictByEnableSectionalUiOption(IEnableSectionalUi uiOption)
	{
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		HashSet<EBattleUiChild> hashSet = new HashSet<EBattleUiChild>();
		HashSet<EBattleUiChild> hashSet2 = new HashSet<EBattleUiChild>();
		if (uiOption.ShowEsc == true)
		{
			hashSet.Add(EBattleUiChild.ExitButton);
		}
		else
		{
			hashSet2.Add(EBattleUiChild.ExitButton);
			LevelEventLockInputState.Instance.InputLimitEsc = true;
		}
		if (uiOption.ShowMiniMap == true)
		{
			hashSet.Add(EBattleUiChild.MiniMap);
		}
		else
		{
			hashSet2.Add(EBattleUiChild.MiniMap);
			SetInputLimitView(EUiViewName.WorldMapView, enable: true);
		}
		if (uiOption.ShowQuestTrack == true)
		{
			hashSet.Add(EBattleUiChild.Mission);
			hashSet.Add(EBattleUiChild.BattleHud);
		}
		else
		{
			hashSet2.Add(EBattleUiChild.Mission);
			hashSet2.Add(EBattleUiChild.BattleHud);
		}
		if (uiOption.ShowScreenEffect == true)
		{
			hashSet.Add(EBattleUiChild.ScreenEffect);
		}
		else
		{
			hashSet2.Add(EBattleUiChild.ScreenEffect);
		}
		if (uiOption.ShowPositionOfficial == true)
		{
			hashSet.Add(EBattleUiChild.PositionOfficial);
		}
		else
		{
			hashSet2.Add(EBattleUiChild.PositionOfficial);
		}
		if (uiOption.ShowSystem == true)
		{
			hashSet.Add(EBattleUiChild.TopButton);
			hashSet.Add(EBattleUiChild.HomeButton);
			hashSet.Add(EBattleUiChild.Chat);
		}
		else
		{
			hashSet2.Add(EBattleUiChild.TopButton);
			hashSet2.Add(EBattleUiChild.HomeButton);
			hashSet2.Add(EBattleUiChild.Chat);
			ViewHotKeyHandle[] allViewHotKeyHandle = InputManager.Instance.GetAllViewHotKeyHandle();
			for (int i = 0; i < allViewHotKeyHandle.Length; i++)
			{
				EUiViewName? viewName = allViewHotKeyHandle[i].ViewName;
				if (viewName.HasValue && viewName != EUiViewName.WorldMapView)
				{
					SetInputLimitView(viewName.Value, enable: true);
				}
			}
		}
		if (uiOption.ShowOther == true)
		{
			EBattleUiChild[] battleUiChildrenControlledByUiOption = BattleUiChildrenControlledByUiOption;
			foreach (EBattleUiChild item in battleUiChildrenControlledByUiOption)
			{
				if (!hashSet2.Contains(item) && !hashSet.Contains(item))
				{
					hashSet.Add(item);
				}
			}
		}
		else if (uiOption.ShowOther == false)
		{
			EBattleUiChild[] battleUiChildrenControlledByUiOption = BattleUiChildrenControlledByUiOption;
			foreach (EBattleUiChild item2 in battleUiChildrenControlledByUiOption)
			{
				if (!hashSet2.Contains(item2) && !hashSet.Contains(item2))
				{
					hashSet2.Add(item2);
				}
			}
			hashSet2.Add(EBattleUiChild.GuideTipsView);
		}
		else
		{
			if (uiOption.ShowRoleFormation == true)
			{
				hashSet.Add(EBattleUiChild.Formation);
				hashSet.Add(EBattleUiChild.GamepadFormation);
			}
			else
			{
				hashSet2.Add(EBattleUiChild.Formation);
				hashSet2.Add(EBattleUiChild.GamepadFormation);
			}
			if (uiOption.ShowRoleStatus == true)
			{
				hashSet.Add(EBattleUiChild.RoleState);
			}
			else
			{
				hashSet2.Add(EBattleUiChild.RoleState);
			}
			if (uiOption.ShowBossStatus == true)
			{
				hashSet.Add(EBattleUiChild.BossState);
			}
			else
			{
				hashSet2.Add(EBattleUiChild.BossState);
			}
			if (uiOption.ShowMonsterHpBar == true)
			{
				hashSet.Add(EBattleUiChild.HeadState);
				hashSet.Add(EBattleUiChild.PartState);
			}
			else
			{
				hashSet2.Add(EBattleUiChild.HeadState);
				hashSet2.Add(EBattleUiChild.PartState);
			}
			if (uiOption.ShowDamageText == true)
			{
				hashSet.Add(EBattleUiChild.DamageView);
			}
			else
			{
				hashSet2.Add(EBattleUiChild.DamageView);
			}
			if (uiOption.ShowGuideLayer == true)
			{
				hashSet.Add(EBattleUiChild.GuideTipsView);
			}
			else
			{
				hashSet2.Add(EBattleUiChild.GuideTipsView);
			}
			EBattleUiChild[] battleUiChildrenControlledByUiOption = BattleUiChildrenControlledByUiOption;
			foreach (EBattleUiChild item3 in battleUiChildrenControlledByUiOption)
			{
				if (!hashSet2.Contains(item3) && !hashSet.Contains(item3))
				{
					hashSet2.Add(item3);
				}
			}
		}
		if (uiOption.AlwaysShowUiSections != null)
		{
			foreach (EUiElement alwaysShowUiSection in uiOption.AlwaysShowUiSections)
			{
				if ((int)alwaysShowUiSection == 0)
				{
					hashSet2.Remove(EBattleUiChild.GuideTipsView);
					hashSet.Add(EBattleUiChild.GuideTipsView);
				}
			}
		}
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.LevelEvent, hashSet2, bVisible: false, dispatchEvent: true, 1);
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.LevelEvent, hashSet, bVisible: true, dispatchEvent: true, 1);
	}

	public void SetBattleUiRestrictByUiChildType(EBattleUiChild[]? uiShow, EBattleUiChild[]? uiHide)
	{
		if (uiHide != null && uiHide.Length != 0)
		{
			BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.LevelEvent, uiHide, bVisible: false, dispatchEvent: true, 1);
		}
		if (uiShow != null && uiShow.Length != 0)
		{
			BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.LevelEvent, uiShow, bVisible: true, dispatchEvent: true, 1);
		}
	}

	public void SetInputBlockRestrict(bool enable)
	{
		LevelEventLockMaskModule.SetLockMask(enable);
	}

	public void SetMoveRestrictByMoveOption(IMoveOperationType? moveOption)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		if (moveOption != null && (int)moveOption.Type == 1)
		{
			SetMoveRestrictByDisableMoveOption((IDisableMoveOperation)moveOption);
		}
		else
		{
			SetMoveEnableAll();
		}
	}

	public void SetMoveEnableAll()
	{
		InputController.Instance.SetMoveControlEnabled(bFront: true, bBack: true, bLeft: true, bRight: true);
		SetMoveRestrictTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止冲刺"], enable: false);
		SetMoveRestrictTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制行走"], enable: false);
		SetMoveRestrictTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制慢跑"], enable: false);
	}

	public void SetMoveDisableAll()
	{
		InputController.Instance.SetMoveControlEnabled(bFront: false, bBack: false, bLeft: false, bRight: false);
	}

	public void SetSwitchTeamRoleRestrict(bool enable, ETeamDisplayModeInSkillOp teamDisplayMode = (ETeamDisplayModeInSkillOp)0)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		SetPlayerRestrictTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"], enable);
		BattleUiModel.Instance.FormationData.TeamDisplayMode = teamDisplayMode;
	}

	public void SetMoveRestrictByDisableMoveOption(IDisableMoveOperation moveOption)
	{
		SetMoveRestrictTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止冲刺"], moveOption.ForbidSprint == true);
		SetMoveRestrictTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制行走"], moveOption.ForceWalk == true);
		SetMoveRestrictTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.强制慢跑"], moveOption.ForceWalk != true && moveOption.ForceJog == true);
		InputController.Instance.SetMoveControlEnabled(moveOption.Forward, moveOption.Back, moveOption.Left, moveOption.Right);
	}

	private void SetMoveRestrictTag(int tagId, bool enable)
	{
		SetPlayerRestrictTag(tagId, enable);
	}

	private void SetPlayerRestrictTag(int tagId, bool enable)
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (!FormationDataController.Instance.IsPlayerExist(playerId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PlayerId", playerId);
			buffer[1] = ("TagName", GameplayTagUtils.GetNameByTagId(tagId));
			instance.Error((ELogModule)122, (ELogAuthor)40, "[OperationRestrictUtils.SetPlayerRestrictTag] 找不到当前玩家", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (enable)
		{
			if (!FormationDataController.Instance.HasPlayerTag(playerId, tagId, checkInTagContainer: true))
			{
				FormationDataController.Instance.AddPlayerTag(playerId, tagId);
			}
		}
		else if (FormationDataController.Instance.HasPlayerTag(playerId, tagId, checkInTagContainer: true))
		{
			FormationDataController.Instance.RemovePlayerTag(playerId, tagId);
		}
	}

	public void SetInteractRestrictByInteractOption(ISceneInteractionOperationType? interactOption)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (interactOption != null && (int)interactOption.Type == 1)
		{
			SetInteractDisable(bLockInput: true);
		}
		else
		{
			SetInteractEnable(bLockInput: true);
		}
	}

	public void SetInteractEnable(bool bLockInput)
	{
		if (bLockInput)
		{
			SetInputRestrictByTag("InteractionRoot", enable: true);
		}
		SetBattleUiRestrictByUiChildType(new EBattleUiChild[1] { EBattleUiChild.InteractionHint }, null);
	}

	public void SetInteractDisable(bool bLockInput)
	{
		if (bLockInput)
		{
			SetInputRestrictByTag("InteractionRoot", enable: false);
		}
		SetBattleUiRestrictByUiChildType(null, new EBattleUiChild[1] { EBattleUiChild.InteractionHint });
	}

	public void SetCameraRestrictByCameraOption(ICameraOperationType? cameraOption)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		if (cameraOption != null && (int)cameraOption.Type == 2)
		{
			SetCameraDisable();
		}
		else if (cameraOption != null && (int)cameraOption.Type == 1)
		{
			SetCameraDisable();
			SetCameraEnableSection((IEnableSectionalCameraOperation)cameraOption);
		}
		else
		{
			SetCameraEnable();
		}
	}

	public void SetCameraEnable()
	{
		SetInputRestrictByTag("FightInputRoot.FightInput.AxisInput.CameraInput", enable: true);
	}

	public void SetCameraDisable()
	{
		SetInputRestrictByTag("FightInputRoot.FightInput.AxisInput.CameraInput", enable: false);
	}

	public void SetCameraEnableSection(IEnableSectionalCameraOperation cameraOption)
	{
		if (cameraOption.EnableRotate == true)
		{
			SetInputRestrictByTag("FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation", enable: true);
		}
		if (cameraOption.EnableZoom == true)
		{
			SetInputRestrictByTag("FightInputRoot.FightInput.AxisInput.CameraInput.CameraZoom", enable: true);
		}
	}

	public void SetMiniMapEnable(bool enable)
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.LevelEvent, new EBattleUiChild[1] { EBattleUiChild.MiniMap }, enable, dispatchEvent: true, 4);
		Instance.SetInputLimitView(EUiViewName.WorldMapView, !enable);
	}

	public void SetSkillRestrictBySkillOption(ISkillOperationType? skillOption)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		if (skillOption == null || (skillOption != null && (int)skillOption.Type == 0))
		{
			SetSkillEnableAll();
		}
		else if (skillOption != null && (int)skillOption.Type == 2)
		{
			SetSkillRestrictByDisableSectionalSkillOption((IDisableSectionalSkillOperation)skillOption);
		}
		else if (skillOption != null && (int)skillOption.Type == 1)
		{
			SetSkillRestrictByDisableSkillOption((IDisableSkillOperation)skillOption);
		}
	}

	public void SetSkillEnableAll()
	{
		LevelFuncFlagModel.Instance.SetFuncFlagEnable(ELevelFuncFlagId.ExploreSkillRoulette, enable: true);
		CharacterExploreModel.Instance.MotorcycleHookDetectRestriction.SetDisabled(disabled: false, "SetSkillEnableAll");
		CharacterExploreModel.Instance.MotorcycleHookDetectRestriction.ClearSkillIdRestrictions("SetSkillEnableAll");
		ExploreSkillFlagModel.Instance.EnableAllExploreSkillFlag();
		LevelFuncFlagModel.Instance.SetFuncFlagEnable(ELevelFuncFlagId.TempTeleporterPlacement, enable: true);
		SetSwitchTeamRoleRestrict(enable: false, (ETeamDisplayModeInSkillOp)0);
		SetBattleUiRestrictByUiChildType(SkillButtonUiChildTypeList, null);
		BattleInputModel.Instance.SetAllInputEnable(enable: true, EBattleInputReason.LevelEvent);
	}

	public void SetSkillDisableAll()
	{
		SetInputRestrictByTag("FightInputRoot.FightInput.ActionInput", enable: false);
		LevelFuncFlagModel.Instance.SetFuncFlagEnable(ELevelFuncFlagId.ExploreSkillRoulette, enable: false);
		CharacterExploreModel.Instance.MotorcycleHookDetectRestriction.SetDisabled(disabled: true, "SetSkillDisableAll");
		ExploreSkillFlagModel.Instance.DisableAllExploreSkillFlag();
		LevelFuncFlagModel.Instance.SetFuncFlagEnable(ELevelFuncFlagId.TempTeleporterPlacement, enable: false);
		SetBattleUiRestrictByUiChildType(null, SkillButtonUiChildTypeList);
		BattleInputModel.Instance.SetAllInputEnable(enable: false, EBattleInputReason.LevelEvent);
	}

	public void SetSkillRestrictByDisableSkillOption(IDisableSkillOperation skillOption)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		SetInputRestrictByTag("FightInputRoot.FightInput.ActionInput", enable: false);
		LevelFuncFlagModel.Instance.SetFuncFlagEnable(ELevelFuncFlagId.ExploreSkillRoulette, skillOption.DisableSkillWheel != true);
		CharacterExploreModel.Instance.MotorcycleHookDetectRestriction.SetDisabled(disabled: true, "SetSkillDisableAll");
		ExploreSkillFlagModel.Instance.DisableAllExploreSkillFlag();
		LevelFuncFlagModel.Instance.SetFuncFlagEnable(ELevelFuncFlagId.TempTeleporterPlacement, enable: false);
		if ((int)skillOption.DisplayMode.GetValueOrDefault() == 1)
		{
			SetBattleUiRestrictByUiChildType(null, SkillButtonUiChildTypeList);
			BattleInputModel.Instance.SetAllInputEnable(enable: false, EBattleInputReason.LevelEvent);
		}
		else if (skillOption.DisplayMode == (Nullable)0)
		{
			SetBattleUiRestrictByUiChildType(SkillButtonUiChildTypeList, null);
			BattleInputModel.Instance.SetAllInputEnable(enable: false, EBattleInputReason.LevelEvent);
		}
		else if (!skillOption.DisplayMode.HasValue)
		{
			SetBattleUiRestrictByUiChildType(SkillButtonUiChildTypeList, null);
			BattleInputModel.Instance.SetAllInputEnable(enable: true, EBattleInputReason.LevelEvent);
		}
		else
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[OperationRestrictUtils.SetSkillRestrictByDisableSkillOption] 配置出错", new ReadOnlySpan<(string, object)>(("SkillOption", (object)skillOption)));
		}
	}

	public void SetSkillRestrictByDisableSectionalSkillOption(IDisableSectionalSkillOperation skillOption)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected I4, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected I4, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected Obj, but got Unknown
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Invalid comparison between Unknown and I4
		LevelFuncFlagModel.Instance.SetFuncFlagEnable(ELevelFuncFlagId.ExploreSkillRoulette, skillOption.DisableSkillWheel != true);
		IDisableExploreSkill disableExploreSkill = skillOption.DisableExploreSkill;
		List<EExploreSkillType> list = ((disableExploreSkill != null) ? disableExploreSkill.ExploreSkillList : null);
		IDisableExploreSkill disableExploreSkill2 = skillOption.DisableExploreSkill;
		bool valueOrDefault = ((disableExploreSkill2 != null) ? disableExploreSkill2.IsComplementary : ((bool?)null)) == true;
		MotorcycleHookDetectRestriction motorcycleHookDetectRestriction = CharacterExploreModel.Instance.MotorcycleHookDetectRestriction;
		string reason = "SetSkillRestrictByDisableSectionalSkillOption";
		motorcycleHookDetectRestriction.SetDisabled(disabled: false, reason);
		EExploreSkillType[] levelOperationRestrictExploreSkillTypes = ExploreSkillFlagDefine.levelOperationRestrictExploreSkillTypes;
		foreach (EExploreSkillType val in levelOperationRestrictExploreSkillTypes)
		{
			bool flag = list?.Contains(val) ?? false;
			bool flag2 = (valueOrDefault ? flag : (!flag));
			if (motorcycleHookDetectRestriction.CanHandleSkillId((int)val))
			{
				motorcycleHookDetectRestriction.SetDisabledBySkillId((int)val, !flag2, reason);
			}
			else
			{
				ExploreSkillFlagModel.Instance.SetExploreSkillFlagEnable(val, flag2);
			}
		}
		bool flag3 = list?.Contains((EExploreSkillType)210015) ?? false;
		bool enable = (valueOrDefault ? flag3 : (!flag3));
		LevelFuncFlagModel.Instance.SetFuncFlagEnable(ELevelFuncFlagId.TempTeleporterPlacement, enable);
		SetSwitchTeamRoleRestrict(skillOption.DisableSwitchRole == true, skillOption.TeamDisplayMode.GetValueOrDefault());
		HashSet<int> hashSet = new HashSet<int>();
		IDisableBattleSkillOptions disableBattleSkill = skillOption.DisableBattleSkill;
		if (disableBattleSkill != null && disableBattleSkill.IsDisableCharacterSkill == true)
		{
			AddDisableCharacterSectionalSkillsToSet(new IDisableCharacterSectionalSkillOption
			{
				DisableJump = true,
				DisableShowClimb = true,
				DisableAttack = true,
				DisableDodge = true,
				DisableSkill1 = true,
				DisableUltimateSkill = true,
				DisableSwitchRole1 = true,
				DisableSwitchRole2 = true,
				DisableSwitchRole3 = true,
				DisableLock = true,
				DisableAim = true
			}, hashSet);
		}
		IDisableBattleSkillOptions disableBattleSkill2 = skillOption.DisableBattleSkill;
		if (disableBattleSkill2 != null && disableBattleSkill2.IsDisablePhantomSkill == true)
		{
			hashSet.Add(9);
		}
		IDisableBattleSkillOptions disableBattleSkill3 = skillOption.DisableBattleSkill;
		if (((disableBattleSkill3 != null) ? disableBattleSkill3.IsDisableCharacterSectionalSkill : null) != null)
		{
			AddDisableCharacterSectionalSkillsToSet(skillOption.DisableBattleSkill.IsDisableCharacterSectionalSkill, hashSet);
		}
		if (!skillOption.DisplayMode.HasValue || (int)skillOption.DisplayMode.GetValueOrDefault() == 2)
		{
			SetBattleUiRestrictByUiChildType(SkillButtonUiChildTypeList, null);
			if (hashSet.Count <= 0)
			{
				BattleInputModel.Instance.SetAllInputEnable(enable: true, EBattleInputReason.LevelEvent);
			}
			else
			{
				BattleInputModel.Instance.SetAllInputEnableWithIgnoreSet(enable: true, hashSet, EBattleInputReason.LevelEvent);
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)40, "[OperationRestrictUtils.SetSkillRestrictByDisableSectionalSkillOption] 配置出错", new ReadOnlySpan<(string, object)>(("SkillOption", (object)skillOption)));
		}
	}

	private void AddDisableCharacterSectionalSkillsToSet(IDisableCharacterSectionalSkillOption sectionalSkillOption, HashSet<int> disableInputAction)
	{
		if (sectionalSkillOption.DisableJump == true)
		{
			disableInputAction.Add(1);
		}
		if (sectionalSkillOption.DisableShowClimb == true)
		{
			disableInputAction.Add(2);
		}
		if (sectionalSkillOption.DisableAttack == true)
		{
			disableInputAction.Add(4);
		}
		if (sectionalSkillOption.DisableDodge == true)
		{
			disableInputAction.Add(5);
		}
		if (sectionalSkillOption.DisableSkill1 == true)
		{
			disableInputAction.Add(6);
		}
		if (sectionalSkillOption.DisableUltimateSkill == true)
		{
			disableInputAction.Add(8);
		}
		if (sectionalSkillOption.DisableExploreInput == true)
		{
			disableInputAction.Add(7);
		}
		if (sectionalSkillOption.DisableSwitchRole1 == true)
		{
			disableInputAction.Add(10);
		}
		if (sectionalSkillOption.DisableSwitchRole2 == true)
		{
			disableInputAction.Add(11);
		}
		if (sectionalSkillOption.DisableSwitchRole3 == true)
		{
			disableInputAction.Add(12);
		}
		if (sectionalSkillOption.DisableLock == true)
		{
			disableInputAction.Add(13);
		}
		if (sectionalSkillOption.DisableAim == true)
		{
			disableInputAction.Add(14);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		OperationRestrictUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static OperationRestrictUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

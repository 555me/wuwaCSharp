using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.TabView;

public class RoleAttributeTabView : UiTabViewBase
{
	private enum ERoleAttributeTabViewDefine
	{
		DetailButton,
		LevelUpButton,
		ExpText,
		ExpImage,
		BreakLevelText,
		AttributeItem,
		MaxLevelText,
		LevelText,
		ElementText,
		ElementTexture,
		StarRoot,
		RoleNameText,
		AttributeRootItem,
		TrialRootItem,
		BtnTeaching,
		BreakthroughButton,
		RoleChangeButton,
		RoleTagRoot,
		RoleTagItem,
		RoleTagButton,
		RoleBreakPreviewButton,
		RoleSkinButton,
		RoleSkinRedDot,
		RoleChangeRedDot,
		TrialRoleIcon,
		TrialRoleTxt,
		BgElementTexture,
		MaxSpriteItem
	}

	private ERoleState RoleState;

	private ButtonItem? LevelUpButtonItem;

	private ButtonItem? BreakthroughButtonItem;

	protected RoleViewAgent? RoleViewAgent;

	protected RoleDataBase? RoleInstance;

	protected List<AttributeItem> AttributeItemList = new List<AttributeItem>();

	protected IRoleSystemUiParams? RoleSystemUiParams;

	private GenericLayout<StarItem, IStarItemData>? StarLayout;

	private GenericLayout<RoleTagSmallIconItem, int>? RoleTagLayout;

	private TsUiSceneRoleActor? SceneRoleActor;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIText)),
			(6, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIHorizontalLayout)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIButtonComponent)),
			(17, typeof(UUIHorizontalLayout)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIButtonComponent)),
			(20, typeof(UUIButtonComponent)),
			(21, typeof(UUIButtonComponent)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUISprite)),
			(25, typeof(UUIText)),
			(26, typeof(UUITexture)),
			(27, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(DetailClick)),
			(14, new Action(TeachClick)),
			(16, new Action(RoleChangeClick)),
			(19, new Action(RoleTagClick)),
			(21, new Action(OnRoleSkinClick))
		};
	}

	protected void DetailClick()
	{
		UpdateAttrList();
	}

	protected void LevelUpClick(int _)
	{
		RoleViewViewModel viewModel = new RoleViewViewModel(RoleInstance.GetRoleId(), isNeedLoadRole: false);
		RoleController.Instance.OpenRoleViewByViewModel(EUiViewName.RoleLevelUpView, viewModel);
	}

	protected void BreakthroughClick(int _)
	{
		RoleViewViewModel viewModel = new RoleViewViewModel(RoleInstance.GetRoleId(), isNeedLoadRole: false);
		RoleController.Instance.OpenRoleViewByViewModel(EUiViewName.RoleBreachView, viewModel);
	}

	protected void RoleChangeClick()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsById("InstanceDungeonShieldViewCantOpen");
			return;
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.DirectTrainMakeRoleChange, value: true);
		UUIItem? item = GetItem(23);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UiManager.Instance.OpenView(EUiViewName.RoleElementView, RoleViewAgent);
	}

	protected void RoleTagClick()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = RoleInstance.GetRoleConfig();
		int[] roleTagByRoleInfo = RoleModel.Instance.GetRoleTagByRoleInfo(roleConfig);
		UiManager.Instance.OpenView(EUiViewName.RoleTagDetailView, roleTagByRoleInfo);
	}

	protected void OnRoleSkinClick()
	{
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		SkinController.Instance.SkipToSkinView(curSelectRoleId, EUiTabViewName.RoleSkinTabView, needLoadRole: false);
	}

	protected void TeachClick()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("RoleGuideNotice01");
			return;
		}
		if (FormationDataController.Instance.GlobalIsInFight)
		{
			GenericPromptController.Instance.ShowPromptByCode("RoleGuideNotice06");
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			GenericPromptController.Instance.ShowPromptByCode("RoleGuideNotice05");
			return;
		}
		int roleId = RoleViewAgent.GetCurSelectRoleId();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo value = roleConfig.Value;
		string roleName = instance.GetRoleName(value.Name);
		value = roleConfig.Value;
		int dungeonId = value.RoleGuide;
		if (dungeonId == 0)
		{
			GenericPromptController.Instance.ShowPromptByCode("RoleGuideNotice02", roleName);
			return;
		}
		if (InstanceDungeonController.Instance.IsForbidDungeon(dungeonId))
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleTeachTip);
		confirmBoxDataNew.SetTextArgs(roleName);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeon value2 = InstanceDungeonConfig.Instance.GetConfig(dungeonId).Value;
			int fightFormationId = value2.FightFormationId;
			Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
			object obj;
			if (!fightFormationConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				FightFormation valueOrDefault = fightFormationConfig.GetValueOrDefault();
				obj = valueOrDefault.AutoRole();
			}
			int[] array = (int[])obj;
			if ((array?.Length ?? 0) > 0)
			{
				List<int> list = new List<int>();
				int[] array2 = array;
				foreach (int id in array2)
				{
					list.Add(RoleConfig.Instance.GetTrialRoleIdConfigByGroupId(id));
				}
				RoleTeachEnterCtx val = RoleTeachEnterCtx.Create();
				val.RoleId = roleId;
				InstanceDungeonModel.Instance.InstanceEnterContentText.RoleTeachCtx = val;
				UniTaskExtensions.Forget<bool>(InstanceDungeonController.Instance.PrewarTeamFightRequest(dungeonId, list));
			}
			else
			{
				Log.Instance.Error((ELogModule)63, (ELogAuthor)44, "未配置出战人物", default(ReadOnlySpan<(string, object)>));
			}
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected override void OnStart()
	{
		RoleViewAgent = ExtraParams as RoleViewAgent;
		if (RoleViewAgent == null)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)59, "RoleViewAgent为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RoleAttributeTabView")));
			return;
		}
		RoleSystemUiParams = RoleViewAgent.GetRoleSystemUiParams();
		SceneRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		RoleState = ERoleState.NoRole;
		LevelUpButtonItem = new ButtonItem(GetItem(1));
		BreakthroughButtonItem = new ButtonItem(GetItem(15));
		LevelUpButtonItem.SetFunction(LevelUpClick);
		BreakthroughButtonItem.SetFunction(BreakthroughClick);
		SetButtonUiActive(20, value: false);
		InitAttributeItemList();
		StarLayout = new GenericLayout<StarItem, IStarItemData>((UUILayoutBase)(object)GetHorizontalLayout(10), InitStarItem);
		RoleTagLayout = new GenericLayout<RoleTagSmallIconItem, int>((UUILayoutBase)(object)GetHorizontalLayout(17), InitRoleTagItem);
	}

	private StarItem InitStarItem()
	{
		return new StarItem();
	}

	private RoleTagSmallIconItem InitRoleTagItem()
	{
		return new RoleTagSmallIconItem();
	}

	private void InitAttributeItemList()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleAttributeDisplay6");
		UUIItem item = GetItem(12);
		UUIItem item2 = GetItem(5);
		UUIItem val = null;
		int count = intArrayConfig.Count;
		for (int i = 0; i < count; i++)
		{
			val = ((i != 0) ? LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)item) : item2);
			int id = intArrayConfig[i];
			AttributeItem attributeItem = new AttributeItem();
			attributeItem.CreateThenShowByActor(((UActorComponent)val).GetOwner());
			attributeItem.UpdateParam(id, isRatio: false);
			if (count > 2 && i % 2 == 0)
			{
				attributeItem.SetBgActive(bActive: true);
			}
			else
			{
				attributeItem.SetBgActive(bActive: false);
			}
			AttributeItemList.Add(attributeItem);
		}
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleInfoUpdate, OnRoleInfoUpdate);
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, ChangeRoleEvent);
		EventSystem.Instance.Add<int, int, int>(EEventName.RoleLevelUp, OnRoleLevelUp);
		EventSystem.Instance.Add<int>(EEventName.ActiveRole, ActiveRoleEvent);
		EventSystem.Instance.Add(EEventName.RoleRefreshName, (Action)RefreshNameEvent);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleInfoUpdate, (Delegate)new Action<int>(OnRoleInfoUpdate));
		EventSystem.Instance.Remove(EEventName.RoleSystemChangeRole, (Delegate)new Action<int>(ChangeRoleEvent));
		EventSystem.Instance.Remove(EEventName.RoleLevelUp, (Delegate)new Action<int, int, int>(OnRoleLevelUp));
		EventSystem.Instance.Remove(EEventName.ActiveRole, (Delegate)new Action<int>(ActiveRoleEvent));
		EventSystem.Instance.Remove(EEventName.RoleRefreshName, (Action)RefreshNameEvent);
	}

	private void ChangeRoleEvent(int roleId)
	{
		RoleInstance = RoleModel.Instance.GetRoleDataById(roleId);
		EventSystem.Instance.Emit(EEventName.RoleSkinRedDotRefresh, roleId);
		PlayMontageStartWithReLoop();
		UpdateRoleInfo();
		UpdateTeachBtn();
	}

	private void UpdateTeachBtn()
	{
		LevelUpButtonItem.BindRedDot(ERedDotName.RoleAttributeTabLevelUp, RoleInstance.GetDataId());
		BreakthroughButtonItem.BindRedDot(ERedDotName.RoleAttributeTabBreakUp, RoleInstance.GetDataId());
		RedDotController.Instance.BindRedDot(ERedDotName.RoleSkin, GetItem(22), null, RoleInstance.GetDataId());
		if (RoleSystemUiParams.TeachBtn)
		{
			bool flag = RoleInstance.IsTrialRole();
			bool flag2 = FunctionModel.Instance.IsShow(10043);
			bool flag3 = FunctionModel.Instance.IsOpen(10043);
			if (flag2 & flag3)
			{
				((ULGUIBehaviour)GetButton(14)).GetRootComponent().SetUIActive(!flag);
			}
			else
			{
				((ULGUIBehaviour)GetButton(14)).GetRootComponent().SetUIActive(false);
			}
		}
		else
		{
			((ULGUIBehaviour)GetButton(14)).GetRootComponent().SetUIActive(false);
		}
	}

	private void OnRoleInfoUpdate(int roleId)
	{
		UpdateRoleInfo();
	}

	private void OnRoleLevelUp(int i, int i1, int arg3)
	{
		UpdateRoleInfo();
	}

	private void ActiveRoleEvent(int i)
	{
		PlayModelEffect();
	}

	private void RefreshNameEvent()
	{
		UpdateRename();
	}

	protected void PlayModelEffect()
	{
		UiRoleUtils.PlayRoleLevelUpEffect(SceneRoleActor);
	}

	private void UpdateAttrList()
	{
		UiManager.Instance.OpenView(EUiViewName.RoleAttributeDetailView, RoleInstance.GetShowAttrList());
	}

	private void UpdateRoleLevel()
	{
		SetRoleLevelUpState();
		RoleLevelData levelData = RoleInstance.GetLevelData();
		if (RoleState == ERoleState.MaxLevel || RoleState == ERoleState.NoRole)
		{
			GetText(2).SetText("", true);
			GetItem(27).SetUIActive(true);
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(2), "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				levelData.GetExp(),
				levelData.GetCurrentMaxExp()
			}));
			GetItem(27).SetUIActive(false);
		}
		double num = ((RoleState == ERoleState.MaxLevel || RoleState == ERoleState.NoRole) ? 1.0 : levelData.GetExpPercentage());
		GetSprite(3).SetFillAmount((float)num);
		UUIText text = GetText(6);
		LguiUtil.Instance.SetLocalTextNew(text, "Level_Text_New_Suffix", new _003C_003Ez__ReadOnlySingleElementList<object>(levelData.GetCurrentMaxLevel()));
	}

	private void UpdateRoleBreakLevel()
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		RoleLevelData levelData = RoleInstance.GetLevelData();
		int breachLevel = levelData.GetBreachLevel();
		string text = TextConfig.Instance.GetTextById("RoleBreakLevel")?.Replace("%s", "[" + breachLevel + "]");
		if (text != null)
		{
			GetText(4).SetText(text, true);
		}
		int maxBreachLevel = levelData.GetMaxBreachLevel();
		IStarItemData[] array = new IStarItemData[maxBreachLevel];
		for (int i = 0; i < maxBreachLevel; i++)
		{
			StarItemData starItemData = new StarItemData
			{
				StarOnActive = (i < breachLevel),
				StarOffActive = (i >= breachLevel),
				StarNextActive = false,
				StarLoopActive = false,
				PlayLoopSequence = false,
				PlayActivateSequence = false
			};
			array[i] = starItemData;
		}
		StarLayout.RefreshByData(new List<IStarItemData>(array));
		int num = ((RoleState == ERoleState.NoRole) ? levelData.GetRoleMaxLevel() : levelData.GetLevel());
		LguiUtil.Instance.SetLocalTextNew(GetText(7), "Level_Text_New", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		Nullable elementInfo = RoleInstance.GetElementInfo();
		ElementInfo value = elementInfo.Value;
		string icon = value.Icon;
		UUITexture? texture = GetTexture(9);
		RoleInfo roleConfig = RoleInstance.GetRoleConfig();
		SetElementIcon(icon, texture, roleConfig.ElementId, EUiViewName.RoleRootView);
		value = elementInfo.Value;
		string icon2 = value.Icon;
		UUITexture? texture2 = GetTexture(26);
		roleConfig = RoleInstance.GetRoleConfig();
		SetElementIcon(icon2, texture2, roleConfig.ElementId, EUiViewName.RoleRootView);
		ElementInfoConfig instance = ElementInfoConfig.Instance;
		value = elementInfo.Value;
		string elementInfoLocalName = instance.GetElementInfoLocalName(value.Name);
		GetText(8).SetText(elementInfoLocalName, true);
	}

	private void UpdateRoleTag()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		int[] roleTagByRoleInfo = RoleModel.Instance.GetRoleTagByRoleInfo(RoleInstance.GetRoleConfig());
		RoleTagLayout.RefreshByData(new List<int>(roleTagByRoleInfo));
	}

	private void UpdateRoleInfo()
	{
		UpdateRoleLevel();
		UpdateButtonState();
		UpdateRoleBreakLevel();
		UpdateRename();
		UpdateAttribute();
		UpdateTrial();
		UpdateRoleChangeButton();
		UpdateRoleTag();
		UpdateRoleSkinButton();
	}

	private void UpdateRoleChangeButton()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		RoleDataBase? curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		bool flag = MainRoleController.Instance.IsMainRole(curSelectRoleId);
		bool flag2 = curSelectRoleData.IsTrialRole();
		int? roleElementTransferFunctionId = RoleConfig.Instance.GetRoleElementTransferFunctionId();
		bool flag3 = FunctionModel.Instance.IsOpen(roleElementTransferFunctionId.Value);
		bool flag4 = GameModeController.Instance.IsInInstance();
		bool flag5 = RoleDefine.RoleViewSourceHideRoleChange[RoleViewAgent.Source];
		bool flag6 = (flag & flag3) && !flag4 && !flag2 && !flag5;
		((ULGUIBehaviour)GetButton(16)).RootUIComp.Get().SetUIActive(flag6);
		UUIItem? item = GetItem(23);
		if (item != null)
		{
			item.SetUIActive(flag6 && !LocalStorage.GetPlayer(ELocalStoragePlayerKey.DirectTrainMakeRoleChange, defaultValue: false));
		}
	}

	private void UpdateRoleSkinButton()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = RoleViewAgent.GetCurSelectRoleData().IsTrialRole();
		((ULGUIBehaviour)GetButton(21)).RootUIComp.Get().SetUIActive(!flag);
	}

	private void UpdateRename()
	{
		GetText(11).SetText(RoleInstance.GetName(), true);
	}

	private void UpdateTrial()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		bool flag = RoleInstance.IsTrialRole();
		GetItem(13).SetUIActive(flag);
		if (flag)
		{
			int trialRoleId = (RoleInstance as RoleRobotData).GetTrialRoleId();
			string trailRoleLabelIconById = RoleUtils.GetTrailRoleLabelIconById(trialRoleId);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(trailRoleLabelIconById);
			SetSpriteByPath(resourcePath, GetSprite(24), setSize: false);
			ETrialRoleType trialRoleType = RoleUtils.GetTrialRoleType(trialRoleId);
			FColor color = FColor.FromHex(RoleDefine.trialRoleHexColor.TryGetValue(trialRoleType, out string value) ? value : RoleDefine.trialRoleHexColor[ETrialRoleType.NormalTrial]);
			UUIText? text = GetText(25);
			if (text != null)
			{
				((UUIItem)text).SetColor(color);
			}
			if (RoleViewAgent.Source == ERoleViewSource.WheelTower)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(25), "WheelTower_Template_Role");
			}
		}
	}

	protected void UpdateButtonState()
	{
		if (RoleInstance.IsTrialRole())
		{
			LevelUpButtonItem.SetActive(visibility: false);
			BreakthroughButtonItem.SetActive(visibility: false);
			return;
		}
		string id = "RoleMaxLevelPreview";
		LevelUpButtonItem.SetActive(RoleState != ERoleState.NoRole && RoleState != ERoleState.CanBreakthrough);
		if (RoleState != ERoleState.NoRole)
		{
			if (RoleState == ERoleState.MaxLevel)
			{
				id = "RoleReachMaxLevel";
			}
			else if (RoleState == ERoleState.CanBreakthrough)
			{
				id = "RoleBreakup";
			}
			else if (RoleState == ERoleState.CanLevelUp)
			{
				id = "RoleLevelUp";
			}
			string textById = TextConfig.Instance.GetTextById(id);
			LevelUpButtonItem.SetText(textById);
			LevelUpButtonItem.SetEnableClick(RoleState != ERoleState.MaxLevel);
		}
		BreakthroughButtonItem.SetActive(RoleState != ERoleState.NoRole && RoleState == ERoleState.CanBreakthrough);
		string textById2 = TextConfig.Instance.GetTextById("RoleBreakup");
		BreakthroughButtonItem.SetText(textById2);
	}

	protected void SetRoleLevelUpState()
	{
		RoleLevelData levelData = RoleInstance.GetLevelData();
		if (levelData.GetRoleIsMaxLevel())
		{
			RoleState = ERoleState.MaxLevel;
		}
		else if (levelData.GetRoleNeedBreakUp())
		{
			RoleState = ERoleState.CanBreakthrough;
		}
		else
		{
			RoleState = ERoleState.CanLevelUp;
		}
	}

	protected void PlayMontageStart()
	{
		bool instantAttributeBlend = RoleUtils.NeedInstantAttributeBlend(RoleInstance.GetRoleId());
		RoleController.Instance.SetInstantAttributeBlend(instantAttributeBlend);
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform);
	}

	protected void PlayMontageStartWithReLoop()
	{
		bool instantAttributeBlend = RoleUtils.NeedInstantAttributeBlend(RoleInstance.GetRoleId());
		RoleController.Instance.SetInstantAttributeBlend(instantAttributeBlend);
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform, reLoop: false, reLoopFromLoopToStart: true);
	}

	protected void UpdateAttribute()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleAttributeDisplay6");
		for (int i = 0; i < AttributeItemList.Count; i++)
		{
			AttributeItem attributeItem = AttributeItemList[i];
			int id = intArrayConfig[i];
			float showAttributeValueById = RoleInstance.GetShowAttributeValueById(id);
			attributeItem.SetCurrentValue(showAttributeValueById);
			attributeItem.SetActive(visibility: true);
		}
	}

	protected override void OnBeforeShow()
	{
		RoleInstance = RoleViewAgent.GetCurSelectRoleData();
		UpdateRoleInfo();
		UpdateTeachBtn();
		LevelUpButtonItem.BindRedDot(ERedDotName.RoleAttributeTabLevelUp, RoleInstance.GetDataId());
	}

	protected override void OnAfterShow()
	{
		PlayMontageStart();
	}

	protected override void OnBeforeHide()
	{
		LevelUpButtonItem.UnBindRedDot();
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RoleSkin);
	}

	protected override void OnBeforeDestroy()
	{
		foreach (AttributeItem attributeItem in AttributeItemList)
		{
			attributeItem.Destroy();
		}
		AttributeItemList.Clear();
		LevelUpButtonItem = null;
	}
}

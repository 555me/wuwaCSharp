using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Data.Fight.UI;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PanelQteController : UiControllerBase
{
	private readonly int[] _disableInputTagIds = new int[9]
	{
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止大招"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止闪避"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象1"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止跳跃"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攀爬"],
		GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象2"],
		GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]
	};

	private static PanelQteController? _Instance;

	public static PanelQteController Instance => _Instance;

	public int StartAnimNotifyQte(int qteId, USkeletalMeshComponent meshComp, long? preMessageId)
	{
		if (!CheckCanStartQte())
		{
			return -1;
		}
		PanelQteContext panelQteContext = new PanelQteContext();
		panelQteContext.QteId = qteId;
		panelQteContext.PreMessageId = preMessageId;
		panelQteContext.Source = EPanelQteSource.AnimNotify;
		panelQteContext.SourceMeshComp = meshComp;
		panelQteContext.SourceActor = ((UActorComponent)meshComp).GetOwner();
		return StartQte(panelQteContext);
	}

	public int StartBuffQte(int qteId, long buffId, int buffHandleId, Entity? buffOwner, long? preMessageId)
	{
		if (!CheckCanStartQte())
		{
			return -1;
		}
		if (buffOwner == null || ((ObjectBase)buffOwner).Id != Global.BaseCharacter?.EntityId)
		{
			return -1;
		}
		PanelQteContext panelQteContext = new PanelQteContext();
		panelQteContext.QteId = qteId;
		panelQteContext.Source = EPanelQteSource.Buff;
		panelQteContext.PreMessageId = preMessageId;
		panelQteContext.SourceBuffId = buffId;
		panelQteContext.SourceBuffHandleId = buffHandleId;
		panelQteContext.SourceActor = buffOwner.GetComponent<BaseActorComponent>()?.Owner;
		panelQteContext.SourceEntityHandle = CharacterModel.Instance.GetHandleByEntity(buffOwner);
		panelQteContext.IsInitSourceEntity = true;
		return StartQte(panelQteContext);
	}

	public int StartLevelSequenceQte(int qteId, AActor actor)
	{
		if (!CheckCanStartQte())
		{
			return -1;
		}
		PanelQteContext panelQteContext = new PanelQteContext();
		panelQteContext.QteId = qteId;
		panelQteContext.Source = EPanelQteSource.LevelSequence;
		panelQteContext.SourceActor = actor;
		return StartQte(panelQteContext);
	}

	public int StartLevelEventQte(int qteId)
	{
		if (!CheckCanStartQte())
		{
			return -1;
		}
		PanelQteContext panelQteContext = new PanelQteContext();
		panelQteContext.QteId = qteId;
		panelQteContext.Source = EPanelQteSource.LevelEvent;
		return StartQte(panelQteContext);
	}

	public bool StopQte(int handleId, bool bForce = false)
	{
		if (!PanelQteModel.Instance.StopQte(handleId))
		{
			return false;
		}
		PanelQteModel instance = PanelQteModel.Instance;
		if (instance.IsHideAllBattleUi)
		{
			BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.PanelQte);
			instance.IsHideAllBattleUi = false;
		}
		else
		{
			int[] hideBattleUiChildren = instance.HideBattleUiChildren;
			if (hideBattleUiChildren != null)
			{
				List<EBattleUiChild> list = new List<EBattleUiChild>();
				int[] array = hideBattleUiChildren;
				foreach (int item in array)
				{
					list.Add((EBattleUiChild)item);
				}
				BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.PanelQte, list, bVisible: true);
				instance.HideBattleUiChildren = null;
			}
		}
		if (instance.DisableFightInput)
		{
			BaseTagComponent baseTagComponent = null;
			BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
			if (curRoleData?.EntityHandle == instance.CurRoleEntity)
			{
				baseTagComponent = curRoleData.GameplayTagComponent;
			}
			else
			{
				EntityHandle? curRoleEntity = instance.CurRoleEntity;
				object obj;
				if (curRoleEntity == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = curRoleEntity.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
				}
				baseTagComponent = (BaseTagComponent)obj;
			}
			if (baseTagComponent != null)
			{
				int[] array = _disableInputTagIds;
				foreach (int value in array)
				{
					baseTagComponent.RemoveTag(value);
				}
			}
			else
			{
				Log.Instance.Error((ELogModule)199, (ELogAuthor)17, "界面qte结束时，场上角色已经被销毁了", default(ReadOnlySpan<(string, object)>));
			}
			instance.CurRoleEntity = null;
			instance.DisableFightInput = false;
		}
		EventSystem.Instance.Emit(EEventName.PanelQteEnd, handleId, PanelQteModel.Instance.IsQteSuccess());
		if (!bForce)
		{
			PanelQteModel.Instance.HandleResult();
		}
		return true;
	}

	private bool CheckCanStartQte()
	{
		if (PanelQteModel.Instance.IsInQte == true)
		{
			return false;
		}
		if (!GameModeModel.Instance.WorldDone)
		{
			return false;
		}
		if (BattleUiModel.Instance.GetCurRoleData() == null)
		{
			return false;
		}
		return true;
	}

	private int StartQte(PanelQteContext context)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		SPanelQte panelQteConfig = PanelQteModel.Instance.GetPanelQteConfig(context.QteId);
		if ((UnrealScriptStructProxy)(object)panelQteConfig == (UnrealScriptStructProxy)null)
		{
			return -1;
		}
		context.Config = panelQteConfig;
		PanelQteModel instance = PanelQteModel.Instance;
		int num = instance.StartQte(context);
		int num2 = TEnumAsByte<AkiClient.Game.Aki.Data.Fight.UI.EPanelQteViewType>.op_Implicit(context.Config.ViewType);
		switch (num2)
		{
		case 0:
			if (UiManager.Instance.IsViewOpen(EUiViewName.FrozenQteView))
			{
				UiManager.Instance.CloseView(EUiViewName.FrozenQteView);
			}
			UiManager.Instance.OpenView(EUiViewName.FrozenQteView, num);
			break;
		case 1:
			if (UiManager.Instance.IsViewOpen(EUiViewName.InteractQteView))
			{
				UiManager.Instance.CloseView(EUiViewName.InteractQteView);
			}
			UiManager.Instance.OpenView(EUiViewName.InteractQteView, num);
			instance.DisableFightInput = true;
			break;
		case 2:
			context.BuffIndex = (int)Math.Floor(MathUtils.Instance.Random.NextDouble() * (double)panelQteConfig.MaxSuccessCount);
			if (UiManager.Instance.IsViewOpen(EUiViewName.YouHuQteView))
			{
				UiManager.Instance.CloseView(EUiViewName.YouHuQteView);
			}
			UiManager.Instance.OpenView(EUiViewName.YouHuQteView, num);
			break;
		case 3:
			if (UiManager.Instance.IsViewOpen(EUiViewName.FreeRunningQteView))
			{
				UiManager.Instance.CloseView(EUiViewName.FreeRunningQteView);
			}
			UiManager.Instance.OpenView(EUiViewName.FreeRunningQteView, num);
			instance.DisableFightInput = true;
			break;
		default:
			Log.Instance.Error((ELogModule)199, (ELogAuthor)17, "QTE界面类型没有实现", new ReadOnlySpan<(string, object)>(("", (object)num2)));
			break;
		}
		if (panelQteConfig.HideAllBattleUi)
		{
			instance.IsHideAllBattleUi = true;
			BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.PanelQte, new _003C_003Ez__ReadOnlySingleElementList<EBattleUiChild>(EBattleUiChild.PanelQTE));
		}
		else
		{
			instance.IsHideAllBattleUi = false;
			int num3 = panelQteConfig.HideUIElement.Num();
			if (num3 > 0)
			{
				List<EBattleUiChild> list = new List<EBattleUiChild>();
				List<int> list2 = new List<int>();
				for (int i = 0; i < num3; i++)
				{
					int item = (int)TEnumAsByte<EBattleUIChild>.op_Implicit(panelQteConfig.HideUIElement.Get(i));
					list.Add((EBattleUiChild)item);
					list2.Add(item);
				}
				BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.PanelQte, list, bVisible: false);
				instance.HideBattleUiChildren = list2.ToArray();
			}
			else
			{
				instance.HideBattleUiChildren = null;
			}
		}
		if (instance.DisableFightInput)
		{
			BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
			if (curRoleData != null)
			{
				EntityHandle entityHandle = curRoleData.EntityHandle;
				BaseTagComponent gameplayTagComponent = curRoleData.GameplayTagComponent;
				if (gameplayTagComponent != null)
				{
					int[] disableInputTagIds = _disableInputTagIds;
					foreach (int value in disableInputTagIds)
					{
						gameplayTagComponent.AddTag(value);
					}
					instance.CurRoleEntity = entityHandle;
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.PanelQteStart, num);
		return num;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(EEventName.OnTeamLivingStateChange, OnTeamLivingStateChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnTeamLivingStateChange, (Delegate)new Action<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(OnTeamLivingStateChange));
	}

	private void OnTeamLivingStateChange(bool isMyTeam, ETeamGroupType groupType, ETeamLivingState state, ETeamLivingState oldState)
	{
		if (isMyTeam && groupType == ETeamGroupType.Battle && state == ETeamLivingState.Dead)
		{
			PanelQteContext context = PanelQteModel.Instance.GetContext();
			if (context != null && context.QteHandleId != 0)
			{
				StopQte(context.QteHandleId, bForce: true);
			}
		}
	}

	public static PanelQteController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new PanelQteController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PanelQteController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

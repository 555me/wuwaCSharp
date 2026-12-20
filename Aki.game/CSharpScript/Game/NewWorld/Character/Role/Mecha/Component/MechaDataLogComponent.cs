using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;
using Google.Protobuf;

namespace CSharpScript.Game.NewWorld.Character.Role.Mecha.Component;

public class MechaDataLogComponent : EntityComponent
{
	[StaticVariableRuleIgnore]
	private static Dictionary<int, bool> CachedTrickSkillIds = new Dictionary<int, bool>();

	private CharacterSkillComponent? CharacterSkillComponent;

	private RoleTagComponent? RoleTagComponent;

	private CharacterActorComponent? CharacterActorComponent;

	private CreatureDataComponent? CreatureDataComponent;

	private List<ITagTask> TagTasks = new List<ITagTask>();

	private int MoveMode;

	private int AirMode;

	private float HoverMoveDistance;

	private float FlyMoveDistance;

	private float InAirLiftDistance;

	private float UnderwaterDescentDistance;

	private bool MoveDataDirty;

	private float LastReportTime;

	private bool NeedReport;

	private readonly Vector LastMoveLocation = Vector.Create();

	private bool HasMoveLocationSample;

	private bool IsTeleporting;

	private bool NeedResetMoveLocationSample;

	private bool IsCurrentControlledMechaCache;

	private int RecordingModelId;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		bool result = ((EntityComponent)this).OnStart();
		CharacterSkillComponent = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		RoleTagComponent = ((EntityComponent)this).Entity.GetComponent<RoleTagComponent>();
		CharacterActorComponent = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		CreatureDataComponent = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		NeedReport = CharacterActorComponent?.IsRoleAndCtrlByMe ?? false;
		if (!NeedReport)
		{
			return result;
		}
		RecordingModelId = GetEquippedModelId();
		ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行"], OnMoveModeChange);
		ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲悬浮"], OnMoveModeChange);
		ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"], OnAirModeChange);
		RefreshCurMoveMode();
		RefreshAirMode();
		LastReportTime = GetCurTime();
		EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnCharSkillBegin);
		EventSystem.Instance.AddWithTarget<bool>(((EntityComponent)this).Entity, EEventName.TeleportStartEntity, OnTeleportStart);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.MechaDiyEquippedChange, (Action)OnMechaDiyEquippedChange);
		RefreshCurrentControlledMechaCache();
		return result;
	}

	protected float GetCurTime()
	{
		return (float)Time.Instance.FlowTime;
	}

	private static int GetEquippedModelId()
	{
		return MechaSystemModel.Instance.GetDiyData().GetModelEquipped();
	}

	private void OnMechaDiyEquippedChange()
	{
		int equippedModelId = GetEquippedModelId();
		if (equippedModelId != RecordingModelId)
		{
			ReportMoveData();
			ResetMoveData();
			RecordingModelId = equippedModelId;
			LastReportTime = GetCurTime();
		}
	}

	protected override bool OnClear()
	{
		ReportMoveData();
		ResetMoveData();
		ResetMoveLocationSample();
		CharacterSkillComponent = null;
		RoleTagComponent = null;
		CharacterActorComponent = null;
		CreatureDataComponent = null;
		foreach (ITagTask tagTask in TagTasks)
		{
			tagTask.EndTask();
		}
		TagTasks.Clear();
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharUseSkill, (Delegate)new Action<int, int, bool>(OnCharSkillBegin));
		EventSystem.Instance.RemoveWithTarget<bool>(((EntityComponent)this).Entity, EEventName.TeleportStartEntity, OnTeleportStart);
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Remove(EEventName.MechaDiyEquippedChange, (Action)OnMechaDiyEquippedChange);
		RecordingModelId = 0;
		return ((EntityComponent)this).OnClear();
	}

	private void ListenForTagAddOrRemove(int? tagId, BaseTagComponent.TTagSwitchedCallback callback)
	{
		if (tagId.HasValue && RoleTagComponent != null)
		{
			ITagTask tagTask = RoleTagComponent.ListenForTagAddOrRemove(tagId, callback);
			if (tagTask != null)
			{
				TagTasks.Add(tagTask);
			}
		}
	}

	private bool IsMechaTrickSkill(int skillId)
	{
		if (CachedTrickSkillIds.ContainsKey(skillId))
		{
			return CachedTrickSkillIds[skillId];
		}
		bool flag = IsMechaTrickSkillImpl(skillId);
		CachedTrickSkillIds[skillId] = flag;
		return flag;
	}

	private bool IsMechaTrickSkillImpl(int skillId)
	{
		Skill skill = CharacterSkillComponent?.GetSkill(skillId);
		if (skill == null)
		{
			return false;
		}
		foreach (int skillTagId in skill.SkillTagIds)
		{
			if (GameplayTagUtils.IsChildTag(skillTagId, GameplayTagDefine.EGameplayTagId["角色.机甲通用.特技"]))
			{
				return true;
			}
		}
		return false;
	}

	private void OnCharSkillBegin(int entityId, int skillId, bool isAutonomousProxy)
	{
		if (isAutonomousProxy && CharacterSkillComponent?.GetSkill(skillId) != null && IsMechaTrickSkill(skillId))
		{
			MechaUseTrickSkillLogData mechaUseTrickSkillLogData = new MechaUseTrickSkillLogData();
			mechaUseTrickSkillLogData.i_model_id = GetEquippedModelId();
			mechaUseTrickSkillLogData.i_skill_id = skillId;
			mechaUseTrickSkillLogData.f_pos_x = (float)CharacterActorComponent.ActorLocationProxy.X;
			mechaUseTrickSkillLogData.f_pos_y = (float)CharacterActorComponent.ActorLocationProxy.Y;
			mechaUseTrickSkillLogData.f_pos_z = (float)CharacterActorComponent.ActorLocationProxy.Z;
			LogReportController.Instance.LogReport(mechaUseTrickSkillLogData);
		}
	}

	private void OnTeleportStart(bool loading)
	{
		IsTeleporting = true;
		NeedResetMoveLocationSample = true;
	}

	private void OnTeleportComplete(TeleportContext? teleportContext)
	{
		IsTeleporting = false;
		NeedResetMoveLocationSample = true;
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		bool isCurrentControlledMechaCache = IsCurrentControlledMechaCache;
		IsCurrentControlledMechaCache = newEntityHandle.Id == ((ObjectBase)((EntityComponent)this).Entity).Id;
		if (isCurrentControlledMechaCache != IsCurrentControlledMechaCache)
		{
			ResetMoveLocationSample();
		}
		if (newEntityHandle.Id != ((ObjectBase)((EntityComponent)this).Entity).Id && (isCurrentControlledMechaCache || oldEntityHandle?.Id == ((ObjectBase)((EntityComponent)this).Entity).Id))
		{
			ReportMoveData();
			LastReportTime = GetCurTime();
		}
		ReportChangeMecha(newEntityHandle, oldEntityHandle);
	}

	private void OnMoveModeChange(int tagId, bool tagExist)
	{
		RefreshCurMoveMode();
	}

	private void RefreshCurMoveMode()
	{
		int moveMode = MoveMode;
		RoleTagComponent? roleTagComponent = RoleTagComponent;
		if (roleTagComponent != null && roleTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行"]))
		{
			MoveMode = 2;
		}
		else
		{
			RoleTagComponent? roleTagComponent2 = RoleTagComponent;
			if (roleTagComponent2 != null && roleTagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲悬浮"]))
			{
				MoveMode = 1;
			}
		}
		if (moveMode != MoveMode)
		{
			MechaHoverLogData mechaHoverLogData = new MechaHoverLogData();
			mechaHoverLogData.i_model_id = GetEquippedModelId();
			mechaHoverLogData.f_pos_x = (float)CharacterActorComponent.ActorLocationProxy.X;
			mechaHoverLogData.f_pos_y = (float)CharacterActorComponent.ActorLocationProxy.Y;
			mechaHoverLogData.f_pos_z = (float)CharacterActorComponent.ActorLocationProxy.Z;
			mechaHoverLogData.i_operation_type = MoveMode;
			LogReportController.Instance.LogReport(mechaHoverLogData);
		}
	}

	private void OnAirModeChange(int tagId, bool tagExist)
	{
		RefreshAirMode();
	}

	private void RefreshAirMode()
	{
		AirMode = ((!(RoleTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"]) ?? false)) ? 1 : 0);
	}

	protected void ResetMoveData()
	{
		MoveDataDirty = false;
		HoverMoveDistance = 0f;
		FlyMoveDistance = 0f;
		InAirLiftDistance = 0f;
		UnderwaterDescentDistance = 0f;
	}

	private void ResetMoveLocationSample()
	{
		HasMoveLocationSample = false;
		NeedResetMoveLocationSample = false;
	}

	private void RefreshMoveLocationSample()
	{
		CharacterActorComponent? characterActorComponent = CharacterActorComponent;
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
		{
			LastMoveLocation.DeepCopy(CharacterActorComponent.ActorLocationProxy);
			HasMoveLocationSample = true;
		}
		else
		{
			HasMoveLocationSample = false;
		}
		NeedResetMoveLocationSample = false;
	}

	private void RefreshCurrentControlledMechaCache()
	{
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		IsCurrentControlledMechaCache = getCurrentTeamItem != null && getCurrentTeamItem.IsMecha() && getCurrentTeamItem.EntityHandle?.Id == ((ObjectBase)((EntityComponent)this).Entity).Id;
	}

	protected override void OnTick(float delta)
	{
		if (NeedReport)
		{
			TickMoveDistance(delta);
			if (GetCurTime() - LastReportTime > 300000f)
			{
				LastReportTime = GetCurTime();
				ReportMoveData();
			}
		}
	}

	protected void TickMoveDistance(float delta)
	{
		CharacterActorComponent? characterActorComponent = CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			ResetMoveLocationSample();
			return;
		}
		if (!IsCurrentControlledMechaCache)
		{
			ResetMoveLocationSample();
			return;
		}
		if (IsTeleporting || NeedResetMoveLocationSample || !HasMoveLocationSample)
		{
			RefreshMoveLocationSample();
			return;
		}
		Vector actorLocationProxy = CharacterActorComponent.ActorLocationProxy;
		float num = (float)Vector.Dist(actorLocationProxy, LastMoveLocation);
		float num2 = (float)(actorLocationProxy.Z - LastMoveLocation.Z);
		LastMoveLocation.DeepCopy(actorLocationProxy);
		MoveDataDirty = MoveDataDirty || num > 0f;
		switch (MoveMode)
		{
		case 1:
			HoverMoveDistance += num;
			break;
		case 2:
			FlyMoveDistance += num;
			break;
		}
		switch (AirMode)
		{
		case 0:
			if (num2 < 0f)
			{
				UnderwaterDescentDistance -= num2;
			}
			break;
		case 1:
			if (num2 > 0f)
			{
				InAirLiftDistance += num2;
			}
			break;
		}
	}

	protected void ReportMoveData()
	{
		if (MoveDataDirty && CreatureDataComponent != null)
		{
			MechaMoveStatPush val = MechaMoveStatPush.Create();
			val.ModelId = RecordingModelId;
			val.DiveDepth = (int)UnderwaterDescentDistance / 100;
			val.FlyDistance = (int)FlyMoveDistance / 100;
			val.HoverDistance = (int)HoverMoveDistance / 100;
			val.LiftHeight = (int)InAirLiftDistance / 100;
			Net.Instance.Send((EPushMessageId)27865, (IMessage)(object)val);
			ResetMoveData();
		}
	}

	protected void ReportChangeMecha(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		if (CreatureDataComponent != null && CharacterActorComponent != null && (newEntityHandle.Id == ((ObjectBase)((EntityComponent)this).Entity).Id || oldEntityHandle?.Id == ((ObjectBase)((EntityComponent)this).Entity).Id))
		{
			MechaChangeLogData mechaChangeLogData = new MechaChangeLogData();
			mechaChangeLogData.i_model_id = GetEquippedModelId();
			mechaChangeLogData.i_operation_type = ((newEntityHandle.Id == ((ObjectBase)((EntityComponent)this).Entity).Id) ? 1 : 2);
			mechaChangeLogData.f_pos_x = (float)CharacterActorComponent.ActorLocationProxy.X;
			mechaChangeLogData.f_pos_y = (float)CharacterActorComponent.ActorLocationProxy.Y;
			mechaChangeLogData.f_pos_z = (float)CharacterActorComponent.ActorLocationProxy.Z;
			LogReportController.Instance.LogReport(mechaChangeLogData);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MechaDataLogComponent mechaDataLogComponent = (MechaDataLogComponent)(object)componentTemplate;
		if (mechaDataLogComponent.CharacterSkillComponent == null)
		{
			CharacterSkillComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharacterSkillComponent), "CharacterSkillComponent"))
		{
			return false;
		}
		if (mechaDataLogComponent.RoleTagComponent == null)
		{
			RoleTagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoleTagComponent), "RoleTagComponent"))
		{
			return false;
		}
		if (mechaDataLogComponent.CharacterActorComponent == null)
		{
			CharacterActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharacterActorComponent), "CharacterActorComponent"))
		{
			return false;
		}
		if (mechaDataLogComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		if (mechaDataLogComponent.TagTasks == null)
		{
			TagTasks = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagTasks), "TagTasks"))
		{
			return false;
		}
		MoveMode = mechaDataLogComponent.MoveMode;
		AirMode = mechaDataLogComponent.AirMode;
		HoverMoveDistance = mechaDataLogComponent.HoverMoveDistance;
		FlyMoveDistance = mechaDataLogComponent.FlyMoveDistance;
		InAirLiftDistance = mechaDataLogComponent.InAirLiftDistance;
		UnderwaterDescentDistance = mechaDataLogComponent.UnderwaterDescentDistance;
		MoveDataDirty = mechaDataLogComponent.MoveDataDirty;
		LastReportTime = mechaDataLogComponent.LastReportTime;
		NeedReport = mechaDataLogComponent.NeedReport;
		if (mechaDataLogComponent.LastMoveLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastMoveLocation), "LastMoveLocation"))
		{
			return false;
		}
		HasMoveLocationSample = mechaDataLogComponent.HasMoveLocationSample;
		IsTeleporting = mechaDataLogComponent.IsTeleporting;
		NeedResetMoveLocationSample = mechaDataLogComponent.NeedResetMoveLocationSample;
		IsCurrentControlledMechaCache = mechaDataLogComponent.IsCurrentControlledMechaCache;
		RecordingModelId = mechaDataLogComponent.RecordingModelId;
		return true;
	}
}

using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Character.Role.Component;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class CharacterExploreComponent : BaseExploreComponent
{
	private enum ESkillType
	{
		Hook,
		Manipulate
	}

	private const int MANIPULATE_VISION_ID = 1003;

	private const long DEFAULT_FIX_HOOK_BUFF_ID = 640003009L;

	[StaticVariableRuleIgnore]
	private static readonly HashSet<long> ManipulateSkillIdMap = new HashSet<long> { 210007L };

	[StaticVariableRuleIgnore]
	private static readonly HashSet<long> HookSkillIdMap = new HashSet<long> { 100020L, 100021L, 100022L, 200004L, 210130L, 100024L, 210032L };

	private CharacterManipulateComponent? ManipulateComponent;

	private CharacterManipulateInteractComponent? ManipulateInteractComponent;

	private RoleSceneInteractComponent? SceneInteractComponent;

	private bool Manipulating;

	private HashSet<long>? ListenSkillIdMap;

	private bool IsInVehicle;

	private bool NeedChangeTargetStateInternal = true;

	private bool NeedAddTag;

	private bool HookFound;

	private bool ManipulateFound;

	private int LastManipulateEntityId;

	private int CurManipulateEntityId;

	private int LastHookEntityId;

	private int CurHookEntityId;

	private BaseActorComponent? ManipulateActorComp;

	public bool NeedChangeTargetState
	{
		get
		{
			return NeedChangeTargetStateInternal;
		}
		set
		{
			NeedChangeTargetStateInternal = value;
			if (value && FocusTarget != null)
			{
				FocusTarget.ChangeHookPointState(FocusTargetLegalExceptSkill ? EHookPointState.Interactive : EHookPointState.NonInteractive);
			}
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		LogKey = "(角色)探索组件";
		base.OnStart();
		if (CheckDisableComponent())
		{
			return true;
		}
		ManipulateComponent = ((EntityComponent)this).Entity.GetComponent<CharacterManipulateComponent>();
		ManipulateInteractComponent = ((EntityComponent)this).Entity.GetComponent<CharacterManipulateInteractComponent>();
		SceneInteractComponent = ((EntityComponent)this).Entity.GetComponent<RoleSceneInteractComponent>();
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleCompleted);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnLeaveVehicle, OnLeaveVehicle);
		return true;
	}

	protected override bool OnEnd()
	{
		base.OnEnd();
		if (CheckDisableComponent())
		{
			return true;
		}
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleCompleted);
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnLeaveVehicle, OnLeaveVehicle);
		OnExploreComponentDisable("OnEnd");
		return true;
	}

	protected override bool CheckDisableComponent()
	{
		BaseActorComponent? actorComponent = ActorComponent;
		if (actorComponent == null)
		{
			return true;
		}
		return !actorComponent.IsRoleAndCtrlByMe;
	}

	protected override bool OnExploreComponentEnable(string reason)
	{
		if (!base.OnExploreComponentEnable(reason))
		{
			return false;
		}
		Manipulating = false;
		EventSystem.Instance.Add(EEventName.OnChangeSelectedExploreId, (Action)OnExploreVisionSkillChange);
		EventSystem.Instance.Add<bool, Entity, bool>(EEventName.OnManipulateSwitchToNewTarget, OnManipulateFound);
		return true;
	}

	protected override bool OnExploreComponentDisable(string reason)
	{
		if (!base.OnExploreComponentDisable(reason))
		{
			return false;
		}
		EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, (Action)OnExploreVisionSkillChange);
		EventSystem.Instance.Remove<bool, Entity, bool>(EEventName.OnManipulateSwitchToNewTarget, OnManipulateFound);
		return true;
	}

	protected override void OnTick(float delta)
	{
		CheckTick();
	}

	private void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsDriver && info.PassengerEntity == ((EntityComponent)this).Entity)
		{
			IsInVehicle = true;
			HighlightLogic?.CancelAllExploreHighlightRequests();
			OnExploreComponentDisable("主控角色进入载具");
		}
	}

	private void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsDriver && info.PassengerEntity == ((EntityComponent)this).Entity)
		{
			IsInVehicle = false;
			OnExploreComponentEnable("主控角色离开载具");
		}
	}

	private void CheckTick()
	{
		if (ManipulateComponent?.CurSelectedEntity == null && ManipulateInteractComponent?.GetCurrentTarget == null && ManipulateFound)
		{
			ManipulateFound = false;
			ManipulateActorComp = null;
			CurManipulateEntityId = 0;
			LastManipulateEntityId = 0;
		}
		GrapplingHookPointComponent? focusTarget = FocusTarget;
		if ((focusTarget == null || !((EntityComponent)focusTarget).Valid) && HookFound)
		{
			HookFound = false;
			CurHookEntityId = 0;
			LastHookEntityId = 0;
		}
		if (HookFound || ManipulateFound)
		{
			if (HookFound != ManipulateFound)
			{
				CheckSimpleTrue();
			}
			else
			{
				CheckBothTrue();
			}
		}
	}

	private void CheckSimpleTrue()
	{
		if (HookFound && CurHookEntityId != LastHookEntityId && FocusTargetLegalExceptSkill)
		{
			TryChangeSkill(ESkillType.Hook);
			NeedChangeTargetState = true;
		}
		else if (ManipulateFound && CurManipulateEntityId != LastManipulateEntityId)
		{
			TryChangeSkill(ESkillType.Manipulate);
			NeedChangeTargetState = false;
		}
	}

	private void CheckBothTrue()
	{
		if (Manipulating)
		{
			TryChangeSkill(ESkillType.Manipulate);
			return;
		}
		Vector actorLocationProxy = ActorComponent.ActorLocationProxy;
		Vector hookLocation = FocusTarget.HookLocation;
		Vector actorLocationProxy2 = ManipulateActorComp.ActorLocationProxy;
		double num = Vector.DistSquared(actorLocationProxy, hookLocation);
		double num2 = Vector.DistSquared(actorLocationProxy, actorLocationProxy2);
		if (Math.Abs(num - num2) < 1.1754943508222875E-38 || num > num2)
		{
			if (CurManipulateEntityId != LastManipulateEntityId)
			{
				TryChangeSkill(ESkillType.Manipulate);
			}
			NeedChangeTargetState = false;
		}
		else
		{
			if (CurHookEntityId != LastHookEntityId && FocusTargetLegalExceptSkill)
			{
				TryChangeSkill(ESkillType.Hook);
			}
			NeedChangeTargetState = true;
		}
	}

	public void SendHookMovePushProxy()
	{
		SendHookMovePush();
	}

	public void SendHookTargetRequestProxy(GrapplingHookPointComponent? target, Action onFailure, string? compositeSessionName = null)
	{
		SendHookTargetRequest(target, onFailure, compositeSessionName);
	}

	public void SendHookEndRequestProxy(GrapplingHookPointComponent? target, string? compositeSessionName = null)
	{
		SendHookEndRequest(target, compositeSessionName);
	}

	public void SetDataFromOldRole(EntityHandle oldEntity)
	{
		WorldEntity? entity = oldEntity.Entity;
		CharacterExploreComponent characterExploreComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterExploreComponent>() : null);
		if (characterExploreComponent == null)
		{
			InitHighlightHandle();
			return;
		}
		IsInVehicle = characterExploreComponent.IsInVehicle;
		if (characterExploreComponent.IsLockingTarget)
		{
			ForceLockTarget(characterExploreComponent.FocusTarget, "上场角色继承下场角色锁定目标");
		}
		else
		{
			FocusTarget = characterExploreComponent.FocusTarget;
			FocusTargetLegal = characterExploreComponent.FocusTargetLegal;
		}
		if (characterExploreComponent.HighlightLogic != null)
		{
			HighlightLogic = characterExploreComponent.HighlightLogic;
			characterExploreComponent.HighlightLogic = null;
			HighlightLogic?.Init(this);
		}
		else
		{
			InitHighlightHandle();
		}
		if (characterExploreComponent.CurrentIconTagId.HasValue && characterExploreComponent.CurrentIconTagId != 0)
		{
			UpdateHookIconTag(add: true, characterExploreComponent.CurrentIconTagId, "上场角色继承下场角色Tag");
		}
		if (characterExploreComponent.CurrentIconHighlightTagId.HasValue && characterExploreComponent.CurrentIconHighlightTagId != 0)
		{
			UpdateHookIconHighlightTag(add: true, characterExploreComponent.CurrentIconHighlightTagId);
		}
	}

	protected override void OnDetectedTargetChanged(GrapplingHookPointComponent? prevTarget)
	{
		if (prevTarget != null && ((EntityComponent)prevTarget).Valid && prevTarget != FocusTarget)
		{
			prevTarget.ChangeHookPointState(EHookPointState.Normal);
		}
		GrapplingHookPointComponent? focusTarget = FocusTarget;
		if (focusTarget != null && ((EntityComponent)focusTarget).Valid && NeedChangeTargetState)
		{
			FocusTarget.ChangeHookPointState(FocusTargetLegalExceptSkill ? EHookPointState.Interactive : EHookPointState.NonInteractive);
		}
		OnHookPointFound();
		if (FocusTarget != null && FocusTargetLegalExceptSkill)
		{
			if (RouletteModel.Instance.CurrentExploreSkillId != 1001)
			{
				NeedAddTag = true;
			}
			else if (FocusTargetLegal)
			{
				UpdateHookIconTag(add: true, FocusTarget.GetTagId(), "(角色)当前选中的钩锁点有效");
				UpdateHookIconHighlightTag(add: true, FocusTarget.GetHighlightTagId());
			}
			else
			{
				if (CharacterExploreModel.Instance.AutoResetSkillFinished)
				{
					UpdateHookIconTag(add: false, null, "(角色)当前选中的钩锁点无效，且不需要等待切换技能");
				}
				UpdateHookIconHighlightTag(add: false, null);
			}
		}
		else
		{
			NeedAddTag = false;
			if (CharacterExploreModel.Instance.AutoResetSkillFinished)
			{
				UpdateHookIconTag(add: false, null, "(角色)当前未选中点，且不需要等待切换技能");
			}
			UpdateHookIconHighlightTag(add: false, null);
		}
		SceneInteractComponent.OnDetectedTargetChanged();
	}

	private void OnChangeRoleCompleted(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (!IsInVehicle && oldEntity != newEntity)
		{
			if (oldEntity?.Id == ((ObjectBase)((EntityComponent)this).Entity).Id)
			{
				OnExploreComponentDisable("OnRoleGoDown");
			}
			else if (newEntity.Id == ((ObjectBase)((EntityComponent)this).Entity).Id)
			{
				OnExploreComponentEnable("OnRoleGoUp");
			}
		}
	}

	private void OnExploreVisionSkillChange()
	{
		HookFound = false;
		ManipulateFound = false;
		if (RouletteModel.Instance.CurrentExploreSkillId == 1001)
		{
			if (NeedAddTag)
			{
				UpdateHookIconTag(add: true, FocusTarget?.GetTagId(), "切换到钩锁技能且NeedAddTag为真时, 添加定点钩索可用标签");
				UpdateHookIconHighlightTag(add: true, FocusTarget?.GetHighlightTagId());
			}
			return;
		}
		List<int> onSettingExploreSkillIdList = RouletteModel.Instance.OnSettingExploreSkillIdList;
		if (onSettingExploreSkillIdList.Count > 0)
		{
			if (onSettingExploreSkillIdList[onSettingExploreSkillIdList.Count - 1] == 1001)
			{
				return;
			}
		}
		UpdateHookIconTag(add: false, null, "切换到非钩锁技能时，删除定点钩索可用标签");
		UpdateHookIconHighlightTag(add: false, null);
		if (FocusTarget != null)
		{
			FocusTarget.ChangeHookPointState(EHookPointState.Normal);
			FocusTarget = null;
		}
	}

	private void OnHookPointFound()
	{
		if (FocusTarget == null || !FocusTargetLegalExceptSkill)
		{
			HookFound = false;
			CurHookEntityId = 0;
			LastHookEntityId = 0;
			CheckExit(ESkillType.Hook);
		}
		else if (CurHookEntityId != ((ObjectBase)((EntityComponent)FocusTarget).Entity).Id)
		{
			CurHookEntityId = ((ObjectBase)((EntityComponent)FocusTarget).Entity).Id;
			HookFound = true;
		}
	}

	private void OnManipulateFound(bool find, Entity? entity, bool isCastTarget)
	{
		Manipulating = isCastTarget;
		if (!isCastTarget)
		{
			if (!find)
			{
				ManipulateFound = false;
				ManipulateActorComp = null;
				CurManipulateEntityId = 0;
				LastManipulateEntityId = 0;
				CheckExit(ESkillType.Manipulate);
			}
			else
			{
				ManipulateFound = true;
				ManipulateActorComp = entity.GetComponent<BaseActorComponent>();
				CurManipulateEntityId = ((ObjectBase)entity).Id;
			}
		}
	}

	private void OnCharSkillEnd(int entityId, int skillId)
	{
		CharacterExploreModel exploreModel = CharacterExploreModel.Instance;
		if (!ListenSkillIdMap.Contains(skillId))
		{
			return;
		}
		if (FocusTarget != null && FocusTargetLegalExceptSkill)
		{
			TryChangeSkill(ESkillType.Hook);
		}
		else if (ManipulateFound)
		{
			TryChangeSkill(ESkillType.Manipulate);
		}
		else
		{
			exploreModel.ResetExplodeSkillId(EExploreSkillLayer.Auto, "OnCharSkillEnd");
			int topLayerExplodeSkillId = exploreModel.GetTopLayerExplodeSkillId();
			RouletteController.Instance.ExploreSkillSetRequest(topLayerExplodeSkillId, (bool _) =>
			{
				exploreModel.AutoResetSkillFinished = true;
				if (FocusTarget == null || !FocusTargetLegalExceptSkill)
				{
					UpdateHookIconTag(add: false, null, "(角色)钩锁技能结束且当前选中钩锁点无效, 删除定点钩索可用标签");
				}
			}, autoChange: true);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("EndSkillId", skillId);
		buffer[1] = ("FocusTarget", FocusTarget);
		buffer[2] = ("FocusTargetLegalExceptSkill", FocusTargetLegalExceptSkill);
		buffer[3] = ("ManipulateFound", ManipulateFound);
		buffer[4] = ("OldSkill", RouletteModel.Instance.CurrentExploreSkillId);
		buffer[5] = ("TopLayerSkillId", exploreModel.GetTopLayerExplodeSkillId());
		instance.Info((ELogModule)29, (ELogAuthor)80, "[CharacterExploreComponent] OnCharSkillEnd", (ReadOnlySpan<(string, object)>)buffer);
		NeedChangeTargetState = true;
		EventSystem.Instance.RemoveWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnCharSkillEnd);
	}

	private void TryChangeSkill(ESkillType type)
	{
		int num = 0;
		switch (type)
		{
		case ESkillType.Hook:
			num = 1001;
			LastHookEntityId = CurHookEntityId;
			break;
		case ESkillType.Manipulate:
			num = 1003;
			LastManipulateEntityId = CurManipulateEntityId;
			break;
		}
		if (CheckHasSkill(num))
		{
			CharacterExploreModel instance = CharacterExploreModel.Instance;
			if (instance.CheckNeedChangeSkill(num, EExploreSkillLayer.Auto))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("OldSkill", RouletteModel.Instance.CurrentExploreSkillId);
				buffer[1] = ("NewSkill", num);
				buffer[2] = ("Id", ((ObjectBase)((EntityComponent)this).Entity).Id);
				instance2.Info((ELogModule)29, (ELogAuthor)80, "[CharacterExploreComponent] TryChangeSkill", (ReadOnlySpan<(string, object)>)buffer);
				RouletteController.Instance.ExploreSkillSetRequest(num, null, autoChange: true);
				instance.AutoResetSkillFinished = false;
			}
			instance.SetExploreSkillId(num, EExploreSkillLayer.Auto, "角色探索组件自动切换技能");
		}
	}

	private void CheckExit(ESkillType type)
	{
		if (HookFound)
		{
			TryChangeSkill(ESkillType.Hook);
			NeedChangeTargetState = true;
		}
		else
		{
			if (ManipulateFound)
			{
				return;
			}
			CharacterExploreModel exploreModel = CharacterExploreModel.Instance;
			if (!exploreModel.ExistAutoLayerSkill())
			{
				exploreModel.AutoResetSkillFinished = true;
				return;
			}
			if (IsNeedAddListen(type))
			{
				switch (type)
				{
				case ESkillType.Hook:
					ListenSkillIdMap = HookSkillIdMap;
					break;
				case ESkillType.Manipulate:
					ListenSkillIdMap = ManipulateSkillIdMap;
					break;
				}
				if (!EventSystem.Instance.HasWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnCharSkillEnd))
				{
					EventSystem.Instance.AddWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnCharSkillEnd);
				}
				return;
			}
			exploreModel.ResetExplodeSkillId(EExploreSkillLayer.Auto, "CheckExit");
			int topLayerExplodeSkillId = exploreModel.GetTopLayerExplodeSkillId();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("OldSkill", RouletteModel.Instance.CurrentExploreSkillId);
			buffer[1] = ("NewSkill", topLayerExplodeSkillId);
			buffer[2] = ("Id", ((ObjectBase)((EntityComponent)this).Entity).Id);
			instance.Info((ELogModule)29, (ELogAuthor)80, "[CharacterExploreComponent] CheckExit", (ReadOnlySpan<(string, object)>)buffer);
			RouletteController.Instance.ExploreSkillSetRequest(topLayerExplodeSkillId, (bool _) =>
			{
				exploreModel.AutoResetSkillFinished = true;
			}, autoChange: true);
			NeedChangeTargetState = true;
		}
	}

	private bool CheckHasSkill(int skillId)
	{
		return RouletteModel.Instance.UnlockExploreSkillDataMap.ContainsKey(skillId);
	}

	private bool IsNeedAddListen(ESkillType type)
	{
		if (SkillComponent?.CurrentSkill == null)
		{
			return false;
		}
		int skillId = SkillComponent.CurrentSkill.SkillId;
		if (type == ESkillType.Hook && HookSkillIdMap.Contains(skillId))
		{
			return true;
		}
		if (type == ESkillType.Manipulate && ManipulateSkillIdMap.Contains(skillId))
		{
			return true;
		}
		return false;
	}

	public long GetFixHookBuffIdByTarget()
	{
		GrapplingHookPointComponent interactingTarget = InteractingTarget;
		if (interactingTarget == null || !((EntityComponent)interactingTarget).Valid)
		{
			return 640003009L;
		}
		long num = interactingTarget.GetHookEffectBuffId() ?? 640003009;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityConfigId", interactingTarget.EntityConfigId);
		buffer[1] = ("BuffId", num);
		instance.Info((ELogModule)29, (ELogAuthor)80, "[CharacterExploreComponent] GetFixHookBuffIdByTarget", (ReadOnlySpan<(string, object)>)buffer);
		return num;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterExploreComponent characterExploreComponent = (CharacterExploreComponent)(object)componentTemplate;
		if (characterExploreComponent.ManipulateComponent == null)
		{
			ManipulateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ManipulateComponent), "ManipulateComponent"))
		{
			return false;
		}
		if (characterExploreComponent.ManipulateInteractComponent == null)
		{
			ManipulateInteractComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ManipulateInteractComponent), "ManipulateInteractComponent"))
		{
			return false;
		}
		if (characterExploreComponent.SceneInteractComponent == null)
		{
			SceneInteractComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SceneInteractComponent), "SceneInteractComponent"))
		{
			return false;
		}
		Manipulating = characterExploreComponent.Manipulating;
		if (characterExploreComponent.ListenSkillIdMap == null)
		{
			ListenSkillIdMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<long>(ListenSkillIdMap), "ListenSkillIdMap"))
		{
			return false;
		}
		IsInVehicle = characterExploreComponent.IsInVehicle;
		NeedChangeTargetStateInternal = characterExploreComponent.NeedChangeTargetStateInternal;
		NeedAddTag = characterExploreComponent.NeedAddTag;
		HookFound = characterExploreComponent.HookFound;
		ManipulateFound = characterExploreComponent.ManipulateFound;
		LastManipulateEntityId = characterExploreComponent.LastManipulateEntityId;
		CurManipulateEntityId = characterExploreComponent.CurManipulateEntityId;
		LastHookEntityId = characterExploreComponent.LastHookEntityId;
		CurHookEntityId = characterExploreComponent.CurHookEntityId;
		if (characterExploreComponent.ManipulateActorComp == null)
		{
			ManipulateActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ManipulateActorComp), "ManipulateActorComp"))
		{
			return false;
		}
		return true;
	}
}

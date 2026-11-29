using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;
using UnrealEngine;

public class RegionDetectTrigger : Trigger
{
	private HashSet<string> RegionNameSet = new HashSet<string>();

	private int DetectId;

	private readonly Dictionary<AActor, int> ActorToEntityId = new Dictionary<AActor, int>();

	private UKuroRegionDetectComponent? regionDetectInner;

	private UKuroRegionDetectComponent? RegionDetect
	{
		get
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (regionDetectInner != null)
			{
				return regionDetectInner;
			}
			CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
			object obj;
			if (ownerTriggerComp == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)ownerTriggerComp).Entity;
				obj = ((entity == null) ? null : entity.GetComponent<BaseCharacterComponent>()?.Actor);
			}
			TsBaseCharacter tsBaseCharacter = (TsBaseCharacter)obj;
			UActorComponent obj2 = ((tsBaseCharacter != null) ? ((AActor)tsBaseCharacter).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroRegionDetectComponent.StaticClass())) : null);
			regionDetectInner = (UKuroRegionDetectComponent?)(object)((obj2 is UKuroRegionDetectComponent) ? obj2 : null);
			return regionDetectInner;
		}
	}

	public RegionDetectTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		RegionNameSet = new HashSet<string>(((triggerParams.Length != 0) ? triggerParams[0] : string.Empty).Split('#'));
	}

	protected override void OnActive()
	{
		AddEvent();
		UKuroRegionDetectComponent regionDetect = RegionDetect;
		if (regionDetect == null)
		{
			CombatLog instance = CombatLog.Instance;
			CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
			instance.Error(CombatLog.EDebugModule.PassiveSkill, (ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, "[被动]RegionDetectTrigger regionDetect为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DetectId = regionDetect.GetRegionDetectId();
		RefreshDetectRoles();
		foreach (string regionName in RegionNameSet)
		{
			UKuroRegionEventBinder regionEvent = regionDetect.GetRegionEvent(regionName, DetectId);
			if (regionEvent == null)
			{
				continue;
			}
			regionEvent.Callback.Add((Action<bool, AActor>)((bool isInRegion, AActor? target) =>
			{
				if (target != null && ActorToEntityId.TryGetValue(target, out var value))
				{
					OnEvent(value, regionName, isInRegion);
				}
			}));
		}
	}

	protected override void OnInactive()
	{
		RemoveEvent();
		UKuroRegionDetectComponent regionDetect = RegionDetect;
		if (regionDetect == null)
		{
			CombatLog instance = CombatLog.Instance;
			CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
			instance.Error(CombatLog.EDebugModule.PassiveSkill, (ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, "[被动]RegionDetectTrigger regionDetect为空", default(ReadOnlySpan<(string, object)>));
		}
		else if (DetectId > 0)
		{
			regionDetect.RemoveRegionDetect(DetectId);
		}
	}

	private void AddEvent()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		Entity val = ((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null);
		if (val != null)
		{
			if (!EventSystem.Instance.HasWithTarget((object)val, EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole)))
			{
				EventSystem.Instance.AddWithTarget((object)val, EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
			}
			if (!EventSystem.Instance.HasWithTarget((object)val, EEventName.OnOtherChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnOtherChangeRole)))
			{
				EventSystem.Instance.AddWithTarget((object)val, EEventName.OnOtherChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnOtherChangeRole));
			}
			if (!EventSystem.Instance.HasWithTarget(val, EEventName.OnUpdateSceneTeam, OnUpdateSceneTeam))
			{
				EventSystem.Instance.AddWithTarget(val, EEventName.OnUpdateSceneTeam, OnUpdateSceneTeam);
			}
		}
	}

	private void RemoveEvent()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		Entity val = ((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null);
		if (val != null)
		{
			if (EventSystem.Instance.HasWithTarget((object)val, EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole)))
			{
				EventSystem.Instance.RemoveWithTarget((object)val, EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
			}
			if (EventSystem.Instance.HasWithTarget((object)val, EEventName.OnOtherChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnOtherChangeRole)))
			{
				EventSystem.Instance.RemoveWithTarget((object)val, EEventName.OnOtherChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnOtherChangeRole));
			}
			if (EventSystem.Instance.HasWithTarget(val, EEventName.OnUpdateSceneTeam, OnUpdateSceneTeam))
			{
				EventSystem.Instance.RemoveWithTarget(val, EEventName.OnUpdateSceneTeam, OnUpdateSceneTeam);
			}
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		RefreshDetectRoles();
	}

	private void OnOtherChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		RefreshDetectRoles();
	}

	private void OnUpdateSceneTeam()
	{
		RefreshDetectRoles();
	}

	protected void RefreshDetectRoles()
	{
		if (RegionDetect == null)
		{
			return;
		}
		TArray<AActor> val = new TArray<AActor>();
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			EntityHandle entityHandle = teamItem.EntityHandle;
			if (entityHandle != null && entityHandle.Valid)
			{
				AActor actor = CharacterController.Instance.GetActor(entityHandle);
				if (actor != null)
				{
					ActorToEntityId[actor] = entityHandle.Id;
					val.Add(actor);
				}
			}
		}
		RegionDetect.SetEventTargets(val, DetectId);
	}

	protected void OnEvent(int targetId, string regionName, bool isInRegion)
	{
		if (Checker == null || Checker())
		{
			Entity val = EntitySystem.Instance.Get(targetId);
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["Target"] = val,
				["IsInRegion"] = isInRegion,
				["RegionName"] = regionName
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}

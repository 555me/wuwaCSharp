using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using UnrealEngine;

public class MechaPerformComponent : EntityComponent
{
	private const float MinDitherValue = 0.2f;

	private const float DitherRemoveDistanceSquared = 250000f;

	private CharacterActorComponent? ActorComp;

	private int BlockedEffectSourceEntityId;

	private float CapsuleRadius;

	private readonly HashSet<TsBaseCharacter> PendingDitherActors = new HashSet<TsBaseCharacter>();

	private readonly Vector CapsulePointA = Vector.Create();

	private readonly Vector CapsulePointB = Vector.Create();

	private readonly Vector TmpVector1 = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Vector TmpVector3 = Vector.Create();

	private long? CurrentDriver;

	private int? CurrentDriverRoleId;

	private long? LastDriver;

	private RoleTagComponent? TagComp;

	private EMechaMode CurMode;

	private int ExploreTagId = GameplayTagDefine.EGameplayTagId["角色.机甲通用.战斗模式.探索模式"];

	private int AnnihilateTagId = GameplayTagDefine.EGameplayTagId["角色.机甲通用.战斗模式.歼灭模式"];

	private int CooperativeTagId = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"];

	private List<ITagTask> TagTasks = new List<ITagTask>();

	private const string BackgroundBuffTagsConfigKey = "MechaBackgroundBuffTags";

	private const string BackgroundBuffIdsConfigKey = "MechaBackgroundBuffIds";

	private const string BackgroundBuffReason = "MechaPerformComponent.前台角色Tag触发机甲后台Buff";

	private BaseBuffComponent? BuffComp;

	private readonly List<int> BackgroundBuffTagIds = new List<int>();

	private readonly List<long> BackgroundBuffIds = new List<long>();

	private readonly List<ITagTask> FrontRoleTagTasks = new List<ITagTask>();

	private BaseTagComponent? FrontRoleTagComp;

	private bool IsBackgroundBuffApplied;

	private const long ExploreToolFrontRoleBuffId = 710101L;

	private const string ExploreToolFrontRoleBuffReason = "MechaPerformComponent.探索工具触发前台角色协奏监听Buff";

	private BaseBuffComponent? ExploreToolBuffAppliedComp;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		ClearBlockedEffectSource();
		if (Info.Instance.IsLowMemoryDevice && EffectEnvironment.Instance.RegisterBlockedEffectSource(((ObjectBase)((EntityComponent)this).Entity).Id))
		{
			BlockedEffectSourceEntityId = ((ObjectBase)((EntityComponent)this).Entity).Id;
		}
		return true;
	}

	protected override bool OnEnd()
	{
		ClearBlockedEffectSource();
		return true;
	}

	private void ClearBlockedEffectSource()
	{
		if (BlockedEffectSourceEntityId != 0)
		{
			EffectEnvironment.Instance.UnregisterBlockedEffectSource(BlockedEffectSourceEntityId);
			BlockedEffectSourceEntityId = 0;
		}
	}

	protected override bool OnStart()
	{
		bool result = ((EntityComponent)this).OnStart();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			UCapsuleComponent capsuleComponent = ((ACharacter)actorComp.Actor).CapsuleComponent;
			if (capsuleComponent != null)
			{
				((UPrimitiveComponent)capsuleComponent).OnComponentBeginOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)OnCapsuleBeginOverlap);
			}
		}
		TagComp = ((EntityComponent)this).Entity.GetComponent<RoleTagComponent>();
		BuffComp = ((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>();
		ListenForTagAddOrRemove(ExploreTagId, OnModeTagChange);
		ListenForTagAddOrRemove(AnnihilateTagId, OnModeTagChange);
		ListenForTagAddOrRemove(CooperativeTagId, OnModeTagChange);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.OnChangeSelectedExploreId, (Action)OnChangeSelectedExploreId);
		RefreshMode();
		LoadBackgroundBuffConfig();
		RefreshFrontRoleTagListen();
		RefreshExploreToolFrontRoleBuff();
		return result;
	}

	private void ListenForTagAddOrRemove(int? tagId, BaseTagComponent.TTagSwitchedCallback callback)
	{
		if (tagId.HasValue && TagComp != null)
		{
			ITagTask tagTask = TagComp.ListenForTagAddOrRemove(tagId, callback);
			if (tagTask != null)
			{
				TagTasks.Add(tagTask);
			}
		}
	}

	protected override void OnActivate()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		component.ComponentDataMap.TryGetValue("MechaComponentPb", out EntityComponentPb value);
		if (value != null && value.MechaComponentPb != null)
		{
			SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(value.MechaComponentPb.Driver, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.ConfigId,
				OwnerPlayerId = component.GetPlayerId()
			});
			if (teamItem != null)
			{
				SetDriver(teamItem.GetCreatureDataId());
			}
		}
	}

	public void SetDriver(long creatureDataId, bool clearIfNotExist = false)
	{
		if (creatureDataId == CurrentDriver)
		{
			return;
		}
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		foreach (SceneTeamItem item in SceneTeamModel.Instance.GetTeamItemsByPlayer(component.GetPlayerId()))
		{
			if (item.GetCreatureDataId() == creatureDataId)
			{
				LastDriver = CurrentDriver;
				CurrentDriver = item.GetCreatureDataId();
				CurrentDriverRoleId = item.GetConfigId;
				EventSystem.Instance.Emit(EEventName.OnMechaChangeDriver, component.GetCreatureDataId(), CurrentDriver, LastDriver);
				return;
			}
		}
		if (clearIfNotExist)
		{
			ClearDriver();
		}
	}

	public void ClearDriver(bool clearLast = false)
	{
		if (!CurrentDriver.HasValue)
		{
			if (clearLast)
			{
				LastDriver = null;
			}
			return;
		}
		if (clearLast)
		{
			LastDriver = null;
		}
		else
		{
			LastDriver = CurrentDriver;
		}
		CurrentDriver = null;
		CurrentDriverRoleId = null;
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		EventSystem.Instance.Emit(EEventName.OnMechaChangeDriver, component.GetCreatureDataId(), CurrentDriver, LastDriver);
	}

	public long? GetDriver()
	{
		return CurrentDriver;
	}

	public int? GetDriverRoleId()
	{
		return CurrentDriverRoleId;
	}

	public long? GetLastDriver()
	{
		return LastDriver;
	}

	public EMechaMode GetMode()
	{
		return CurMode;
	}

	private void OnModeTagChange(int tagId, bool tagExist)
	{
		RefreshMode();
	}

	private void RefreshMode()
	{
		EMechaMode curMode = CurMode;
		RoleTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(CooperativeTagId))
		{
			CurMode = EMechaMode.Cooperative;
		}
		else
		{
			RoleTagComponent? tagComp2 = TagComp;
			if (tagComp2 != null && tagComp2.HasTag(AnnihilateTagId))
			{
				CurMode = EMechaMode.Annihilate;
			}
			else
			{
				RoleTagComponent? tagComp3 = TagComp;
				if (tagComp3 != null && tagComp3.HasTag(ExploreTagId))
				{
					CurMode = EMechaMode.Explore;
				}
			}
		}
		if (curMode != CurMode)
		{
			SyncModeToServer();
		}
	}

	private void SyncModeToServer()
	{
		Entity entity = ((EntityComponent)this).Entity;
		CharacterActorComponent characterActorComponent = ((entity != null) ? entity.GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent != null && characterActorComponent.IsRoleAndCtrlByMe && CurMode != EMechaMode.None)
		{
			SwitchMechaModePush val = SwitchMechaModePush.Create();
			val.Mode = (int)CurMode;
			CombatNet.Instance.Send((EPushMessageId)16264, ((EntityComponent)this).Entity, (IMessage)(object)val);
		}
	}

	protected override void OnTick(float delta)
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid || PendingDitherActors.Count == 0)
		{
			return;
		}
		UpdateCapsulePoints();
		if (CapsuleRadius <= 0f)
		{
			return;
		}
		List<TsBaseCharacter> list = new List<TsBaseCharacter>();
		foreach (TsBaseCharacter pendingDitherActor in PendingDitherActors)
		{
			if (!((UnrealObject)pendingDitherActor).IsValid())
			{
				list.Add(pendingDitherActor);
				continue;
			}
			Entity? entityNoBlueprint = pendingDitherActor.GetEntityNoBlueprint();
			BaseCharacterComponent baseCharacterComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<BaseCharacterComponent>() : null);
			if (baseCharacterComponent == null || !((EntityComponent)baseCharacterComponent).Valid)
			{
				list.Add(pendingDitherActor);
				continue;
			}
			if (Vector.DistSquared(baseCharacterComponent.ActorLocationProxy, ActorComp.ActorLocationProxy) > 250000.0)
			{
				pendingDitherActor.SetDitherEffect(1f, ECharacterDitherType.Fight);
				list.Add(pendingDitherActor);
				continue;
			}
			double num = Math.Max(0.0, GetDistanceToCapsuleAxis(baseCharacterComponent.ActorLocationProxy) - (double)CapsuleRadius);
			double num2 = MathUtils.Instance.Clamp(num / (double)CapsuleRadius, 0.0, 1.0);
			double num3 = 0.20000000298023224 + 0.800000011920929 * num2;
			pendingDitherActor.SetDitherEffect((float)num3, ECharacterDitherType.Fight);
		}
		foreach (TsBaseCharacter item in list)
		{
			PendingDitherActors.Remove(item);
		}
	}

	private void OnCapsuleBeginOverlap(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex, bool fromSweep, FHitResult sweepResult)
	{
		if (otherActor is TsBaseCharacter tsBaseCharacter)
		{
			Entity? entityNoBlueprint = tsBaseCharacter.GetEntityNoBlueprint();
			CreatureDataComponent creatureDataComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CreatureDataComponent>() : null);
			if ((creatureDataComponent != null && creatureDataComponent.IsNpc()) || (creatureDataComponent != null && creatureDataComponent.IsAnimal()))
			{
				PendingDitherActors.Add(tsBaseCharacter);
			}
		}
	}

	private void UpdateCapsulePoints()
	{
		UCapsuleComponent capsuleComponent = ((ACharacter)ActorComp.Actor).CapsuleComponent;
		CapsuleRadius = capsuleComponent.GetScaledCapsuleRadius();
		TmpVector1.DeepCopy(ActorComp.ActorLocationProxy);
		TmpVector2.DeepCopy(ActorComp.ActorUpProxy);
		TmpVector2.MultiplyEqual((double)(capsuleComponent.GetScaledCapsuleHalfHeight() - CapsuleRadius));
		TmpVector1.Addition(TmpVector2, CapsulePointA);
		TmpVector1.Subtraction(TmpVector2, CapsulePointB);
	}

	private double GetDistanceToCapsuleAxis(Vector location)
	{
		CapsulePointB.Subtraction(CapsulePointA, TmpVector1);
		location.Subtraction(CapsulePointA, TmpVector2);
		double num = TmpVector1.SizeSquared();
		if (num <= 0.0)
		{
			return Vector.Dist(location, CapsulePointA);
		}
		double num2 = MathUtils.Instance.Clamp(Vector.DotProduct(TmpVector2, TmpVector1) / num, 0.0, 1.0);
		TmpVector1.MultiplyEqual(num2);
		CapsulePointA.Addition(TmpVector1, TmpVector3);
		return Vector.Dist(location, TmpVector3);
	}

	private void ResetDitherActors()
	{
		foreach (TsBaseCharacter pendingDitherActor in PendingDitherActors)
		{
			if (((UnrealObject)pendingDitherActor).IsValid())
			{
				pendingDitherActor.SetDitherEffect(1f, ECharacterDitherType.Fight);
			}
		}
		PendingDitherActors.Clear();
	}

	protected override bool OnClear()
	{
		ClearBlockedEffectSource();
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			UCapsuleComponent capsuleComponent = ((ACharacter)actorComp.Actor).CapsuleComponent;
			if (capsuleComponent != null)
			{
				((UPrimitiveComponent)capsuleComponent).OnComponentBeginOverlap.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)OnCapsuleBeginOverlap);
			}
		}
		ResetDitherActors();
		ActorComp = null;
		TagComp = null;
		foreach (ITagTask tagTask in TagTasks)
		{
			tagTask.EndTask();
		}
		TagTasks.Clear();
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, (Action)OnChangeSelectedExploreId);
		RemoveExploreToolFrontRoleBuff();
		ClearFrontRoleTagListen();
		RemoveBackgroundBuffs();
		BuffComp = null;
		BackgroundBuffTagIds.Clear();
		BackgroundBuffIds.Clear();
		return ((EntityComponent)this).OnClear();
	}

	private void OnUpdateSceneTeam()
	{
		RefreshExploreToolFrontRoleBuff();
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsRoleAndCtrlByMe)
		{
			return;
		}
		if (SceneTeamModel.Instance.GetCurrentEntity?.Id != ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			ClearDriver();
		}
		else if (SceneTeamModel.Instance.GetTeamItem(CurrentDriver.GetValueOrDefault(), new GetTeamItemOptions
		{
			ParamType = ETeamParamType.CreatureDataId,
			OnlyMyRole = true
		}) == null)
		{
			long? num = SceneTeamModel.Instance.FindFirstItemCanGoBattle();
			if (num.HasValue)
			{
				SetDriver(num.Value);
			}
			else
			{
				Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲驾驶员出现错误，新队伍未找到可用驾驶员", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private void LoadBackgroundBuffConfig()
	{
		BackgroundBuffTagIds.Clear();
		BackgroundBuffIds.Clear();
		foreach (string item in ConfigCommonParamById.GetStringArrayConfig("MechaBackgroundBuffTags") ?? Array.Empty<string>())
		{
			if (!string.IsNullOrEmpty(item))
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(item);
				if (tagIdByName != 0 && !BackgroundBuffTagIds.Contains(tagIdByName))
				{
					BackgroundBuffTagIds.Add(tagIdByName);
				}
			}
		}
		foreach (long item2 in ConfigCommonParamById.GetLong54ArrayConfig("MechaBackgroundBuffIds") ?? Array.Empty<long>())
		{
			if (item2 > 0 && !BackgroundBuffIds.Contains(item2))
			{
				BackgroundBuffIds.Add(item2);
			}
		}
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		RefreshFrontRoleTagListen();
		RefreshExploreToolFrontRoleBuff();
	}

	private void RefreshFrontRoleTagListen()
	{
		if (BackgroundBuffTagIds.Count == 0 || BackgroundBuffIds.Count == 0)
		{
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsRoleAndCtrlByMe)
		{
			return;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		BaseTagComponent baseTagComponent = null;
		if (worldEntity != null && ((ObjectBase)worldEntity).Id != ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			baseTagComponent = ((Entity)worldEntity).GetComponent<BaseTagComponent>();
		}
		if (baseTagComponent != FrontRoleTagComp)
		{
			ClearFrontRoleTagListen();
			FrontRoleTagComp = baseTagComponent;
			if (FrontRoleTagComp != null)
			{
				foreach (int backgroundBuffTagId in BackgroundBuffTagIds)
				{
					ITagTask tagTask = FrontRoleTagComp.ListenForTagAddOrRemove(backgroundBuffTagId, OnFrontRoleTagChanged);
					if (tagTask != null)
					{
						FrontRoleTagTasks.Add(tagTask);
					}
				}
			}
		}
		RefreshBackgroundBuffs();
	}

	private void ClearFrontRoleTagListen()
	{
		foreach (ITagTask frontRoleTagTask in FrontRoleTagTasks)
		{
			frontRoleTagTask.EndTask();
		}
		FrontRoleTagTasks.Clear();
		FrontRoleTagComp = null;
	}

	private void OnFrontRoleTagChanged(int tagId, bool tagExist)
	{
		RefreshBackgroundBuffs();
	}

	private void RefreshBackgroundBuffs()
	{
		if (FrontRoleTagComp != null && FrontRoleTagComp.HasAnyTag(BackgroundBuffTagIds))
		{
			AddBackgroundBuffs();
		}
		else
		{
			RemoveBackgroundBuffs();
		}
	}

	private void AddBackgroundBuffs()
	{
		if (IsBackgroundBuffApplied || BuffComp == null)
		{
			return;
		}
		IsBackgroundBuffApplied = true;
		foreach (long backgroundBuffId in BackgroundBuffIds)
		{
			BuffComp.AddBuff(backgroundBuffId, new AddBuffParam
			{
				InstigatorId = BuffComp.CreatureDataId,
				Reason = "MechaPerformComponent.前台角色Tag触发机甲后台Buff"
			});
		}
	}

	private void RemoveBackgroundBuffs()
	{
		if (!IsBackgroundBuffApplied)
		{
			return;
		}
		IsBackgroundBuffApplied = false;
		if (BuffComp == null)
		{
			return;
		}
		foreach (long backgroundBuffId in BackgroundBuffIds)
		{
			BuffComp.RemoveBuff(backgroundBuffId, -1, "MechaPerformComponent.前台角色Tag触发机甲后台Buff");
		}
	}

	private void OnChangeSelectedExploreId()
	{
		RefreshExploreToolFrontRoleBuff();
	}

	private static bool IsMechaRelatedExploreToolEquipped()
	{
		int currentExploreSkillId = RouletteModel.Instance.CurrentExploreSkillId;
		if (currentExploreSkillId != 7001)
		{
			return currentExploreSkillId == 7013;
		}
		return true;
	}

	private void RefreshExploreToolFrontRoleBuff()
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsRoleAndCtrlByMe)
		{
			RemoveExploreToolFrontRoleBuff();
			return;
		}
		BaseBuffComponent baseBuffComponent = null;
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity != null && ((ObjectBase)worldEntity).Id != ((ObjectBase)((EntityComponent)this).Entity).Id && IsMechaRelatedExploreToolEquipped())
		{
			baseBuffComponent = ((Entity)worldEntity).GetComponent<BaseBuffComponent>();
			if (baseBuffComponent == null || !((EntityComponent)baseBuffComponent).Valid)
			{
				baseBuffComponent = null;
			}
		}
		if (baseBuffComponent == null || baseBuffComponent != ExploreToolBuffAppliedComp)
		{
			RemoveExploreToolFrontRoleBuff();
			if (baseBuffComponent != null)
			{
				baseBuffComponent.AddBuffLocal(710101L, new AddBuffParam
				{
					InstigatorId = baseBuffComponent.CreatureDataId,
					Reason = "MechaPerformComponent.探索工具触发前台角色协奏监听Buff"
				});
				ExploreToolBuffAppliedComp = baseBuffComponent;
			}
		}
	}

	private void RemoveExploreToolFrontRoleBuff()
	{
		BaseBuffComponent exploreToolBuffAppliedComp = ExploreToolBuffAppliedComp;
		if (exploreToolBuffAppliedComp != null)
		{
			ExploreToolBuffAppliedComp = null;
			if (((EntityComponent)exploreToolBuffAppliedComp).Valid)
			{
				exploreToolBuffAppliedComp.RemoveBuffLocal(710101L, -1, "MechaPerformComponent.探索工具触发前台角色协奏监听Buff");
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MechaPerformComponent mechaPerformComponent = (MechaPerformComponent)(object)componentTemplate;
		if (mechaPerformComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		BlockedEffectSourceEntityId = mechaPerformComponent.BlockedEffectSourceEntityId;
		CapsuleRadius = mechaPerformComponent.CapsuleRadius;
		if (mechaPerformComponent.PendingDitherActors != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<TsBaseCharacter>(PendingDitherActors), "PendingDitherActors"))
		{
			return false;
		}
		if (mechaPerformComponent.CapsulePointA != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CapsulePointA), "CapsulePointA"))
		{
			return false;
		}
		if (mechaPerformComponent.CapsulePointB != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CapsulePointB), "CapsulePointB"))
		{
			return false;
		}
		if (mechaPerformComponent.TmpVector1 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector1), "TmpVector1"))
		{
			return false;
		}
		if (mechaPerformComponent.TmpVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector2), "TmpVector2"))
		{
			return false;
		}
		if (mechaPerformComponent.TmpVector3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector3), "TmpVector3"))
		{
			return false;
		}
		CurrentDriver = mechaPerformComponent.CurrentDriver;
		CurrentDriverRoleId = mechaPerformComponent.CurrentDriverRoleId;
		LastDriver = mechaPerformComponent.LastDriver;
		if (mechaPerformComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		CurMode = mechaPerformComponent.CurMode;
		ExploreTagId = mechaPerformComponent.ExploreTagId;
		AnnihilateTagId = mechaPerformComponent.AnnihilateTagId;
		CooperativeTagId = mechaPerformComponent.CooperativeTagId;
		if (mechaPerformComponent.TagTasks == null)
		{
			TagTasks = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagTasks), "TagTasks"))
		{
			return false;
		}
		if (mechaPerformComponent.BuffComp == null)
		{
			BuffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComp), "BuffComp"))
		{
			return false;
		}
		if (mechaPerformComponent.BackgroundBuffTagIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BackgroundBuffTagIds), "BackgroundBuffTagIds"))
		{
			return false;
		}
		if (mechaPerformComponent.BackgroundBuffIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BackgroundBuffIds), "BackgroundBuffIds"))
		{
			return false;
		}
		if (mechaPerformComponent.FrontRoleTagTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FrontRoleTagTasks), "FrontRoleTagTasks"))
		{
			return false;
		}
		if (mechaPerformComponent.FrontRoleTagComp == null)
		{
			FrontRoleTagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FrontRoleTagComp), "FrontRoleTagComp"))
		{
			return false;
		}
		IsBackgroundBuffApplied = mechaPerformComponent.IsBackgroundBuffApplied;
		if (mechaPerformComponent.ExploreToolBuffAppliedComp == null)
		{
			ExploreToolBuffAppliedComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExploreToolBuffAppliedComp), "ExploreToolBuffAppliedComp"))
		{
			return false;
		}
		return true;
	}
}

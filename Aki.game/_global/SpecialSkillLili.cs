using System;
using System.Collections.Generic;
using Aki.Protocol.Summon;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;

public class SpecialSkillLili(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private const float INTERACT_RANGE = 500f;

	private const string INTERACT_CONTENT_1 = "Text_Lili_Interact_Content_1";

	private const string INTERACT_CONTENT_2 = "Text_Lili_Interact_Content_2";

	private const float CHECK_DISTANCE_INTERVAL = 1000f;

	private const float SYNC_LOCATION_INTERVAL = 100f;

	private const float MAX_DISTANCE_SQUARED = 12250000f;

	private const int INTERACT_COUNT_CHANGE = 3;

	private static readonly int InteractTag1 = GameplayTagDefine.EGameplayTagId["角色.R2T1LiliMd10011.逻辑标识.莉莉大招睡眠交互"];

	private static readonly int InteractTag2 = GameplayTagDefine.EGameplayTagId["角色.R2T1LiliMd10011.逻辑标识.莉莉大招睡眠戳戳"];

	private static readonly int InteractCdTag = GameplayTagDefine.EGameplayTagId["角色.R2T1LiliMd10011.逻辑标识.莉莉大招交互CD中"];

	private static readonly int FarTag = GameplayTagDefine.EGameplayTagId["角色.R2T1LiliMd10011.逻辑标识.距离前台角色过远"];

	private Entity? Entity;

	private EntityHandle? SummonedEntity;

	private BaseAbilityComponent? AbilityComponent;

	private RoleTagComponent? TagComponent;

	private BaseActorComponent? ActorComponent;

	private PawnInteractNewComponent? PawnInteractNewComponent;

	private BaseActorComponent? SummonedEntityActorComp;

	private bool IsAutonomous;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private bool UltraSkillTag;

	private bool ForegroundTag;

	private bool InFightTag;

	private bool HasCooldownTag;

	private bool IsAddInteract;

	private int InteractHandle = -1;

	private bool InCooldown;

	private TimerHandle? CooldownTimer;

	private TimerHandle? CheckDistanceTimer;

	private TimerHandle? SyncLocationTimer;

	private TimerHandle? AddInteractTimer;

	private int InteractCount;

	public override void OnStart()
	{
		Entity = ((EntityComponent)SpecialSkillComponent).Entity;
		AbilityComponent = Entity.GetComponent<BaseAbilityComponent>();
		TagComponent = Entity.GetComponent<RoleTagComponent>();
		ActorComponent = Entity.GetComponent<BaseActorComponent>();
		CreatureDataComponent component = Entity.GetComponent<CreatureDataComponent>();
		IsAutonomous = CreatureModel.Instance.GetPlayerId() == component.GetPlayerId();
		if (IsAutonomous)
		{
			if (TagComponent != null)
			{
				UltraSkillTag = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"]);
				ForegroundTag = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"]);
				InFightTag = TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]);
				HasCooldownTag = TagComponent.HasTag(InteractCdTag);
				ListenTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"], OnUltraSkillTagChanged);
				ListenTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"], OnForegroundTagChanged);
				ListenTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnInFightTagChanged);
				ListenTag(InteractCdTag, OnInteractCdTagChanged);
			}
			EventSystem.Instance.Add<int>(EEventName.UltraSkillInteract, OnUltraSkillInteract);
		}
	}

	public override void OnActivate()
	{
		InitSummonedEntity();
	}

	public override void OnEnd()
	{
		Entity = null;
		ClearAllTagTask();
		if (IsAutonomous)
		{
			EventSystem.Instance.Remove<int>(EEventName.UltraSkillInteract, OnUltraSkillInteract);
		}
		RemoveCooldownTimer();
		RemoveCheckDistanceTimer();
		RemoveSyncLocationTimer();
		RemoveAddInteractTimer();
	}

	private void InitSummonedEntity()
	{
		if (IsAutonomous)
		{
			SummonedEntity = PhantomUtil.GetSummonedEntity(Entity, (ESummonType)2);
			EntityHandle? summonedEntity = SummonedEntity;
			if (summonedEntity == null || !summonedEntity.Valid)
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, "LiLiStar获取伴生物失败", default(ReadOnlySpan<(string, object)>));
				return;
			}
			PawnInteractNewComponent = ((Entity)SummonedEntity.Entity).GetComponent<PawnInteractNewComponent>();
			SummonedEntityActorComp = ((Entity)SummonedEntity.Entity).GetComponent<BaseActorComponent>();
			CreatureController.Instance.SetEntityEnable((Entity?)(object)SummonedEntity.Entity, enable: false, "莉莉丝初始化");
			CreatureController.Instance.SetActorVisible((Entity)(object)SummonedEntity.Entity, visible: false, collision: false, movable: false, "莉莉丝Activate");
		}
	}

	private void OnUltraSkillTagChanged(int tagId, bool tagExist)
	{
		UltraSkillTag = tagExist;
		SyncSummonedEntityLocation();
		RefreshInteractState();
		RefreshCheckdDistance();
		if (!tagExist)
		{
			InteractCount = 0;
		}
	}

	private void SyncSummonedEntityLocation()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (UltraSkillTag && SummonedEntityActorComp != null && ActorComponent != null && !ActorComponent.ActorLocationProxy.Equals(SummonedEntityActorComp.ActorLocationProxy, 9.999999747378752E-05))
		{
			SummonedEntityActorComp.SetActorLocation(ActorComponent.ActorLocation, "莉莉丝大招同步伴生物位置");
		}
	}

	private void OnForegroundTagChanged(int tagId, bool tagExist)
	{
		ForegroundTag = tagExist;
		RefreshInteractState();
	}

	private void OnInFightTagChanged(int tagId, bool tagExist)
	{
		InFightTag = tagExist;
		RefreshInteractState();
	}

	private void OnInteractCdTagChanged(int tagId, bool tagExist)
	{
		if (HasCooldownTag != tagExist)
		{
			HasCooldownTag = tagExist;
			if (!tagExist)
			{
				AddCooldownTimer(3000f);
			}
			RefreshInteractState();
		}
	}

	private void RefreshInteractState()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		bool flag = UltraSkillTag && !ForegroundTag && !InFightTag && !HasCooldownTag && !InCooldown;
		if (IsAddInteract == flag)
		{
			return;
		}
		IsAddInteract = flag;
		if (flag)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, Entity, "添加莉莉大招交互", default(ReadOnlySpan<(string, object)>));
			if (SummonedEntity != null)
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)SummonedEntity.Entity, enable: true, "添加莉莉大招交互");
			}
			AddInteractTimer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				AddInteractTimer = null;
				RefreshInteractState();
				if (IsAddInteract && Entity != null)
				{
					string tidContent = ((InteractCount < 3) ? "Text_Lili_Interact_Content_1" : "Text_Lili_Interact_Content_2");
					InteractHandle = (PawnInteractNewComponent?.GetInteractController()?.AddClientInteractOption((ActionParams)(object)new UltraSkillInteract(), null, (EDoInteract)0, 500f, tidContent, ECustomOptionType.None)).GetValueOrDefault();
				}
			}), (Stat)null, (string)null);
		}
		else
		{
			RemoveAddInteractTimer();
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, Entity, "移除莉莉大招交互", default(ReadOnlySpan<(string, object)>));
			if (SummonedEntity != null)
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)SummonedEntity.Entity, enable: false, "移除莉莉大招交互");
			}
			if (InteractHandle != -1)
			{
				PawnInteractNewComponent?.GetInteractController()?.RemoveClientInteractOption(InteractHandle);
				InteractHandle = -1;
			}
		}
	}

	private void RemoveAddInteractTimer()
	{
		if (AddInteractTimer != null)
		{
			TimerSystem.Instance.Remove(AddInteractTimer);
			AddInteractTimer = null;
		}
	}

	private void OnUltraSkillInteract(int entityId)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (SummonedEntity != null && SummonedEntity.Id == entityId)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, Entity, "触发莉莉大招交互", default(ReadOnlySpan<(string, object)>));
			int num = ((InteractCount < 3) ? InteractTag1 : InteractTag2);
			InteractCount++;
			AbilityComponent?.SendGameplayEventToActor(GameplayTagUtils.GetGameplayTagById(num).Value);
			AddCooldownTimer(1000f);
			RefreshInteractState();
		}
	}

	private void AddCooldownTimer(float interval)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		RemoveCooldownTimer();
		InCooldown = true;
		CooldownTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			InCooldown = false;
			CooldownTimer = null;
			RefreshInteractState();
		}), interval, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveCooldownTimer()
	{
		if (CooldownTimer != null)
		{
			TimerSystem.Instance.Remove(CooldownTimer);
			CooldownTimer = null;
		}
		InCooldown = false;
	}

	private void RefreshCheckdDistance()
	{
		if (UltraSkillTag)
		{
			AddCheckDistanceTimer();
			AddSyncLocationTimer();
		}
		else
		{
			RemoveCheckDistanceTimer();
			RemoveSyncLocationTimer();
		}
	}

	private void AddCheckDistanceTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RemoveCheckDistanceTimer();
		CheckDistanceTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			CheckDistance();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void CheckDistance()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (IsAutonomous && !ForegroundTag && ActorComponent != null)
		{
			Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
			if (val != null && Vector.DistSquared(ActorComponent.ActorLocationProxy, val) > 12250000.0)
			{
				AbilityComponent?.SendGameplayEventToActor(GameplayTagUtils.GetGameplayTagById(FarTag).Value);
			}
		}
	}

	private void RemoveCheckDistanceTimer()
	{
		if (CheckDistanceTimer != null)
		{
			TimerSystem.Instance.Remove(CheckDistanceTimer);
			CheckDistanceTimer = null;
		}
	}

	private void AddSyncLocationTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RemoveSyncLocationTimer();
		SyncLocationTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			SyncSummonedEntityLocation();
		}), 100f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveSyncLocationTimer()
	{
		if (SyncLocationTimer != null)
		{
			TimerSystem.Instance.Remove(SyncLocationTimer);
			SyncLocationTimer = null;
		}
	}

	private void ListenTag(int tagId, BaseTagComponent.TTagSwitchedCallback onTagChange)
	{
		RoleTagComponent tagComponent = TagComponent;
		if (tagComponent != null)
		{
			ITagTask item = tagComponent.ListenForTagAddOrRemove(tagId, onTagChange);
			TagTaskList.Add(item);
		}
	}

	private void ClearAllTagTask()
	{
		if (TagTaskList == null)
		{
			return;
		}
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask.EndTask();
		}
		TagTaskList.Clear();
	}
}

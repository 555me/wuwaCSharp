using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.Teleport;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

public class CharacterVisionComponent : EntityComponent
{
	private List<VisionSkillInformation>? VisionInformationList;

	private VisionSkillInformation? VisionControlSkillInfo;

	private readonly Dictionary<EVisionType, GameplayAbilityVisionBase> GameplayAbilityVisionMap = new Dictionary<EVisionType, GameplayAbilityVisionBase>();

	private int[] VisionIdList = new int[0];

	private readonly Dictionary<long, int> VisionLevelByBuffId = new Dictionary<long, int>();

	private readonly Dictionary<long, int> VisionLevelByDamageId = new Dictionary<long, int>();

	private VisionInputLayer? InputLayer;

	private ITagTask? VisionTriggerTask;

	private int Position = -1;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		EntityComponentPb? valueOrDefault = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().ComponentDataMap.GetValueOrDefault("VisionSkillComponent");
		VisionSkillComponentPb obj = ((valueOrDefault != null) ? valueOrDefault.VisionSkillComponent : null);
		RepeatedField<VisionSkillInformation> val = ((obj != null) ? obj.VisionSkillInfos : null);
		VisionSkillInformation visionControlSkillInfo = ((obj != null) ? obj.PhantomSkillInfo : null);
		if (VisionInformationList == null)
		{
			VisionInformationList = ((val != null) ? new List<VisionSkillInformation>((IEnumerable<VisionSkillInformation>)val) : new List<VisionSkillInformation>());
		}
		if (VisionControlSkillInfo == null)
		{
			VisionControlSkillInfo = visionControlSkillInfo;
		}
		RefreshVisionIdList();
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component != null)
		{
			VisionTriggerTask = component.ListenForTagAnyCountChanged(visionTriggerTag.Value, (int newCount, int tagId, int exactTagId, int oldCount) =>
			{
				if (newCount > oldCount)
				{
					SceneTeamController.Instance.EmitEvent(((EntityComponent)this).Entity, EEventName.ActivateAbilityVision, exactTagId);
				}
			});
		}
		(EVisionType, Func<CharacterVisionComponent, GameplayAbilityVisionBase>)[] value = visionTypes.Value;
		for (int num = 0; num < value.Length; num++)
		{
			var (key, visionCtor) = value[num];
			GameplayAbilityVisionMap[key] = GameplayAbilityVisionBase.Spawn(visionCtor, this);
		}
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharSkillTargetChanged, (Delegate)new Action<EntityHandle, string>(OnSkillTargetChanged));
		AddVisionInputLayer();
		return true;
	}

	protected override bool OnEnd()
	{
		foreach (GameplayAbilityVisionBase value in GameplayAbilityVisionMap.Values)
		{
			value.Destroy();
		}
		if (VisionTriggerTask != null)
		{
			VisionTriggerTask.EndTask();
		}
		EventSystem.Instance.Remove(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart));
		EventSystem.Instance.Remove(EEventName.TeleportComplete, (Delegate)new Action<TeleportContext>(OnTeleportComplete));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharSkillTargetChanged, (Delegate)new Action<EntityHandle, string>(OnSkillTargetChanged));
		RemoveVisionInputLayer();
		return true;
	}

	protected override void OnTick(float delta)
	{
		foreach (GameplayAbilityVisionBase value in GameplayAbilityVisionMap.Values)
		{
			value.Tick(delta);
		}
	}

	public void SetVisionData(VisionSkillChangeNotify data)
	{
		VisionInformationList = new List<VisionSkillInformation>((IEnumerable<VisionSkillInformation>)data.VisionSkillInfos);
		VisionControlSkillInfo = data.PhantomSkillInfo;
		RefreshVisionIdList();
	}

	public int GetVisionLevel()
	{
		int currentPosition = GetCurrentPosition();
		if (VisionInformationList == null || currentPosition < 0 || currentPosition >= VisionInformationList.Count)
		{
			return 0;
		}
		return VisionInformationList[currentPosition].Quality;
	}

	public int GetVisionLevelByBuffId(long buffId)
	{
		if (!VisionLevelByBuffId.TryGetValue(buffId, out var value))
		{
			return -1;
		}
		return value;
	}

	public int GetVisionLevelByDamageId(long damageId)
	{
		if (!VisionLevelByDamageId.TryGetValue(damageId, out var value))
		{
			return -1;
		}
		return value;
	}

	public SVisionData? GetVisionData(int visionId)
	{
		if (Array.IndexOf(VisionIdList, visionId) < 0)
		{
			return null;
		}
		return PhantomUtil.GetVisionData(visionId);
	}

	public bool ActivateAbilityVision(EVisionType visionType)
	{
		GameplayAbilityVisionBase? valueOrDefault = GameplayAbilityVisionMap.GetValueOrDefault(visionType);
		if (valueOrDefault is GameplayAbilityVisionMorph incoming)
		{
			TryInterruptConflictMorph(incoming);
		}
		int num;
		if (valueOrDefault == null)
		{
			num = 0;
		}
		else
		{
			num = (valueOrDefault.ActivateAbility() ? 1 : 0);
			if (num != 0 && (visionType == EVisionType.召唤 || visionType == EVisionType.变身 || visionType == EVisionType.驻场))
			{
				SceneTeamController.Instance.EmitEvent(((EntityComponent)this).Entity, EEventName.ActivateAbilityVision, GetVisionId(0));
				VisionTriggerPush(GetVisionId(0));
			}
		}
		return (byte)num != 0;
	}

	public bool EndAbilityVision(EVisionType visionType)
	{
		if (!GameplayAbilityVisionMap.ContainsKey(visionType))
		{
			return false;
		}
		return GameplayAbilityVisionMap[visionType].EndAbility();
	}

	public int GetVisionId(int? pos = null)
	{
		int num = pos ?? GetCurrentPosition();
		if (num < 0 || num >= VisionIdList.Length)
		{
			return 0;
		}
		return VisionIdList[num];
	}

	public int GetVisionControlSkillId()
	{
		VisionSkillInformation? visionControlSkillInfo = VisionControlSkillInfo;
		if (visionControlSkillInfo == null)
		{
			return 0;
		}
		return visionControlSkillInfo.SkillId;
	}

	public bool HandlePress(AkiClient.Game.Aki.Character.Input.Enum.EInputAction action, float time)
	{
		foreach (GameplayAbilityVisionBase value in GameplayAbilityVisionMap.Values)
		{
			if (value.HandlePress(action, time))
			{
				return true;
			}
		}
		return false;
	}

	public void SetCurrentPosition(int pos)
	{
		if (Position != pos)
		{
			Position = pos;
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.EntityVisionPosChanged, pos);
		}
	}

	public int GetCurrentPosition()
	{
		return Position;
	}

	public long GetVisionCreatureDataId()
	{
		int currentPosition = GetCurrentPosition();
		if (VisionInformationList == null || currentPosition < 0 || currentPosition >= VisionInformationList.Count)
		{
			return 0L;
		}
		return MathUtils.Instance.LongToNumber(VisionInformationList[currentPosition].VisionEntityId);
	}

	private void RefreshVisionIdList()
	{
		VisionSkillInformation val = null;
		int currentPosition = -1;
		if (VisionInformationList != null)
		{
			for (int i = 0; i < VisionInformationList.Count; i++)
			{
				VisionSkillInformation val2 = VisionInformationList[i];
				if (val2.Index == 0)
				{
					val = val2;
					currentPosition = i;
					break;
				}
			}
			VisionIdList = new int[VisionInformationList.Count];
			for (int j = 0; j < VisionInformationList.Count; j++)
			{
				VisionIdList[j] = VisionInformationList[j].SkillId;
			}
		}
		else
		{
			VisionIdList = new int[0];
		}
		if (val != null)
		{
			SetCurrentPosition(currentPosition);
			((EntityComponent)this).Entity.GetComponent<CharacterSkillCdComponent>()?.ModifyCdInfo(PhantomUtil.GetSkillGroupId(val.SkillId), PhantomUtil.GetSkillCd(val.SkillId));
		}
		else
		{
			SetCurrentPosition(-1);
		}
		RefreshVisionLevelCache();
	}

	private void RefreshVisionLevelCache()
	{
		VisionLevelByBuffId.Clear();
		VisionLevelByDamageId.Clear();
		if (VisionInformationList == null)
		{
			return;
		}
		foreach (VisionSkillInformation visionInformation in VisionInformationList)
		{
			if (visionInformation.Quality <= 0)
			{
				continue;
			}
			foreach (long skillBuffId in PhantomUtil.GetSkillBuffIds(visionInformation.SkillId))
			{
				VisionLevelByBuffId.TryAdd(skillBuffId, visionInformation.Quality);
			}
			foreach (long skillSettleId in PhantomUtil.GetSkillSettleIds(visionInformation.SkillId))
			{
				VisionLevelByDamageId.TryAdd(skillSettleId, visionInformation.Quality);
			}
		}
	}

	private void OnTeleportStart(bool loading)
	{
		foreach (GameplayAbilityVisionBase value in GameplayAbilityVisionMap.Values)
		{
			value.TeleportStart();
		}
		if (!loading || VisionInformationList == null)
		{
			return;
		}
		foreach (VisionSkillInformation visionInformation in VisionInformationList)
		{
			long visionEntityId = visionInformation.VisionEntityId;
			EntityHandle entity = CreatureModel.Instance.GetEntity(MathUtils.Instance.LongToNumber(visionEntityId));
			if (entity != null && entity.Valid)
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)entity.Entity, enable: false, "OnTeleportStart.SetVisionEnable");
			}
		}
	}

	private void OnTeleportComplete(TeleportContext? teleportContext)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (VisionInformationList == null)
		{
			return;
		}
		foreach (VisionSkillInformation visionInformation in VisionInformationList)
		{
			SVisionData visionData = PhantomUtil.GetVisionData(visionInformation.SkillId);
			if (!((UnrealScriptStructProxy)(object)visionData != (UnrealScriptStructProxy)null) || !(visionData.类型 == TEnumAsByte<EVisionType>.op_Implicit(EVisionType.驻场)))
			{
				continue;
			}
			long visionEntityId = visionInformation.VisionEntityId;
			EntityHandle entity = CreatureModel.Instance.GetEntity(MathUtils.Instance.LongToNumber(visionEntityId));
			if (entity == null || !entity.Valid)
			{
				continue;
			}
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CreatureDataComponent>() : null);
			}
			CreatureDataComponent creatureDataComponent = (CreatureDataComponent)obj;
			if (creatureDataComponent == null)
			{
				continue;
			}
			Nullable config = ConfigSummonCfgById.GetConfig(creatureDataComponent.SummonCfgId, true);
			if (config.HasValue)
			{
				SummonCfg valueOrDefault = config.GetValueOrDefault();
				if (valueOrDefault.InitVisiable)
				{
					CreatureController.Instance.SetEntityEnable((Entity?)(object)entity.Entity, enable: true, "OnTeleportComplete.SetVisionEnable");
				}
			}
		}
	}

	private void OnSkillTargetChanged(EntityHandle? skillTarget, string skillTargetSocket)
	{
		EntityHandle? summonedEntity = PhantomUtil.GetSummonedEntity(((EntityComponent)this).Entity, (ESummonType)1);
		object obj;
		if (summonedEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = summonedEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillComponent>() : null);
		}
		CharacterSkillComponent characterSkillComponent = (CharacterSkillComponent)obj;
		if (characterSkillComponent != null && ((EntityComponent)characterSkillComponent).Valid)
		{
			characterSkillComponent.SkillTarget = skillTarget;
			characterSkillComponent.SkillTargetSocket = skillTargetSocket;
		}
	}

	private void AddVisionInputLayer()
	{
		InputLayer = InputController.Instance.CreateInputLayer(EInputLayer.Vision) as VisionInputLayer;
		if (InputLayer != null)
		{
			EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity);
			if (handleByEntity != null)
			{
				InputLayer.Init(handleByEntity);
				InputController.Instance.AddInputLayer(((ObjectBase)((EntityComponent)this).Entity).Id, InputLayer);
			}
		}
	}

	private void RemoveVisionInputLayer()
	{
		if (InputLayer != null)
		{
			InputController.Instance.RemoveInputLayer(InputLayer);
			InputLayer.Clear();
			InputLayer = null;
		}
	}

	public void InitAbilityVision(EVisionType visionType)
	{
		if (GameplayAbilityVisionMap.ContainsKey(visionType))
		{
			return;
		}
		Func<CharacterVisionComponent, GameplayAbilityVisionBase> func = null;
		(EVisionType, Func<CharacterVisionComponent, GameplayAbilityVisionBase>)[] value = visionTypes.Value;
		for (int i = 0; i < value.Length; i++)
		{
			var (eVisionType, func2) = value[i];
			if (eVisionType == visionType)
			{
				func = func2;
				break;
			}
		}
		if (func != null)
		{
			GameplayAbilityVisionMap[visionType] = GameplayAbilityVisionBase.Spawn(func, this);
		}
	}

	private void TryInterruptConflictMorph(GameplayAbilityVisionMorph incoming)
	{
		foreach (GameplayAbilityVisionBase value in GameplayAbilityVisionMap.Values)
		{
			if (value != incoming && value is GameplayAbilityVisionMorph)
			{
				GameplayAbilityVisionMorph gameplayAbilityVisionMorph = value as GameplayAbilityVisionMorph;
				if (gameplayAbilityVisionMorph.IsMorphActivating && (gameplayAbilityVisionMorph.CanInterruptMorph() || incoming.CanInterruptMorph()))
				{
					gameplayAbilityVisionMorph.InterruptMorph();
				}
			}
		}
	}

	private void VisionTriggerPush(int visionId)
	{
		VisionTriggerPush val = VisionTriggerPush.Create();
		val.NumberId = visionId;
		CombatNet.Instance.Send((EPushMessageId)15171, ((EntityComponent)this).Entity, (IMessage)(object)val);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void VisionTriggerNotify(Entity? entity, VisionTriggerNotify data, CombatCommon? combatCommon = null)
	{
		if (entity != null)
		{
			int numberId = data.NumberId;
			SceneTeamController.Instance.EmitEvent(entity, EEventName.ActivateAbilityVision, numberId);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterVisionComponent characterVisionComponent = (CharacterVisionComponent)(object)componentTemplate;
		if (characterVisionComponent.VisionInformationList == null)
		{
			VisionInformationList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VisionInformationList), "VisionInformationList"))
		{
			return false;
		}
		if (characterVisionComponent.VisionControlSkillInfo == null)
		{
			VisionControlSkillInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VisionControlSkillInfo), "VisionControlSkillInfo"))
		{
			return false;
		}
		if (characterVisionComponent.GameplayAbilityVisionMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GameplayAbilityVisionMap), "GameplayAbilityVisionMap"))
		{
			return false;
		}
		if (characterVisionComponent.VisionIdList == null)
		{
			VisionIdList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VisionIdList), "VisionIdList"))
		{
			return false;
		}
		if (characterVisionComponent.VisionLevelByBuffId != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VisionLevelByBuffId), "VisionLevelByBuffId"))
		{
			return false;
		}
		if (characterVisionComponent.VisionLevelByDamageId != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VisionLevelByDamageId), "VisionLevelByDamageId"))
		{
			return false;
		}
		if (characterVisionComponent.InputLayer == null)
		{
			InputLayer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputLayer), "InputLayer"))
		{
			return false;
		}
		if (characterVisionComponent.VisionTriggerTask == null)
		{
			VisionTriggerTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VisionTriggerTask), "VisionTriggerTask"))
		{
			return false;
		}
		Position = characterVisionComponent.Position;
		return true;
	}
}

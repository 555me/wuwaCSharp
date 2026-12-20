using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class AiPerception : IAiPerception
{
	private const string PROFILE_KEY = "AiPerception_IsActorInSense";

	public readonly HashSet<int> SceneItems = new HashSet<int>();

	private HashSet<int> NewShareAllyLink = new HashSet<int>();

	private readonly HashSet<int> BeShared = new HashSet<int>();

	private readonly HashSet<int> AddedBeShared = new HashSet<int>();

	private readonly List<int> Pending = new List<int>();

	public Dictionary<int, ESenseTargetType> EntitiesInSense = new Dictionary<int, ESenseTargetType>();

	protected Dictionary<int, ESenseTargetType> EntitiesToAdd = new Dictionary<int, ESenseTargetType>();

	private readonly List<int> EntitiesToRemove = new List<int>();

	private readonly Dictionary<int, float> EntitiesRemoveTime = new Dictionary<int, float>();

	private readonly List<EntityHandle> TmpHandles = new List<EntityHandle>();

	private readonly Vector TmpVector;

	private readonly HashSet<int> TmpCheckedTraceType = new HashSet<int>();

	private ECamp Camp;

	private readonly int EntityId;

	private readonly List<AiSenseObject> AiSenseObjects = new List<AiSenseObject>();

	private readonly Dictionary<int, AiSenseObject> ExtraAiSenseObjects = new Dictionary<int, AiSenseObject>();

	private readonly float SquaredShareDist;

	private readonly Dictionary<ESenseTargetType, HashSet<AiSenseObject>> ActivateAiSenseObjects = new Dictionary<ESenseTargetType, HashSet<AiSenseObject>>();

	private int WithAngleHorizontalCount;

	private int WithAngleVerticalCount;

	private UTraceLineElement? LineTrace;

	private bool ForbidAllSense;

	public readonly AiController AiController;

	public readonly Nullable AiSenseGroup;

	private readonly Stat IsActorInSenseStat = Stat.Create("IsActorInSense", "", "");

	private readonly Stat FindNewInSenseActorStat = Stat.Create("FindNewInSenseActor", "", "");

	private readonly Stat FindOutSenseActorStat = Stat.Create("FindOutSenseActor", "", "");

	private readonly Stat SenseActorStat = Stat.Create("SenseActor", "", "");

	private readonly Stat FindShareAllyStat = Stat.Create("FindShareAlly", "", "");

	private readonly Stat RefreshAllEnemiesStat = Stat.Create("RefreshAllEnemies", "", "");

	public AiPerception(AiController aiController, AiSenseGroup aiSenseGroup, AiSense[] aiSenses)
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		AiController = aiController;
		AiSenseGroup = aiSenseGroup;
		EntityId = ((ObjectBase)((EntityComponent)AiController.CharActorComp).Entity).Id;
		Camp = AiController.CharActorComp.Actor.Camp;
		EntitiesInSense[EntityId] = ESenseTargetType.Character;
		ActivateAiSenseObjects[ESenseTargetType.Character] = new HashSet<AiSenseObject>();
		ActivateAiSenseObjects[ESenseTargetType.SceneItem] = new HashSet<AiSenseObject>();
		TmpVector = Vector.Create();
		int num = -1;
		for (int i = 0; i < aiSenses.Length; i++)
		{
			AiSense aiSense = aiSenses[i];
			AiSenseObject aiSenseObject = new AiSenseObject(aiSense);
			AiSenseObjects.Add(aiSenseObject);
			num++;
			if (num <= 0)
			{
				if (aiSenseObject.WithAngleHorizontal)
				{
					WithAngleHorizontalCount++;
				}
				if (aiSenseObject.WithAngleVertical)
				{
					WithAngleVerticalCount++;
				}
				FloatRange value = aiSense.SenseDistanceRange.Value;
				if (value.Max > MaxSenseRange)
				{
					value = aiSense.SenseDistanceRange.Value;
					MaxSenseRange = value.Max;
				}
				Dictionary<ESenseTargetType, HashSet<AiSenseObject>> activateAiSenseObjects = ActivateAiSenseObjects;
				AiSense aiSense2 = aiSenseObject.AiSense;
				activateAiSenseObjects[(ESenseTargetType)aiSense2.SenseTarget].Add(aiSenseObject);
			}
		}
		SquaredShareDist = aiSenseGroup.ShareDis * aiSenseGroup.ShareDis;
		InitTraceInfo();
	}

	private void InitTraceInfo()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		LineTrace = new UTraceLineElement();
		((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)AiController.CharActorComp.Actor;
		((UTraceBaseElement)LineTrace).bIsSingle = true;
		((UTraceBaseElement)LineTrace).bIgnoreSelf = true;
	}

	public override string GetEnableAiSenseDebug()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		string text = "感知配置激活情况: ";
		for (int i = 0; i < AiSenseObjects.Count; i++)
		{
			AiSenseObject aiSenseObject = AiSenseObjects[i];
			AiSense aiSense = AiSenseObjects[i].AiSense;
			int id = aiSense.Id;
			Dictionary<ESenseTargetType, HashSet<AiSenseObject>> activateAiSenseObjects = ActivateAiSenseObjects;
			aiSense = aiSenseObject.AiSense;
			bool flag = activateAiSenseObjects[(ESenseTargetType)aiSense.SenseTarget].Contains(aiSenseObject);
			string text2 = id + ":" + flag + "; ";
			text += text2;
		}
		return text;
	}

	private void EnableAiSenseInternal(AiSenseObject aiSenseObject, bool enable)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<ESenseTargetType, HashSet<AiSenseObject>> activateAiSenseObjects = ActivateAiSenseObjects;
		AiSense aiSense = aiSenseObject.AiSense;
		HashSet<AiSenseObject> hashSet = activateAiSenseObjects[(ESenseTargetType)aiSense.SenseTarget];
		if (hashSet.Contains(aiSenseObject) == enable)
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Actor", ((UnrealUObject)AiController.CharActorComp.Actor).GetName());
		ref(string, object) reference = ref buffer[1];
		aiSense = aiSenseObject.AiSense;
		reference = ("AiSenseObject", aiSense.Id);
		buffer[2] = ("enable", enable);
		instance.Info((ELogModule)97, (ELogAuthor)6, "EnableAiSense", (ReadOnlySpan<(string, object)>)buffer);
		if (enable)
		{
			if (aiSenseObject.WithAngleHorizontal)
			{
				WithAngleHorizontalCount++;
			}
			if (aiSenseObject.WithAngleVertical)
			{
				WithAngleVerticalCount++;
			}
			hashSet.Add(aiSenseObject);
		}
		else
		{
			if (aiSenseObject.WithAngleHorizontal)
			{
				WithAngleHorizontalCount--;
			}
			if (aiSenseObject.WithAngleVertical)
			{
				WithAngleVerticalCount--;
			}
			hashSet.Remove(aiSenseObject);
		}
	}

	public override void SetAiSenseEnable(int index, bool enable)
	{
		if (index >= 0 && AiSenseObjects.Count > index)
		{
			EnableAiSenseInternal(AiSenseObjects[index], enable);
		}
	}

	public override void SetAiSenseEnableWithoutForbidAllSense(bool enable)
	{
		if (AiSenseObjects.Count <= 0)
		{
			return;
		}
		foreach (AiSenseObject aiSenseObject in AiSenseObjects)
		{
			EnableAiSenseInternal(aiSenseObject, enable);
		}
	}

	public override void SetAllAiSenseEnable(bool enable)
	{
		if (!enable)
		{
			foreach (KeyValuePair<int, ESenseTargetType> item in EntitiesInSense)
			{
				if (item.Key != EntityId)
				{
					Entity val = EntitySystem.Instance.Get(item.Key);
					if (val != null)
					{
						SenseActor(val, inSense: false);
					}
				}
			}
			Allies.Clear();
			Enemies.Clear();
			Neutrals.Clear();
			AllEnemies.Clear();
			EntitiesInSense.Clear();
			EntitiesInSense[EntityId] = ESenseTargetType.Character;
		}
		ForbidAllSense = !enable;
		CombatLog instance = CombatLog.Instance;
		CharacterActorComponent? charActorComp = AiController.CharActorComp;
		instance.Info(CombatLog.EDebugModule.Ai, (charActorComp != null) ? ((EntityComponent)charActorComp).Entity : null, "禁用全部感知", ("forbid", (object)ForbidAllSense));
	}

	public override void AddOrRemoveAiSense(int aiSenseId, bool add)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (add && !ExtraAiSenseObjects.ContainsKey(aiSenseId))
		{
			Nullable val = AiConfig.Instance.LoadAiSense(aiSenseId.ToString());
			if (val.HasValue)
			{
				ExtraAiSenseObjects[aiSenseId] = new AiSenseObject(val.Value);
			}
		}
		if (ExtraAiSenseObjects.TryGetValue(aiSenseId, out AiSenseObject value))
		{
			EnableAiSenseInternal(value, add);
		}
	}

	public override void EnableAiSenseByType(int type, bool enable)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		AiSense aiSense;
		foreach (AiSenseObject aiSenseObject in AiSenseObjects)
		{
			aiSense = aiSenseObject.AiSense;
			if (aiSense.SenseType == type)
			{
				EnableAiSenseInternal(aiSenseObject, enable);
			}
		}
		foreach (KeyValuePair<int, AiSenseObject> extraAiSenseObject in ExtraAiSenseObjects)
		{
			aiSense = extraAiSenseObject.Value.AiSense;
			if (aiSense.SenseType == type)
			{
				EnableAiSenseInternal(extraAiSenseObject.Value, enable);
			}
		}
	}

	public override void Clear(bool allClear = true, bool collectEvent = false)
	{
		if (collectEvent)
		{
			foreach (int ally in Allies)
			{
				AiController.AiPerceptionEvents.CollectAiPerceptionEventById(addOrRemove: false, ally, ERelation.Friend);
			}
			foreach (int enemy in Enemies)
			{
				AiController.AiPerceptionEvents.CollectAiPerceptionEventById(addOrRemove: false, enemy, ERelation.Enemy);
			}
			foreach (int neutral in Neutrals)
			{
				AiController.AiPerceptionEvents.CollectAiPerceptionEventById(addOrRemove: false, neutral, ERelation.None);
			}
		}
		Allies.Clear();
		Enemies.Clear();
		Neutrals.Clear();
		SceneItems.Clear();
		AllEnemies.Clear();
		Pending.Clear();
		EntitiesInSense.Clear();
		EntitiesInSense[EntityId] = ESenseTargetType.Character;
		EntitiesToAdd.Clear();
		EntitiesToRemove.Clear();
		EntitiesRemoveTime.Clear();
		if (allClear)
		{
			TmpHandles.Clear();
		}
	}

	public override void Tick()
	{
		CharacterActorComponent? charActorComp = AiController.CharActorComp;
		if (charActorComp == null || !((EntityComponent)charActorComp).Valid)
		{
			return;
		}
		if (!AiSenseGroup.HasValue)
		{
			RefreshAllEnemies();
		}
		else
		{
			if (ForbidAllSense)
			{
				return;
			}
			FindNewInSenseActor();
			FindOutSenseActor();
			foreach (KeyValuePair<int, ESenseTargetType> item in EntitiesToAdd)
			{
				EntitiesInSense[item.Key] = item.Value;
				Entity entity = EntitySystem.Instance.Get(item.Key);
				SenseActor(entity, inSense: true);
			}
			EntitiesToAdd.Clear();
			FindShareAlly();
			RefreshAllEnemies();
		}
	}

	private bool IsActorInSense(Entity entity, bool inSenseBefore, ESenseTargetType senseTargetType, bool debugLog = false)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		Vector actorLocationProxy = AiController.CharActorComp.ActorLocationProxy;
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		bool flag = debugLog && component.CreatureData.IsRole();
		component.ActorLocationProxy.Subtraction(actorLocationProxy, TmpVector);
		double num = TmpVector.SizeSquared();
		float angleHorizontal = 0f;
		float angleVertical = 0f;
		if (WithAngleHorizontalCount > 0 || WithAngleVerticalCount > 0)
		{
			Vector tmpVector = TmpVector;
			FRotator actorRotation = AiController.CharActorComp.ActorRotation;
			FVectorDouble val = TmpVector.ToUeVector(false);
			FVector val2 = FVectorDouble.op_Implicit(ref val);
			FVector val3 = actorRotation.UnrotateVector(ref val2);
			tmpVector.FromUeVector(ref val3);
			if (WithAngleHorizontalCount > 0)
			{
				angleHorizontal = (float)(57.295780181884766 * Math.Atan2(TmpVector.Y, TmpVector.X));
			}
			if (WithAngleVerticalCount > 0)
			{
				angleVertical = (float)(57.295780181884766 * Math.Asin(TmpVector.Z / Math.Sqrt(num)));
			}
		}
		BaseUnifiedStateComponent component2 = entity.GetComponent<BaseUnifiedStateComponent>();
		ECharPositionState positionState = ((component2 != null && ((EntityComponent)component2).Valid) ? component2.PositionState : ECharPositionState.Ground);
		ECharMoveState moveState = ((component2 != null && ((EntityComponent)component2).Valid) ? component2.MoveState : ECharMoveState.Other);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)actorLocationProxy);
		TmpCheckedTraceType.Clear();
		foreach (AiSenseObject item in ActivateAiSenseObjects[senseTargetType])
		{
			if (!item.InArea(num, angleHorizontal, angleVertical, positionState, moveState, inSenseBefore))
			{
				continue;
			}
			AiSense aiSense;
			if (flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("actor", component.Owner);
				ref(string, object) reference = ref buffer[1];
				aiSense = item.AiSense;
				reference = ("CantBeBlock", aiSense.CantBeBlock);
				instance.Info((ELogModule)97, (ELogAuthor)6, "Mingzhongzhigui Ai InArea", (ReadOnlySpan<(string, object)>)buffer);
			}
			aiSense = item.AiSense;
			if (!aiSense.CantBeBlock)
			{
				HashSet<int> tmpCheckedTraceType = TmpCheckedTraceType;
				aiSense = item.AiSense;
				if (tmpCheckedTraceType.Contains(aiSense.BlockType))
				{
					continue;
				}
				UTraceLineElement? lineTrace = LineTrace;
				aiSense = item.AiSense;
				((UTraceBaseElement)lineTrace).SetTraceTypeQuery((ETraceTypeQuery)aiSense.BlockType);
				TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)component.ActorLocationProxy);
				if (TraceElementCommon.Instance.LineTrace(LineTrace, "AiPerception_IsActorInSense"))
				{
					UKuroHitResult hitResult = ((UTraceBaseElement)LineTrace).HitResult;
					if (hitResult.bBlockingHit && hitResult.Actors.Get(0).Get() != component.Owner)
					{
						if (flag)
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							buffer2[0] = ("actor", hitResult.Actors.Get(0).Get());
							buffer2[1] = ("Comp", hitResult.Components.Get(0).Get());
							instance2.Info((ELogModule)97, (ELogAuthor)6, "Mingzhongzhigui Ai Hit", (ReadOnlySpan<(string, object)>)buffer2);
						}
						HashSet<int> tmpCheckedTraceType2 = TmpCheckedTraceType;
						aiSense = item.AiSense;
						tmpCheckedTraceType2.Add(aiSense.BlockType);
						continue;
					}
				}
			}
			return true;
		}
		return false;
	}

	private void FindNewInSenseActor()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Vector actorLocationProxy = AiController.CharActorComp.ActorLocationProxy;
		EntitiesToAdd.Clear();
		foreach (KeyValuePair<ESenseTargetType, HashSet<AiSenseObject>> activateAiSenseObject in ActivateAiSenseObjects)
		{
			ESenseTargetType key = activateAiSenseObject.Key;
			HashSet<AiSenseObject> value = activateAiSenseObject.Value;
			if (value.Count == 0)
			{
				continue;
			}
			float num = 0f;
			foreach (AiSenseObject item in value)
			{
				float x = num;
				AiSense aiSense = item.AiSense;
				FloatRange value2 = aiSense.SenseDistanceRange.Value;
				num = MathF.Max(x, value2.Min);
			}
			CreatureModel.Instance.GetEntitiesInRangeWithLocation(actorLocationProxy, num, (EEntityTypeQuery)((key == ESenseTargetType.Character) ? 496 : 15), TmpHandles);
			foreach (EntityHandle tmpHandle in TmpHandles)
			{
				WorldEntity? entity = tmpHandle.Entity;
				if (entity != null && ((ObjectBase)entity).Valid && ((Entity)tmpHandle.Entity).Active && !EntitiesInSense.ContainsKey(((ObjectBase)tmpHandle.Entity).Id) && IsActorInSense((Entity)(object)tmpHandle.Entity, inSenseBefore: false, key))
				{
					EntitiesToAdd[((ObjectBase)tmpHandle.Entity).Id] = key;
				}
			}
		}
	}

	private void FindOutSenseActor()
	{
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		EntitiesToRemove.Clear();
		foreach (KeyValuePair<int, ESenseTargetType> item in new List<KeyValuePair<int, ESenseTargetType>>(EntitiesInSense))
		{
			int key = item.Key;
			ESenseTargetType value = item.Value;
			if (key == EntityId)
			{
				continue;
			}
			Entity val = EntitySystem.Instance.Get<Entity>(key);
			if (val == null || !((ObjectBase)val).Valid || !val.Active)
			{
				EntitiesInSense.Remove(key);
				EntitiesRemoveTime.Remove(key);
				if (Allies.Remove(key))
				{
					AiController.AiPerceptionEvents.CollectAiRemovePerceptionEventByEntityId(addOrRemove: false, key, ERelation.Friend);
				}
				if (Enemies.Remove(key))
				{
					AiController.AiPerceptionEvents.CollectAiRemovePerceptionEventByEntityId(addOrRemove: false, key, ERelation.Enemy);
				}
				if (Neutrals.Remove(key))
				{
					AiController.AiPerceptionEvents.CollectAiRemovePerceptionEventByEntityId(addOrRemove: false, key, ERelation.None);
				}
				SceneItems.Remove(key);
			}
			else if (IsActorInSense(val, inSenseBefore: true, value))
			{
				EntitiesRemoveTime.Remove(key);
			}
			else
			{
				EntitiesToRemove.Add(key);
			}
		}
		double now = Time.Instance.Now;
		foreach (KeyValuePair<int, float> item2 in new List<KeyValuePair<int, float>>(EntitiesRemoveTime))
		{
			if (now > (double)item2.Value)
			{
				EntitiesInSense.Remove(item2.Key);
				Entity val2 = EntitySystem.Instance.Get<Entity>(item2.Key);
				if (val2 == null || !((ObjectBase)val2).Valid)
				{
					EntitiesRemoveTime.Remove(item2.Key);
					continue;
				}
				SenseActor(val2, inSense: false);
				EntitiesRemoveTime.Remove(item2.Key);
			}
		}
		foreach (int item3 in EntitiesToRemove)
		{
			if (!EntitiesRemoveTime.ContainsKey(item3))
			{
				Dictionary<int, float> entitiesRemoveTime = EntitiesRemoveTime;
				MathUtils instance = MathUtils.Instance;
				AiSenseGroup value2 = AiSenseGroup.Value;
				FloatRange value3 = value2.LoseDelay.Value;
				double num = value3.Min;
				value2 = AiSenseGroup.Value;
				value3 = value2.LoseDelay.Value;
				entitiesRemoveTime[item3] = (float)(now + instance.GetRandomRange(num, (double)value3.Max));
			}
		}
	}

	private void SenseActor(Entity entity, bool inSense)
	{
		int id = ((ObjectBase)entity).Id;
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			ERelation campRelationship = CampUtils.GetCampRelationship(Camp, component.Actor.Camp);
			HashSet<int> hashSet = campRelationship switch
			{
				ERelation.Friend => Allies, 
				ERelation.Enemy => Enemies, 
				_ => Neutrals, 
			};
			if (inSense)
			{
				if (hashSet.Add(id))
				{
					AiController.AiPerceptionEvents.CollectAiPerceptionEventByActorComp(addOrRemove: true, component, campRelationship);
					EventSystem.Instance.Emit<int, Entity>(EEventName.OnAiSenseEntityEnter, EntityId, ((EntityComponent)component).Entity);
				}
			}
			else if (hashSet.Remove(id))
			{
				AiController.AiPerceptionEvents.CollectAiPerceptionEventByActorComp(addOrRemove: false, component, campRelationship);
				EventSystem.Instance.Emit<int, Entity>(EEventName.OnAiSenseEntityLeave, EntityId, ((EntityComponent)component).Entity);
			}
		}
		else if (inSense)
		{
			if (SceneItems.Add(id))
			{
				AiController.AiPerceptionEvents.OnSenseSceneItem(component);
			}
		}
		else
		{
			SceneItems.Remove(id);
		}
	}

	private void FindShareAlly()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		AiSenseGroup value = AiSenseGroup.Value;
		if (value.ShareDis <= 0f)
		{
			return;
		}
		Vector actorLocationProxy = AiController.CharActorComp.ActorLocationProxy;
		CreatureModel instance = CreatureModel.Instance;
		value = AiSenseGroup.Value;
		instance.GetEntitiesInRangeWithLocation(actorLocationProxy, value.ShareDis, (EEntityTypeQuery)496, TmpHandles);
		NewShareAllyLink.Clear();
		NewShareAllyLink.Add(EntityId);
		ECamp camp = AiController.CharActorComp.Actor.Camp;
		foreach (EntityHandle tmpHandle in TmpHandles)
		{
			WorldEntity? entity = tmpHandle.Entity;
			if (entity == null || !((Entity)entity).Active || NewShareAllyLink.Contains(((ObjectBase)tmpHandle.Entity).Id))
			{
				continue;
			}
			CharacterActorComponent component = ((Entity)tmpHandle.Entity).GetComponent<CharacterActorComponent>();
			if (component == null || !((EntityComponent)component).Valid || camp != component.Actor.Camp || Vector.DistSquared(actorLocationProxy, component.ActorLocationProxy) > (double)SquaredShareDist)
			{
				continue;
			}
			NewShareAllyLink.Add(((ObjectBase)tmpHandle.Entity).Id);
			if (!ShareAllyLink.Contains(((ObjectBase)tmpHandle.Entity).Id))
			{
				CharacterAiComponent component2 = ((Entity)tmpHandle.Entity).GetComponent<CharacterAiComponent>();
				if (component2 != null && ((EntityComponent)component2).Valid)
				{
					(component2.AiController.AiPerception as AiPerception)?.BeShared.Add(EntityId);
				}
			}
		}
		foreach (int item in ShareAllyLink)
		{
			if (NewShareAllyLink.Contains(item))
			{
				continue;
			}
			Entity val = EntitySystem.Instance.Get<Entity>(item);
			if (val != null && ((ObjectBase)val).Valid)
			{
				CharacterAiComponent component3 = val.GetComponent<CharacterAiComponent>();
				if (component3 != null && ((EntityComponent)component3).Valid)
				{
					(component3.AiController.AiPerception as AiPerception)?.BeShared.Remove(EntityId);
				}
			}
		}
		HashSet<int> newShareAllyLink = NewShareAllyLink;
		NewShareAllyLink = ShareAllyLink;
		ShareAllyLink = newShareAllyLink;
	}

	private void RefreshAllEnemies()
	{
		AllEnemies.Clear();
		foreach (int enemy in Enemies)
		{
			AllEnemies.Add(enemy);
		}
		AddedBeShared.Clear();
		Pending.Clear();
		AddedBeShared.Add(EntityId);
		foreach (int item in BeShared)
		{
			Pending.Add(item);
			AddedBeShared.Add(item);
		}
		while (Pending.Count > 0)
		{
			List<int> pending = Pending;
			int num = pending[pending.Count - 1];
			Pending.RemoveAt(Pending.Count - 1);
			Entity val = EntitySystem.Instance.Get<Entity>(num);
			if (val == null || !((ObjectBase)val).Valid)
			{
				continue;
			}
			CharacterAiComponent component = val.GetComponent<CharacterAiComponent>();
			if (component == null || !((EntityComponent)component).Valid || component.AiController.AiPerception == null)
			{
				continue;
			}
			foreach (int enemy2 in component.AiController.AiPerception.Enemies)
			{
				AllEnemies.Add(enemy2);
			}
			foreach (int item2 in (component.AiController.AiPerception as AiPerception).BeShared)
			{
				if (AddedBeShared.Add(item2))
				{
					Pending.Add(item2);
				}
			}
		}
	}

	public override void OnEntityCampModified(Entity entity, ECamp oldCamp, ECamp newCamp)
	{
		int id = ((ObjectBase)entity).Id;
		CharacterAiComponent? charAiDesignComp = AiController.CharAiDesignComp;
		if (id == ((charAiDesignComp != null) ? new int?(((ObjectBase)((EntityComponent)charAiDesignComp).Entity).Id) : ((int?)null)))
		{
			Camp = AiController.CharActorComp.Actor.Camp;
			Clear(allClear: false, collectEvent: true);
		}
		else
		{
			if (!EntitiesInSense.TryGetValue(((ObjectBase)entity).Id, out var value) || value != ESenseTargetType.Character)
			{
				return;
			}
			ERelation campRelationship = CampUtils.GetCampRelationship(Camp, oldCamp);
			ERelation campRelationship2 = CampUtils.GetCampRelationship(Camp, newCamp);
			if (campRelationship == campRelationship2)
			{
				return;
			}
			bool flag;
			switch (campRelationship)
			{
			case ERelation.Enemy:
				flag = Enemies.Remove(((ObjectBase)entity).Id);
				AllEnemies.Remove(((ObjectBase)entity).Id);
				break;
			case ERelation.Friend:
				flag = Allies.Remove(((ObjectBase)entity).Id);
				break;
			default:
				flag = Neutrals.Remove(((ObjectBase)entity).Id);
				break;
			}
			if (flag)
			{
				AiController.AiPerceptionEvents.CollectAiPerceptionEventById(addOrRemove: false, ((ObjectBase)entity).Id, campRelationship);
				switch (campRelationship2)
				{
				case ERelation.Enemy:
					Enemies.Add(((ObjectBase)entity).Id);
					AllEnemies.Add(((ObjectBase)entity).Id);
					break;
				case ERelation.Friend:
					Allies.Add(((ObjectBase)entity).Id);
					break;
				default:
					Neutrals.Add(((ObjectBase)entity).Id);
					break;
				}
				AiController.AiPerceptionEvents.CollectAiPerceptionEventById(addOrRemove: true, ((ObjectBase)entity).Id, campRelationship2);
			}
		}
	}
}

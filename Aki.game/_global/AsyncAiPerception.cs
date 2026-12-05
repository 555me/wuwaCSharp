using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Core.Model;
using CSharpScript.Game.Common.Event;
using CSharpScript.Typing;
using UnrealEngine;

public class AsyncAiPerception : IAiPerception, IStaticVariableResetter
{
	public int AiPerceptionDataHandle;

	public readonly HashSet<int> SceneItems = new HashSet<int>();

	private HashSet<int> NewShareAllyLink = new HashSet<int>();

	private readonly HashSet<int> BeShared = new HashSet<int>();

	private readonly HashSet<int> AddedBeShared = new HashSet<int>();

	private readonly List<int> Pending = new List<int>();

	private TMap<int, byte> EntitiesInSense;

	private TMap<int, byte> EntitiesToAdd;

	private TArray<int> EntitiesNotSense;

	private TMap<int, double> EntitiesRemoveTime;

	private readonly List<EntityHandle> TmpHandles = new List<EntityHandle>();

	private ECamp Camp;

	private readonly int EntityId;

	private readonly List<AsyncAiSenseObject> AiSenseObjects = new List<AsyncAiSenseObject>();

	private readonly Dictionary<int, AsyncAiSenseObject> ExtraAiSenseObjects = new Dictionary<int, AsyncAiSenseObject>();

	private readonly float SquaredShareDist;

	private bool ForbidAllSense;

	private int OnLastDemotableTickHandle;

	private readonly Dictionary<AsyncAiSenseObject, bool> EnableAiSenseObjectMap = new Dictionary<AsyncAiSenseObject, bool>();

	private readonly AiController AiController;

	public readonly Nullable AiSenseGroup;

	private int LastTickFrame = -1;

	private UTraceLineElement? LineTrace;

	private FAIAsyncPerceptionCallback? _asyncPerceptionCallback;

	private static Stat AfterAsyncTaskStat;

	private static Stat SenseActorStat;

	private static Stat FindShareAllyStat;

	private static Stat RefreshAllEnemiesStat;

	private int DisableAllAiSenseFrame = -1;

	private int ClearFrame = -1;

	static AsyncAiPerception()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		AfterAsyncTaskStat = Stat.Create("AsyncAiPerception.AfterAsyncTask", "", "");
		SenseActorStat = Stat.Create("AsyncAiPerception.SenseActor", "", "");
		FindShareAllyStat = Stat.Create("AsyncAiPerception.FindShareAlly", "", "");
		RefreshAllEnemiesStat = Stat.Create("AsyncAiPerception.RefreshAllEnemies", "", "");
	}

	public static void ResetStaticDefaultValue()
	{
		AfterAsyncTaskStat = null;
		SenseActorStat = null;
		FindShareAllyStat = null;
		RefreshAllEnemiesStat = null;
	}

	public unsafe AsyncAiPerception(AiController aiController, AiSenseGroup aiSenseGroup, AiSense[] aiSenses)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		AiController = aiController;
		AiSenseGroup = aiSenseGroup;
		EntityId = ((ObjectBase)((EntityComponent)AiController.CharActorComp).Entity).Id;
		AiPerceptionDataHandle = UKuroJsModelFunctionLibrary.CreateAiPerceptionData(EntityId);
		int aiPerceptionDataHandle = AiPerceptionDataHandle;
		AiSenseGroup value = AiSenseGroup.Value;
		FloatRange value2 = value.LoseDelay.Value;
		float min = value2.Min;
		value = AiSenseGroup.Value;
		value2 = value.LoseDelay.Value;
		FVector2D val = new FVector2D(min, value2.Max);
		UKuroJsModelFunctionLibrary.SetAiPerceptionDataAiSenseGroupLoseDelayRange(aiPerceptionDataHandle, ref val);
		TsBaseCharacter actor = AiController.CharActorComp.Actor;
		nint zero = IntPtr.Zero;
		nint zero2 = IntPtr.Zero;
		nint zero3 = IntPtr.Zero;
		nint zero4 = IntPtr.Zero;
		if (FKuroJsModelCSharpInterface.GetAiPerceptionDataMap(AiPerceptionDataHandle, ref zero, ref zero2, ref zero3, ref zero4))
		{
			EntitiesInSense = new TMap<int, byte>(zero, (UnrealObject)(object)actor);
			EntitiesToAdd = new TMap<int, byte>(zero2, (UnrealObject)(object)actor);
			EntitiesRemoveTime = new TMap<int, double>(zero3, (UnrealObject)(object)actor);
			EntitiesNotSense = new TArray<int>(zero4, (UnrealObject)(object)actor);
		}
		else
		{
			EntitiesInSense = new TMap<int, byte>();
			EntitiesToAdd = new TMap<int, byte>();
			EntitiesRemoveTime = new TMap<int, double>();
			EntitiesNotSense = new TArray<int>();
		}
		Camp = AiController.CharActorComp.Actor.Camp;
		EntitiesInSense.Add(EntityId, (byte)0);
		int num = -1;
		for (int i = 0; i < aiSenses.Length; i++)
		{
			AiSense aiSense = aiSenses[i];
			AsyncAiSenseObject asyncAiSenseObject = new AsyncAiSenseObject(aiSense);
			AiSenseObjects.Add(asyncAiSenseObject);
			num++;
			if (num <= 0)
			{
				if (((FAiSenseObject)asyncAiSenseObject.AiSenseObjectData).WithAngleHorizontal)
				{
					UKuroJsModelFunctionLibrary.IncrementAiPerceptionDataWithAngleHorizontalCount(AiPerceptionDataHandle);
				}
				if (((FAiSenseObject)asyncAiSenseObject.AiSenseObjectData).WithAngleVertical)
				{
					UKuroJsModelFunctionLibrary.IncrementAiPerceptionDataWithAngleVerticalCount(AiPerceptionDataHandle);
				}
				value2 = aiSense.SenseDistanceRange.Value;
				if (value2.Max > MaxSenseRange)
				{
					value2 = aiSense.SenseDistanceRange.Value;
					MaxSenseRange = value2.Max;
				}
				asyncAiSenseObject.AiPerceptionDataHandle = AiPerceptionDataHandle;
				int aiPerceptionDataHandle2 = AiPerceptionDataHandle;
				AiSense aiSense2 = asyncAiSenseObject.AiSense;
				FKuroJsModelCSharpInterface.AddActivateAiSenseObjects(aiPerceptionDataHandle2, (byte)aiSense2.SenseTarget, (void*)asyncAiSenseObject.AiSenseObjectData);
			}
		}
		float squaredShareDist;
		if (!AiSenseGroup.HasValue)
		{
			squaredShareDist = 0f;
		}
		else
		{
			value = AiSenseGroup.Value;
			float shareDis = value.ShareDis;
			value = AiSenseGroup.Value;
			squaredShareDist = shareDis * value.ShareDis;
		}
		SquaredShareDist = squaredShareDist;
		if (SquaredShareDist > 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? charActorComp = AiController.CharActorComp;
			reference = ("Actor", (charActorComp != null) ? ((UnrealUObject)charActorComp.Actor).GetName() : null);
			ref(string, object) reference2 = ref buffer[1];
			value = AiSenseGroup.Value;
			reference2 = ("AiSenseGroup", value.Id);
			instance.Warn((ELogModule)95, (ELogAuthor)6, "共享感知距离应该不需要再是用了", (ReadOnlySpan<(string, object)>)buffer);
		}
		OnLastDemotableTickHandle = TickProcessSystem.Instance.RegisterTickProcess((ETickingGroup)6, true, (Action<float>)OnLastDemotableTick, "AsyncAiPerception");
	}

	public override void Tick()
	{
		if (Time.Instance.Frame == Time.Instance.LastPauseTimeFrame || Time.Instance.Frame == Time.Instance.LastResumeTimeFrame || Time.Instance.Frame == Time.Instance.LastResumeTimeFrame + 1)
		{
			return;
		}
		CharacterActorComponent? charActorComp = AiController.CharActorComp;
		if (charActorComp == null || !((EntityComponent)charActorComp).Valid)
		{
			return;
		}
		if (!AiSenseGroup.HasValue)
		{
			RefreshAllEnemies();
		}
		else if (!ForbidAllSense)
		{
			if (LastTickFrame == Time.Instance.Frame)
			{
				Log.Instance.Info((ELogModule)95, (ELogAuthor)37, "[AsyncAiPerception::Tick] Execute twice or more in one frame. Error!!!!", default(ReadOnlySpan<(string, object)>));
				return;
			}
			LastTickFrame = Time.Instance.Frame;
			StartAsyncTask();
		}
	}

	private void StartAsyncTask()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		if (AiPerceptionDataHandle == 0)
		{
			return;
		}
		if (AiConfig.Instance.CppAsyncAiPerception)
		{
			if (LineTrace == null)
			{
				LineTrace = new UTraceLineElement();
				((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)AiController.CharActorComp.Actor;
				((UTraceBaseElement)LineTrace).bIsSingle = true;
				((UTraceBaseElement)LineTrace).bIgnoreSelf = true;
			}
			FAIAsyncPerceptionCallback val = _asyncPerceptionCallback ?? (_asyncPerceptionCallback = DelegateUtils.ToManualReleaseDelegate<FAIAsyncPerceptionCallback>((Delegate)new Action(AfterAsyncTask)));
			FKuroAIPerceptionUtils.StartAsyncAiPerception(ref val, AiPerceptionDataHandle, Time.Instance.Now, LineTrace);
		}
		else
		{
			AfterAsyncTask();
		}
	}

	private void AfterAsyncTask()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		if (AiPerceptionDataHandle == 0 || (ClearFrame != -1 && ClearFrame <= Time.Instance.Frame))
		{
			return;
		}
		EntitySystem instance = EntitySystem.Instance;
		Enumerator<int, byte> enumerator = EntitiesInSense.Keys.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				int current = enumerator.Current;
				if (current == EntityId)
				{
					continue;
				}
				Entity val = instance.Get<Entity>(current);
				if (val == null || !((ObjectBase)val).Valid || !val.Active)
				{
					EntitiesInSense.Remove(current);
					EntitiesRemoveTime.Remove(current);
					if (Allies.Remove(current))
					{
						AiController.AiPerceptionEvents.CollectAiPerceptionEventById(addOrRemove: false, current, ERelation.Friend);
					}
					if (Enemies.Remove(current))
					{
						AiController.AiPerceptionEvents.CollectAiPerceptionEventById(addOrRemove: false, current, ERelation.Enemy);
					}
					if (Neutrals.Remove(current))
					{
						AiController.AiPerceptionEvents.CollectAiPerceptionEventById(addOrRemove: false, current, ERelation.None);
					}
					SceneItems.Remove(current);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		int num = EntitiesNotSense.Num();
		for (int i = 0; i < num; i++)
		{
			int num2 = EntitiesNotSense.Get(i);
			Entity val2 = instance.Get<Entity>(num2);
			if (val2 != null && ((ObjectBase)val2).Valid)
			{
				SenseActor(val2, inSense: false);
			}
		}
		EntitiesNotSense.Empty(true);
		Enumerator<int, byte> enumerator2 = EntitiesToAdd.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				var (num4, b2) = enumerator2.Current;
				Entity val3 = instance.Get<Entity>(num4);
				if (val3 != null && val3.Active)
				{
					EntitiesInSense[num4] = b2;
					val3 = instance.Get<Entity>(num4);
					if (val3 != null && ((ObjectBase)val3).Valid)
					{
						SenseActor(val3, inSense: true);
					}
				}
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		EntitiesToAdd.Empty(0);
		FindShareAlly();
		RefreshAllEnemies();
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
					(component2.AiController.AiPerception as AsyncAiPerception)?.BeShared.Add(EntityId);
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
					(component3.AiController.AiPerception as AsyncAiPerception)?.BeShared.Remove(EntityId);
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
			if (!(component.AiController.AiPerception is AsyncAiPerception asyncAiPerception))
			{
				continue;
			}
			foreach (int item2 in asyncAiPerception.BeShared)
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
		if (AiPerceptionDataHandle == 0)
		{
			return;
		}
		int id = ((ObjectBase)entity).Id;
		CharacterAiComponent? charAiDesignComp = AiController.CharAiDesignComp;
		if (id == ((charAiDesignComp != null) ? new int?(((ObjectBase)((EntityComponent)charAiDesignComp).Entity).Id) : ((int?)null)))
		{
			Camp = AiController.CharActorComp.Actor.Camp;
			Clear(allClear: false, collectEvent: true);
			return;
		}
		byte b = 0;
		if (!FKuroJsModelCSharpInterface.GetEntitySenseType(AiPerceptionDataHandle, ((ObjectBase)entity).Id, ref b) || b != 0)
		{
			return;
		}
		ERelation campRelationship = CampUtils.GetCampRelationship(Camp, oldCamp);
		ERelation campRelationship2 = CampUtils.GetCampRelationship(Camp, newCamp);
		if (campRelationship == campRelationship2)
		{
			return;
		}
		bool flag = false;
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

	public unsafe override string GetEnableAiSenseDebug()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		string text = "感知配置激活情况: ";
		AiSense aiSense;
		for (int i = 0; i < AiSenseObjects.Count; i++)
		{
			AsyncAiSenseObject asyncAiSenseObject = AiSenseObjects[i];
			aiSense = AiSenseObjects[i].AiSense;
			int id = aiSense.Id;
			int aiPerceptionDataHandle = AiPerceptionDataHandle;
			aiSense = asyncAiSenseObject.AiSense;
			bool flag = FKuroJsModelCSharpInterface.ContainsActivateAiSenseObjects(aiPerceptionDataHandle, (byte)aiSense.SenseTarget, (void*)asyncAiSenseObject.AiSenseObjectData);
			string text2 = id + ":" + flag + "; ";
			text += text2;
		}
		foreach (AsyncAiSenseObject value in ExtraAiSenseObjects.Values)
		{
			aiSense = value.AiSense;
			int id2 = aiSense.Id;
			int aiPerceptionDataHandle2 = AiPerceptionDataHandle;
			aiSense = value.AiSense;
			bool flag2 = FKuroJsModelCSharpInterface.ContainsActivateAiSenseObjects(aiPerceptionDataHandle2, (byte)aiSense.SenseTarget, (void*)value.AiSenseObjectData);
			string text3 = id2 + ":" + flag2 + "; ";
			text += text3;
		}
		return text;
	}

	private void EnableAiSenseInternal(AsyncAiSenseObject aiSenseObject, bool enable)
	{
		EnableAiSenseObjectMap[aiSenseObject] = enable;
	}

	private unsafe void OnLastEnableAiSenseInternal(AsyncAiSenseObject aiSenseObject, bool enable)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		int aiPerceptionDataHandle = AiPerceptionDataHandle;
		AiSense aiSense = aiSenseObject.AiSense;
		if (FKuroJsModelCSharpInterface.ContainsActivateAiSenseObjects(aiPerceptionDataHandle, (byte)aiSense.SenseTarget, (void*)aiSenseObject.AiSenseObjectData) == enable)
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
		instance.Info((ELogModule)95, (ELogAuthor)6, "EnableAiSense", (ReadOnlySpan<(string, object)>)buffer);
		if (enable)
		{
			if (((FAiSenseObject)aiSenseObject.AiSenseObjectData).WithAngleHorizontal)
			{
				UKuroJsModelFunctionLibrary.IncrementAiPerceptionDataWithAngleHorizontalCount(AiPerceptionDataHandle);
			}
			if (((FAiSenseObject)aiSenseObject.AiSenseObjectData).WithAngleVertical)
			{
				UKuroJsModelFunctionLibrary.IncrementAiPerceptionDataWithAngleVerticalCount(AiPerceptionDataHandle);
			}
			aiSenseObject.AiPerceptionDataHandle = AiPerceptionDataHandle;
			int aiPerceptionDataHandle2 = AiPerceptionDataHandle;
			aiSense = aiSenseObject.AiSense;
			FKuroJsModelCSharpInterface.AddActivateAiSenseObjects(aiPerceptionDataHandle2, (byte)aiSense.SenseTarget, (void*)aiSenseObject.AiSenseObjectData);
		}
		else
		{
			if (((FAiSenseObject)aiSenseObject.AiSenseObjectData).WithAngleHorizontal)
			{
				UKuroJsModelFunctionLibrary.DecrementAiPerceptionDataWithAngleHorizontalCount(AiPerceptionDataHandle);
			}
			if (((FAiSenseObject)aiSenseObject.AiSenseObjectData).WithAngleVertical)
			{
				UKuroJsModelFunctionLibrary.DecrementAiPerceptionDataWithAngleVerticalCount(AiPerceptionDataHandle);
			}
			int aiPerceptionDataHandle3 = AiPerceptionDataHandle;
			aiSense = aiSenseObject.AiSense;
			FKuroJsModelCSharpInterface.RemoveActivateAiSenseObjects(aiPerceptionDataHandle3, (byte)aiSense.SenseTarget, (void*)aiSenseObject.AiSenseObjectData);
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
		foreach (AsyncAiSenseObject aiSenseObject in AiSenseObjects)
		{
			EnableAiSenseInternal(aiSenseObject, enable);
		}
	}

	public override void SetAllAiSenseEnable(bool enable)
	{
		if (!enable)
		{
			DisableAllAiSenseFrame = Time.Instance.Frame;
		}
		ForbidAllSense = !enable;
		CombatLog instance = CombatLog.Instance;
		CharacterActorComponent? charActorComp = AiController.CharActorComp;
		instance.Info(CombatLog.EDebugModule.Ai, (charActorComp != null) ? ((EntityComponent)charActorComp).Entity : null, "禁用全部感知", ("forbid", (object)ForbidAllSense));
	}

	private void OnLastSetAllAiSenseEnable(float deltaTime)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (AiPerceptionDataHandle == 0 || !ForbidAllSense)
		{
			return;
		}
		EntitySystem instance = EntitySystem.Instance;
		Enumerator<int, byte> enumerator = EntitiesInSense.Keys.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				int current = enumerator.Current;
				if (current != EntityId)
				{
					Entity val = instance.Get<Entity>(current);
					if (val != null)
					{
						SenseActor(val, inSense: false);
					}
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		Allies.Clear();
		Enemies.Clear();
		Neutrals.Clear();
		AllEnemies.Clear();
		EntitiesInSense.Empty(0);
		EntitiesInSense.Add(EntityId, (byte)0);
	}

	public override void AddOrRemoveAiSense(int aiSenseId, bool add)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (add && !ExtraAiSenseObjects.ContainsKey(aiSenseId))
		{
			Nullable val = AiConfig.Instance.LoadAiSense(aiSenseId.ToString());
			if (val.HasValue)
			{
				ExtraAiSenseObjects[aiSenseId] = new AsyncAiSenseObject(val.Value);
			}
		}
		if (ExtraAiSenseObjects.TryGetValue(aiSenseId, out AsyncAiSenseObject value))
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
		foreach (AsyncAiSenseObject aiSenseObject in AiSenseObjects)
		{
			aiSense = aiSenseObject.AiSense;
			if (aiSense.SenseType == type)
			{
				EnableAiSenseInternal(aiSenseObject, enable);
			}
		}
		foreach (AsyncAiSenseObject value in ExtraAiSenseObjects.Values)
		{
			aiSense = value.AiSense;
			if (aiSense.SenseType == type)
			{
				EnableAiSenseInternal(value, enable);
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
		ClearFrame = Time.Instance.Frame;
		if (!allClear)
		{
			return;
		}
		if (_asyncPerceptionCallback != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(AfterAsyncTask));
			_asyncPerceptionCallback = null;
		}
		TmpHandles.Clear();
		foreach (AsyncAiSenseObject aiSenseObject in AiSenseObjects)
		{
			aiSenseObject.Clear();
		}
		if (AiPerceptionDataHandle != 0)
		{
			UKuroJsModelFunctionLibrary.DestroyAiPerceptionData(AiPerceptionDataHandle);
			AiPerceptionDataHandle = 0;
		}
		if (OnLastDemotableTickHandle > 0)
		{
			TickProcessSystem.Instance.UnregisterTickProcess(OnLastDemotableTickHandle);
			OnLastDemotableTickHandle = 0;
		}
	}

	private void OnLastClear(float deltaTime)
	{
		if (AiPerceptionDataHandle != 0)
		{
			EntitiesInSense.Empty(0);
			EntitiesInSense.Add(EntityId, (byte)0);
			EntitiesToAdd.Empty(0);
		}
	}

	private void OnLastDemotableTick(float deltaTime)
	{
		if (ClearFrame != -1 && ClearFrame <= Time.Instance.Frame)
		{
			ClearFrame = -1;
			OnLastClear(deltaTime);
		}
		if (DisableAllAiSenseFrame == Time.Instance.Frame)
		{
			OnLastSetAllAiSenseEnable(deltaTime);
		}
		if (EnableAiSenseObjectMap.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<AsyncAiSenseObject, bool> item in EnableAiSenseObjectMap)
		{
			OnLastEnableAiSenseInternal(item.Key, item.Value);
		}
		EnableAiSenseObjectMap.Clear();
	}
}

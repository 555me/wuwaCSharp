using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Typing;
using UnrealEngine;
using UnrealEngine.Extension;

public class ActorSystem : Singleton
{
	public const int DEFAULT_CAPACITY = 300;

	public const int ACCESS_WEIGHT = 1;

	public const int FRESHNESS_WIGHT = 1;

	public const int COST_WIGHT = 10;

	public const int INDEX_WIGHT = 5;

	public const float COST_DECAY_RATE = 0.5f;

	public bool Enable = true;

	public EActorSystemState State;

	private int CapacityInternal = 300;

	private int SizeInternal;

	private readonly PriorityQueue<Entry> Queue = new PriorityQueue<Entry>(Entry.Compare);

	private readonly Dictionary<TWeakObjectPtr<UClass>, Entry> Cache = new Dictionary<TWeakObjectPtr<UClass>, Entry>();

	private readonly Dictionary<TWeakObjectPtr<UClass>, int> References = new Dictionary<TWeakObjectPtr<UClass>, int>();

	private readonly Dictionary<TWeakObjectPtr<UClass>, int> Budget = new Dictionary<TWeakObjectPtr<UClass>, int>();

	private readonly List<PendingActor> Pending = new List<PendingActor>();

	private readonly Dictionary<int, string> Reason = new Dictionary<int, string>();

	private readonly Dictionary<AActor, int> ActorReason = new Dictionary<AActor, int>();

	private float DecayRate = 0.99666667f;

	private float HitCount;

	private float MissCount;

	private int ReasonId;

	private readonly Stat GetStat = Stat.Create("ActorSystem.Get");

	private readonly Stat PutStat = Stat.Create("ActorSystem.Put");

	private readonly Stat SpawnStat = Stat.Create("ActorSystem.Spawn");

	private readonly Stat DestroyStat = Stat.Create("ActorSystem.Destroy");

	private readonly Stat SetBudgetStat = Stat.Create("ActorSystem.SetBudget");

	private readonly Dictionary<TWeakObjectPtr<UClass>, Stat> GetStatMap = new Dictionary<TWeakObjectPtr<UClass>, Stat>();

	private readonly Dictionary<TWeakObjectPtr<UClass>, Stat> PutStatMap = new Dictionary<TWeakObjectPtr<UClass>, Stat>();

	private readonly Dictionary<TWeakObjectPtr<UClass>, Stat> SpawnStatMap = new Dictionary<TWeakObjectPtr<UClass>, Stat>();

	private readonly Dictionary<TWeakObjectPtr<UClass>, Stat> DestroyStatMap = new Dictionary<TWeakObjectPtr<UClass>, Stat>();

	private readonly Dictionary<TWeakObjectPtr<UClass>, Stat> SetBudgetStatMap = new Dictionary<TWeakObjectPtr<UClass>, Stat>();

	private static ActorSystem? _instance;

	public int Size => SizeInternal;

	public int Capacity
	{
		get
		{
			return CapacityInternal;
		}
		set
		{
			if (value < 2)
			{
				Log.Instance.Error((ELogModule)8, (ELogAuthor)1, "容量错误", ("capacity", (object)value));
				return;
			}
			DecayRate = 1f - 1f / (float)value;
			HitCount = HitCount / (float)CapacityInternal * (float)value;
			MissCount = MissCount / (float)CapacityInternal * (float)value;
			CapacityInternal = value;
			while (SizeInternal > value || Queue.Size > value)
			{
				Evict();
			}
		}
	}

	public float HitRate
	{
		get
		{
			if (!(HitCount > 0f))
			{
				return 0f;
			}
			return HitCount / (HitCount + MissCount);
		}
	}

	public static ActorSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ActorSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UKuroActorManager.InitActorManager();
		SetBudget(AEffectSystemActor.StaticClass(), 100);
		TickSystem.Instance.Add(Tick, "ActorSystem.Tick", (ETickingGroup)2, tickEvenPaused: true);
	}

	public AActor? Get(UClassStackOnlyPtr ueClassPtr, FTransformDouble transform, AActor? owner = null, bool bForceReset = true)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Get<AActor>(ueClassPtr, transform, owner, bForceReset);
	}

	public T? Get<T>(UClassStackOnlyPtr ueClassPtr, FTransformDouble transform, AActor? owner = null, bool bForceReset = true) where T : AActor
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckClass(ueClassPtr))
		{
			return default;
		}
		TWeakObjectPtr<UClass> val = ClassExtension.ToWeakClass(ueClassPtr);
		CreateStat(GetStatMap, val, "ActorSystem.Get.");
		if (!Enable || State != EActorSystemState.Ready)
		{
			return Spawn<T>(ueClassPtr, transform, owner);
		}
		if (!Cache.TryGetValue(val, out Entry value))
		{
			value = new Entry(val, Budget.GetValueOrDefault(val, 0));
			double milliseconds = KuroTime.GetMilliseconds64();
			T result = SpawnAsPoolActor<T>(ueClassPtr, val, transform, owner);
			value.Touch(KuroTime.GetMilliseconds64() - milliseconds);
			Queue.Push(value);
			Cache[val] = value;
			HitCount *= DecayRate;
			MissCount = MissCount * DecayRate + 1f;
			return result;
		}
		Dictionary<AActor, int> values = value.Values;
		AActor val2 = null;
		while (values.Count > 0)
		{
			int num = 0;
			using (Dictionary<AActor, int>.Enumerator enumerator = values.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<AActor, int> current = enumerator.Current;
					val2 = current.Key;
					num = current.Value;
				}
			}
			values.Remove(val2);
			SizeInternal--;
			string valueOrDefault = Reason.GetValueOrDefault(num);
			if (val2 == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Target", val2);
				buffer[1] = ("ueClass", val.GetName());
				buffer[2] = ("Reason", valueOrDefault);
				instance.Warn((ELogModule)187, (ELogAuthor)1, "对象不存在", buffer);
				val2 = null;
				continue;
			}
			if (!((UnrealObject)val2).IsValid())
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("Target", val2);
				buffer2[1] = ("ueClass", val.GetName());
				buffer2[2] = ("Reason", valueOrDefault);
				instance2.Warn((ELogModule)187, (ELogAuthor)1, "对象无效", buffer2);
				val2 = null;
				continue;
			}
			val2.OnEndPlay.Remove((Action<AActor, TEnumAsByte<EEndPlayReason>>)OnEndPlay);
			UWorld world = UObjectExtensions.GetWorld((UObject)(object)val2);
			UClassStackOnlyPtr val3;
			if (world == null || !((UnrealObject)world).IsValid())
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("ueClass", val.GetName());
				buffer3[1] = ("Reason", valueOrDefault);
				instance3.Warn((ELogModule)187, (ELogAuthor)1, "Actor所属World无效", buffer3);
				List<PendingActor> pending = Pending;
				PendingActor pendingActor = new PendingActor
				{
					Actor = val2
				};
				val3 = ((UnrealUObject)val2).GetClass();
				pendingActor.Klass = val3.GetName();
				pendingActor.ReasonId = num;
				pending.Add(pendingActor);
				val2 = null;
				continue;
			}
			if (bForceReset)
			{
				if (!ActorPoolGuard.PrepareActorBeforeDePool(val2))
				{
					Log instance4 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
					buffer4[0] = ("ueClass", val.GetName());
					buffer4[1] = ("Reason", valueOrDefault);
					instance4.Warn((ELogModule)187, (ELogAuthor)1, "Actor出池重置失败", buffer4);
					List<PendingActor> pending2 = Pending;
					PendingActor pendingActor2 = new PendingActor
					{
						Actor = val2
					};
					val3 = ((UnrealUObject)val2).GetClass();
					pendingActor2.Klass = val3.GetName();
					pendingActor2.ReasonId = num;
					pending2.Add(pendingActor2);
					val2 = null;
					continue;
				}
				val2.OnDestroyed.Remove((Action<AActor>)SubReference);
				val2.OnDestroyed.Add((Action<AActor>)SubReference);
			}
			ActorReason.Remove(val2);
			Reason.Remove(num);
			val2.D_K2_SetActorTransform(in transform, bSweep: false, null, bTeleport: true);
			if (owner != null)
			{
				val2.SetOwner(owner);
			}
			break;
		}
		if (val2 != null)
		{
			value.Touch();
			Queue.Update(value);
			HitCount = HitCount * DecayRate + 1f;
			MissCount *= DecayRate;
			return (T)(object)((val2 is T) ? val2 : null);
		}
		double milliseconds2 = KuroTime.GetMilliseconds64();
		T result2 = SpawnAsPoolActor<T>(ueClassPtr, val, transform, owner);
		value.Touch(KuroTime.GetMilliseconds64() - milliseconds2);
		Queue.Update(value);
		HitCount *= DecayRate;
		MissCount = MissCount * DecayRate + 1f;
		return result2;
	}

	public bool Put(string reason, AActor? actor, TClearFunction? clearFunc = null)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Target", actor);
			buffer[1] = ("Reason", reason);
			instance.Warn((ELogModule)187, (ELogAuthor)1, "对象不存在", buffer);
			return false;
		}
		if (!Enable || State != EActorSystemState.Ready)
		{
			UKuroActorManager.DestroyActor(actor);
			return true;
		}
		if (!UKuroActorManager.IsPooledActor(actor))
		{
			UKuroActorManager.DestroyActor(actor);
			return false;
		}
		UClassStackOnlyPtr val = ((UnrealUObject)actor).GetClass();
		TWeakObjectPtr<UClass> val2 = ClassExtension.ToWeakClass(val);
		if (ActorReason.TryGetValue(actor, out var value))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("ueClass", val.GetName());
			buffer2[1] = ("OldReason", Reason.GetValueOrDefault(value));
			buffer2[2] = ("Reason", reason);
			instance2.Warn((ELogModule)187, (ELogAuthor)9, "Actor被重复入池！", buffer2);
			return false;
		}
		if (UObjectExtensions.GetWorld((UObject)(object)actor) == null || !((UnrealObject)UObjectExtensions.GetWorld((UObject)(object)actor)).IsValid())
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("ueClass", val.GetName());
			buffer3[1] = ("Reason", reason);
			instance3.Warn((ELogModule)187, (ELogAuthor)1, "World无效或者World发生改变", buffer3);
			UKuroActorManager.DestroyActor(actor);
			return false;
		}
		CreateStat(PutStatMap, val2, "ActorSystem.Put.");
		actor.OnDestroyed.Remove((Action<AActor>)SubReference);
		if (!ActorPoolGuard.CleanActorBeforeEnPool(actor, clearFunc))
		{
			UKuroActorManager.DestroyActor(actor);
			return false;
		}
		actor.OnDestroyed.Add((Action<AActor>)SubReference);
		actor.OnEndPlay.Add((Action<AActor, TEnumAsByte<EEndPlayReason>>)OnEndPlay);
		int num = ++ReasonId;
		Reason[num] = reason;
		ActorReason[actor] = num;
		if (Cache.TryGetValue(val2, out Entry value2))
		{
			if (value2.Values.TryGetValue(actor, out var value3))
			{
				string valueOrDefault = Reason.GetValueOrDefault(value3);
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
				buffer4[0] = ("ueClass", val.GetName());
				buffer4[1] = ("OldReason", valueOrDefault);
				buffer4[2] = ("Reason", reason);
				instance4.Warn((ELogModule)187, (ELogAuthor)9, "Actor被重复入池！", buffer4);
				return false;
			}
			value2.Values[actor] = num;
			value2.Touch();
			Queue.Update(value2);
		}
		else
		{
			value2 = new Entry(val2, Budget.GetValueOrDefault(val2, 0));
			value2.Values[actor] = num;
			value2.Touch();
			Queue.Push(value2);
			Cache[val2] = value2;
		}
		SizeInternal++;
		while (SizeInternal > CapacityInternal || Queue.Size > CapacityInternal)
		{
			Evict();
		}
		return true;
	}

	public void Clear()
	{
		SizeInternal = 0;
		Queue.Clear();
		Cache.Clear();
		Budget.Clear();
		HitCount = 0f;
		MissCount = 0f;
	}

	public bool SetBudget(UClassStackOnlyPtr ueClassPtr, int budget)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckClass(ueClassPtr))
		{
			return false;
		}
		TWeakObjectPtr<UClass> val = ClassExtension.ToWeakClass(ueClassPtr);
		CreateStat(SetBudgetStatMap, val, "ActorSystem.SetBudget.");
		if (budget < 0)
		{
			Log.Instance.Error((ELogModule)187, (ELogAuthor)1, "预算必须大于等于 0", ("ueClass", (object)val.GetFName()));
			return false;
		}
		Budget[val] = budget;
		if (Cache.TryGetValue(val, out Entry value))
		{
			value.Budget = budget;
			Queue.Update(value);
		}
		return true;
	}

	private bool CheckClass(UClassStackOnlyPtr ueClass)
	{
		if (!ueClass.IsValid())
		{
			Log.Instance.Error((ELogModule)187, (ELogAuthor)1, "类无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private bool Evict()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		Entry top = Queue.Top;
		if (top == null)
		{
			Log.Instance.Error((ELogModule)187, (ELogAuthor)1, "队列为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Dictionary<AActor, int> values = top.Values;
		if (values.Count == 0)
		{
			Queue.Pop();
			Cache.Remove(top.Class);
			return true;
		}
		AActor val = null;
		int num = 0;
		using (Dictionary<AActor, int>.Enumerator enumerator = values.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<AActor, int> current = enumerator.Current;
				val = current.Key;
				num = current.Value;
			}
		}
		values.Remove(val);
		SizeInternal--;
		top.Touch();
		Queue.Update(top);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			val.OnEndPlay.Remove((Action<AActor, TEnumAsByte<EEndPlayReason>>)OnEndPlay);
			List<PendingActor> pending = Pending;
			PendingActor pendingActor = new PendingActor
			{
				Actor = val
			};
			UClassStackOnlyPtr val2 = ((UnrealUObject)val).GetClass();
			pendingActor.Klass = val2.GetName();
			pendingActor.ReasonId = num;
			pending.Add(pendingActor);
		}
		else
		{
			Reason.Remove(num);
			if (val != null)
			{
				ActorReason.Remove(val);
			}
		}
		return true;
	}

	private void Tick(float delta)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		while (Pending.Count > 0)
		{
			PendingActor pendingActor = Pending[Pending.Count - 1];
			Pending.RemoveAt(Pending.Count - 1);
			AActor actor = pendingActor.Actor;
			string valueOrDefault = Reason.GetValueOrDefault(pendingActor.ReasonId);
			Reason.Remove(pendingActor.ReasonId);
			if (actor != null)
			{
				ActorReason.Remove(actor);
			}
			if (actor == null || !((UnrealObject)actor).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("className", pendingActor.Klass);
				buffer[1] = ("Reason", valueOrDefault);
				instance.Warn((ELogModule)187, (ELogAuthor)1, "Tick删除对象时对象非法", buffer);
				continue;
			}
			CreateStat(DestroyStatMap, ClassExtension.ToWeakClass(((UnrealUObject)actor).GetClass()), "ActorSystem.Destroy.");
			UKuroActorManager.DestroyActor(actor);
			break;
		}
	}

	public AActor? Spawn(UClassStackOnlyPtr ueClassPtr, FTransformDouble transform, AActor? owner)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Spawn<AActor>(ueClassPtr, transform, owner);
	}

	public T? Spawn<T>(UClassStackOnlyPtr ueClassPtr, FTransformDouble transform, AActor? owner) where T : AActor
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (!ueClassPtr.IsValid())
		{
			return default;
		}
		CreateStat(SpawnStatMap, ClassExtension.ToWeakClass(ueClassPtr), "ActorSystem.Spawn.");
		AActor val = UKuroActorManager.D_SpawnActor((UObject)(object)Info.Instance.World, TSubclassOf<AActor>.op_Implicit(ueClassPtr), ref transform, (ESpawnActorCollisionHandlingMethod)1, owner, (APawn)null, false);
		return (T)(object)((val is T) ? val : null);
	}

	private T SpawnAsPoolActor<T>(UClassStackOnlyPtr ueClassPtr, TWeakObjectPtr<UClass> ueClass, FTransformDouble transform, AActor? owner) where T : AActor
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CreateStat(SpawnStatMap, ueClass, "ActorSystem.SpawnAsPoolActor.");
		AActor val = UKuroActorManager.D_SpawnActor((UObject)(object)Info.Instance.World, TSubclassOf<AActor>.op_Implicit(ueClassPtr), ref transform, (ESpawnActorCollisionHandlingMethod)1, owner, (APawn)null, true);
		AddReference(val);
		return (T)(object)((val is T) ? val : null);
	}

	private Stat? CreateStat(Dictionary<TWeakObjectPtr<UClass>, Stat> map, TWeakObjectPtr<UClass> ueClass, string prefix)
	{
		return null;
	}

	private void AddReference(AActor? actor)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)187, (ELogAuthor)16, "增加类型引用计数 时错误, Actor非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		actor.OnDestroyed.Add((Action<AActor>)SubReference);
		TWeakObjectPtr<UClass> key = ClassExtension.ToWeakClass(((UnrealUObject)actor).GetClass());
		int value = ((!References.TryGetValue(key, out value)) ? 1 : (value + 1));
		References[key] = value;
	}

	private void OnEndPlay(AActor? actor, TEnumAsByte<EEndPlayReason> inReason)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		EEndPlayReason val = TEnumAsByte<EEndPlayReason>.op_Implicit(inReason);
		string item = null;
		if (actor != null && ActorReason.TryGetValue(actor, out var value))
		{
			item = Reason.GetValueOrDefault(value);
			Reason.Remove(value);
			ActorReason.Remove(actor);
		}
		if (val - 1 > 1 && (int)val != 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("ActorName", actor);
			buffer[1] = ("EEndPlayReason", val);
			buffer[2] = ("Reason", item);
			instance.Error((ELogModule)79, (ELogAuthor)3, "ActorSystem的Actor意外删除", buffer);
		}
	}

	private void SubReference(AActor? actor)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)187, (ELogAuthor)16, "减少类型引用计数 时错误, Actor非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		actor.OnDestroyed.Remove((Action<AActor>)SubReference);
		UClassStackOnlyPtr val = ((UnrealUObject)actor).GetClass();
		TWeakObjectPtr<UClass> val2 = ClassExtension.ToWeakClass(val);
		if (References.TryGetValue(val2, out var value))
		{
			int num = value - 1;
			if (num <= 0)
			{
				References.Remove(val2);
				TryReleaseClass(val, val2);
			}
			else
			{
				References[val2] = num;
			}
		}
	}

	private void TryReleaseClass(UClassStackOnlyPtr ueClassPtr, TWeakObjectPtr<UClass> ueClass)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if ((!Cache.TryGetValue(ueClass, out Entry value) || value == null || value.Values.Count <= 0) && (!References.TryGetValue(ueClass, out var value2) || value2 <= 0))
		{
			UKuroActorManager.ResetClassPropertyCache(ueClassPtr);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ActorSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ActorSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

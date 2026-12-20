using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public abstract class Entity : ObjectBase, IGameBudgetManagedObject, IStaticVariableResetter
{
	public static Func<Entity, (long? CreatureDataId, int? PbDataId)> GetCreatureIdsHook;

	public const int DISABLE_REASON_LENGTH_LIMIT = 4;

	public const int MILLIONSECOND_PER_SECOND = 1000;

	private Stat? CreateStat;

	private Stat? InitDataStat;

	private Stat? InitStat;

	protected Stat? InitStatTdType;

	private Stat? ClearStat;

	protected Stat? ClearStatTdType;

	private Stat? StartStat;

	protected Stat? StartStatTdType;

	private Stat? EndStat;

	protected Stat? EndStatTdType;

	private Stat? ActivateStat;

	private Stat? PostActivateStat;

	protected Stat? ActivateStatTdType;

	private Stat? TickStat;

	protected Stat? TickStatTdType;

	private Stat? AfterTickStat;

	protected Stat? AfterTickStatTdType;

	private EExecutedFlag FlagInternal;

	public List<EntityComponent> Components = new List<EntityComponent>();

	public List<EntityComponent>? OnWasRecentlyRenderComponents;

	public List<EntityComponent>? OnBudgetTickEnableChangeComponents;

	public TickComponentManager TickComponentManager = new TickComponentManager();

	private int DisableCount;

	private float DeltaSeconds;

	private int TickInterval;

	public int LastTickFrame;

	private bool IsEncloseSpaceInternal;

	private float TimeDilationInternal = 1f;

	private static TsGameBudgetGroupConfig? _staticGameBudgetConfigInternal;

	private uint GameBudgetManagedTokenInternal;

	private TsGameBudgetGroupConfig? GameBudgetConfigInternal;

	private float DistanceWithCameraInternal = -1f;

	private readonly List<EntityComponent?> ComponentsRegistry = new List<EntityComponent>();

	private readonly Dictionary<int, string> DisableHandlesMap = new Dictionary<int, string>();

	private readonly Dictionary<EEntityDisableKey, int> DisableKeysMap = new Dictionary<EEntityDisableKey, int>();

	private object PendingEnable;

	private static Dictionary<string, Stat?[]>? _statMap;

	private GCHandle GameBudgetGCHandle;

	public virtual bool UsePool { get; }

	public bool IsEncloseSpace
	{
		get
		{
			return IsEncloseSpaceInternal;
		}
		set
		{
			IsEncloseSpaceInternal = value;
		}
	}

	protected static TsGameBudgetGroupConfig StaticGameBudgetConfigInternal => _staticGameBudgetConfigInternal;

	public uint GameBudgetManagedToken => GameBudgetManagedTokenInternal;

	public EExecutedFlag Flag => FlagInternal;

	public TsGameBudgetGroupConfig? GameBudgetConfig => GameBudgetConfigInternal;

	public float DistanceWithCamera => DistanceWithCameraInternal;

	private static Dictionary<string, Stat?[]> StatMap => _statMap;

	public bool Active
	{
		get
		{
			if (DisableHandlesMap.Count == 0)
			{
				return DisableKeysMap.Count == 0;
			}
			return false;
		}
	}

	public float TimeDilation => TimeDilationInternal;

	public bool IsCreate => (FlagInternal & EExecutedFlag.Create) != 0;

	public bool IsStart => (FlagInternal & EExecutedFlag.Start) != 0;

	public bool IsInit => (FlagInternal & EExecutedFlag.Activate) != 0;

	public bool IsEnd => (FlagInternal & EExecutedFlag.End) != 0;

	public bool IsClear => (FlagInternal & EExecutedFlag.Clear) != 0;

	public bool HasScheduledAfterTick => true;

	public bool HasOnEnabledChange => true;

	public bool HasOnWasRecentlyRenderedOnScreenChange => true;

	static Entity()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_statMap = new Dictionary<string, Stat[]>();
	}

	public static void ResetStaticDefaultValue()
	{
		_staticGameBudgetConfigInternal = null;
		_statMap = null;
		GetCreatureIdsHook = null;
	}

	protected virtual TsGameBudgetGroupConfig StaticGameBudgetConfig()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (_staticGameBudgetConfigInternal == null)
		{
			_staticGameBudgetConfigInternal = new TsGameBudgetGroupConfig(FNameUtil.GetDynamicFName("NormalEntity").Value, (ESignificanceGroup)1);
		}
		return StaticGameBudgetConfigInternal;
	}

	public Entity(int id, int index)
		: base(id, index)
	{
	}

	private Stat?[] GetStats()
	{
		string name = GetType().Name;
		if (!StatMap.TryGetValue(name, out Stat[] value))
		{
			value = new Stat[10];
			Stat stat = (value[8] = (value[7] = (value[6] = (value[5] = (value[4] = (value[3] = (value[2] = (value[1] = (value[0] = null)))))))));
			value[9] = stat;
			StatMap[name] = value;
		}
		return value;
	}

	public void ResetFlag()
	{
		FlagInternal = EExecutedFlag.None;
	}

	public T? GetComponent<T>() where T : EntityComponent
	{
		int index = ComponentIndexGetter<T>.Index;
		if (index >= ComponentsRegistry.Count || index < 0)
		{
			return null;
		}
		return ComponentsRegistry[index] as T;
	}

	public EntityComponent? GetComponent(Type componentType)
	{
		int componentIndex = EntityComponentConstant.GetComponentIndex(componentType);
		if (componentIndex >= ComponentsRegistry.Count || componentIndex < 0)
		{
			return null;
		}
		return ComponentsRegistry[componentIndex];
	}

	public T? CheckGetComponent<T>() where T : EntityComponent
	{
		T? component = GetComponent<T>();
		if (component == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("entity", GetType().Name);
			buffer[2] = ("component", typeof(T).Name);
			instance.Error((ELogModule)9, (ELogAuthor)1, "获取组件失败", buffer);
		}
		return component;
	}

	protected T? AddComponent<T>(int? priority = null, IEntityArgs? args = null) where T : EntityComponent, new()
	{
		if ((FlagInternal & EExecutedFlag.Create) != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("entity", GetType().Name);
			buffer[2] = ("component", typeof(T).Name);
			instance.Error((ELogModule)9, (ELogAuthor)1, "实体已创建完成不能再添加组件", buffer);
			return null;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("Id", Id);
		buffer2[1] = ("entity", GetType().Name);
		buffer2[2] = ("component", typeof(T).Name);
		instance2.Info((ELogModule)9, (ELogAuthor)1, "添加组件", buffer2);
		if (ComponentIndexGetter<T>.Index < 0)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("entity", GetType().Name);
			buffer3[1] = ("component", typeof(T).Name);
			instance3.Error((ELogModule)9, (ELogAuthor)3, "组件没有在EComponent定义", buffer3);
			return null;
		}
		Type[] componentDependencies = EntityComponentConstant.GetComponentDependencies(typeof(T));
		if (componentDependencies != null)
		{
			Type[] array = componentDependencies;
			foreach (Type type in array)
			{
				int componentIndex = EntityComponentConstant.GetComponentIndex(type);
				if (componentIndex < 0)
				{
					Log instance4 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
					buffer4[0] = ("entity", GetType().Name);
					buffer4[1] = ("component", type.Name);
					instance4.Error((ELogModule)9, (ELogAuthor)3, "依赖组件没有在EComponent定义", buffer4);
					return null;
				}
				if (ComponentsRegistry[componentIndex] == null)
				{
					Log instance5 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer5 = default;
					buffer5[0] = ("Id", Id);
					buffer5[1] = ("entity", GetType().Name);
					buffer5[2] = ("component", typeof(T).Name);
					buffer5[3] = ("dependence", type.Name);
					instance5.Error((ELogModule)9, (ELogAuthor)1, "添加组件检查依赖失败", buffer5);
					return null;
				}
			}
		}
		Entity entity = EntitySystem.Instance.Get(Id);
		T val = EntityComponentSystem.Instance.Create<T>(entity, args);
		if (val == null)
		{
			return null;
		}
		Type typeFromHandle = typeof(EntityComponent);
		Type type2 = typeof(T);
		while (type2 != null && !(type2 == typeFromHandle) && type2.IsSubclassOf(typeFromHandle))
		{
			int componentIndex2 = EntityComponentConstant.GetComponentIndex(type2);
			if (componentIndex2 < 0)
			{
				Log instance6 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer6 = default;
				buffer6[0] = ("entity", GetType().Name);
				buffer6[1] = ("component", type2.Name);
				instance6.Error((ELogModule)9, (ELogAuthor)3, "组件没有在EComponent定义", buffer6);
				return null;
			}
			EntityComponent entityComponent = ((componentIndex2 < ComponentsRegistry.Count) ? ComponentsRegistry[componentIndex2] : null);
			if (entityComponent != null)
			{
				Log instance7 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer7 = default;
				buffer7[0] = ("entity", GetType().Name);
				buffer7[1] = ("Id", Id);
				buffer7[2] = ("AddComponent", type2.Name);
				buffer7[3] = ("ExistComponent", entityComponent.GetType().Name);
				instance7.Error((ELogModule)9, (ELogAuthor)1, "添加组件失败：组件已存在，请勿重复添加！", buffer7);
				return null;
			}
			while (ComponentsRegistry.Count <= componentIndex2)
			{
				ComponentsRegistry.Add(null);
			}
			ComponentsRegistry[componentIndex2] = val;
			type2 = type2.BaseType;
		}
		Components.Add(val);
		TickComponentManager.Add(val, priority);
		return val;
	}

	protected EntityComponent? AddComponent(Type componentType, int? priority = null, IEntityArgs? args = null)
	{
		if ((FlagInternal & EExecutedFlag.Create) != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("entity", GetType().Name);
			buffer[2] = ("component", componentType.Name);
			instance.Error((ELogModule)9, (ELogAuthor)1, "实体已创建完成不能再添加组件", buffer);
			return null;
		}
		if (EntityComponentConstant.GetComponentIndex(componentType) < 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("entity", GetType().Name);
			buffer2[1] = ("component", componentType.Name);
			instance2.Error((ELogModule)9, (ELogAuthor)3, "组件没有在EComponent定义", buffer2);
			return null;
		}
		Type[] componentDependencies = EntityComponentConstant.GetComponentDependencies(componentType);
		if (componentDependencies != null)
		{
			Type[] array = componentDependencies;
			foreach (Type type in array)
			{
				int componentIndex = EntityComponentConstant.GetComponentIndex(type);
				if (componentIndex < 0)
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("entity", GetType().Name);
					buffer3[1] = ("component", type.Name);
					instance3.Error((ELogModule)9, (ELogAuthor)3, "依赖组件没有在EComponent定义", buffer3);
					return null;
				}
				if (ComponentsRegistry[componentIndex] == null)
				{
					Log instance4 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
					buffer4[0] = ("Id", Id);
					buffer4[1] = ("entity", GetType().Name);
					buffer4[2] = ("component", componentType.Name);
					buffer4[3] = ("dependence", type.Name);
					instance4.Error((ELogModule)9, (ELogAuthor)1, "添加组件检查依赖失败", buffer4);
					return null;
				}
			}
		}
		Entity entity = EntitySystem.Instance.Get(Id);
		EntityComponent entityComponent = EntityComponentSystem.Instance.Create(componentType, entity, args);
		if (entityComponent == null)
		{
			return null;
		}
		Type typeFromHandle = typeof(EntityComponent);
		Type type2 = componentType;
		while (type2 != null && !(type2 == typeFromHandle) && type2.IsSubclassOf(typeFromHandle))
		{
			int componentIndex2 = EntityComponentConstant.GetComponentIndex(type2);
			if (componentIndex2 < 0)
			{
				Log instance5 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
				buffer5[0] = ("entity", GetType().Name);
				buffer5[1] = ("component", type2.Name);
				instance5.Error((ELogModule)9, (ELogAuthor)3, "组件没有在EComponent定义", buffer5);
				return null;
			}
			EntityComponent entityComponent2 = ((componentIndex2 < ComponentsRegistry.Count) ? ComponentsRegistry[componentIndex2] : null);
			if (entityComponent2 != null)
			{
				Log instance6 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer6 = default;
				buffer6[0] = ("entity", GetType().Name);
				buffer6[1] = ("Id", Id);
				buffer6[2] = ("AddComponent", type2.Name);
				buffer6[3] = ("ExistComponent", entityComponent2.GetType().Name);
				instance6.Error((ELogModule)9, (ELogAuthor)1, "添加组件失败：组件已存在，请勿重复添加！", buffer6);
				return null;
			}
			while (ComponentsRegistry.Count <= componentIndex2)
			{
				ComponentsRegistry.Add(null);
			}
			ComponentsRegistry[componentIndex2] = entityComponent;
			type2 = type2.BaseType;
		}
		Components.Add(entityComponent);
		TickComponentManager.Add(entityComponent, priority);
		return entityComponent;
	}

	public void SetTimeDilation(float timeDilation)
	{
		TimeDilationInternal = timeDilation;
		foreach (EntityComponent component in Components)
		{
			component.SetTimeDilation(timeDilation);
		}
	}

	public void ChangeTickInterval(int interval)
	{
		TickInterval = interval;
	}

	public int GetTickInterval()
	{
		return TickInterval;
	}

	public float GetDeltaSeconds()
	{
		return DeltaSeconds;
	}

	public void RegisterToGameBudgetController(AActor? actor)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (!GameBudgetInterfaceController.IsOpen)
		{
			return;
		}
		if (GameBudgetConfigInternal == null)
		{
			GameBudgetConfigInternal = StaticGameBudgetConfig();
			bool afterTick = false;
			foreach (EntityComponent component in Components)
			{
				if (component.NeedEntityWasRecentlyRenderedOnScreenChangeInternal)
				{
					if (OnWasRecentlyRenderComponents == null)
					{
						OnWasRecentlyRenderComponents = new List<EntityComponent>();
					}
					OnWasRecentlyRenderComponents.Add(component);
				}
				if (component.NeedEntityBudgetTickEnableChangeInternal)
				{
					if (OnBudgetTickEnableChangeComponents == null)
					{
						OnBudgetTickEnableChangeComponents = new List<EntityComponent>();
					}
					OnBudgetTickEnableChangeComponents.Add(component);
				}
				if (component.NeedAfterTick)
				{
					afterTick = true;
				}
			}
			if (!GameBudgetGCHandle.IsAllocated)
			{
				GameBudgetGCHandle = GCHandle.Alloc(this, GCHandleType.Normal);
			}
			GameBudgetManagedTokenInternal = GameBudgetInterfaceController.Instance.RegisterTick(GameBudgetConfigInternal.GroupName, GameBudgetConfigInternal.SignificanceGroup, this, actor, afterTick, OnBudgetTickEnableChangeComponents != null, OnWasRecentlyRenderComponents != null);
			AfterRegisterToGameBudget(actor);
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entity", GetType().Name);
			buffer[1] = ("GameBudgetManagedToken", GameBudgetManagedTokenInternal);
			instance.Error((ELogModule)9, (ELogAuthor)25, "Entity注册到时间预算管理器中失败，Token已经存在", buffer);
		}
	}

	protected virtual void AfterRegisterToGameBudget(AActor? actor)
	{
	}

	public void UnregisterFromGameBudgetController()
	{
		if (GameBudgetInterfaceController.IsOpen)
		{
			BeforeUnregisterFromGameBudget();
			if (GameBudgetManagedTokenInternal != 0)
			{
				GameBudgetManagedTokenInternal = 0u;
				GameBudgetConfigInternal = null;
				GameBudgetInterfaceController.Instance.UnregisterTick(this);
			}
			if (GameBudgetGCHandle.IsAllocated)
			{
				GameBudgetGCHandle.Free();
			}
		}
	}

	protected virtual void BeforeUnregisterFromGameBudget()
	{
	}

	public bool Create(IEntityArgs? args = null)
	{
		try
		{
			if (!OnCreate(args))
			{
				Log.Instance.Error((ELogModule)9, (ELogAuthor)1, "Entity创建失败，请检查前面组件的报错", ("entity", (object)GetType().Name));
				return false;
			}
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("entity", GetType().Name);
			buffer[2] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "Entity创建执行异常", ex, buffer);
			return false;
		}
		FlagInternal = EExecutedFlag.Create;
		TickComponentManager.Sort();
		return true;
	}

	public virtual bool Respawn(IEntityArgs? args = null)
	{
		try
		{
			OnRespawn(args);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("entity", GetType().Name);
			buffer[2] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "Entity执行Respawn异常", ex, buffer);
			return false;
		}
		foreach (EntityComponent component in Components)
		{
			if (!component.Respawn(this, args))
			{
				return false;
			}
		}
		FlagInternal = EExecutedFlag.Create;
		return true;
	}

	protected virtual bool OnRespawn(IEntityArgs? args = null)
	{
		return true;
	}

	public bool InitData(IEntityArgs? args = null)
	{
		if ((FlagInternal & EExecutedFlag.InitData) != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("entity", GetType().Name);
			instance.Error((ELogModule)9, (ELogAuthor)1, "Entity重复执行InitData", buffer);
			return false;
		}
		try
		{
			foreach (EntityComponent component in Components)
			{
				if (!component.InitData(args))
				{
					Log.Instance.Error((ELogModule)9, (ELogAuthor)1, "Entity初始化失败，请检查前面组件的报错", ("entity", (object)GetType().Name));
					return false;
				}
			}
			if (!OnInitData(args))
			{
				Log.Instance.Error((ELogModule)9, (ELogAuthor)1, "Entity初始化失败，请检查前面的报错", ("entity", (object)GetType().Name));
				return false;
			}
		}
		catch (Exception ex)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("Id", Id);
			buffer2[1] = ("entity", GetType().Name);
			buffer2[2] = ("error", ex.Message);
			instance2.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "Entity执行InitData异常", ex, buffer2);
			return false;
		}
		FlagInternal |= EExecutedFlag.InitData;
		return true;
	}

	protected virtual bool OnInitData(IEntityArgs? args = null)
	{
		return true;
	}

	public bool Init()
	{
		if ((FlagInternal & EExecutedFlag.Init) != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("entity", GetType().Name);
			instance.Error((ELogModule)9, (ELogAuthor)1, "Entity重复执行Init", buffer);
			return false;
		}
		UKuroJsModelFunctionLibrary.AddEntity(Id);
		try
		{
			if (!OnInit())
			{
				Log.Instance.Error((ELogModule)9, (ELogAuthor)1, "Entity初始化失败，请检查前面组件的报错", ("entity", (object)GetType().Name));
				return false;
			}
		}
		catch (Exception ex)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("Id", Id);
			buffer2[1] = ("entity", GetType().Name);
			buffer2[2] = ("error", ex.Message);
			instance2.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "Entity初始化执行异常", ex, buffer2);
			return false;
		}
		foreach (EntityComponent component in Components)
		{
			if (!component.Init())
			{
				return false;
			}
		}
		FlagInternal |= EExecutedFlag.Init;
		return true;
	}

	public bool Clear()
	{
		bool flag = false;
		for (int num = Components.Count - 1; num >= 0; num--)
		{
			if (!EntityComponentSystem.Instance.Destroy(this, Components[num]))
			{
				flag = true;
			}
		}
		if (flag)
		{
			return false;
		}
		try
		{
			if (!OnClear())
			{
				Log.Instance.Error((ELogModule)9, (ELogAuthor)1, "清理失败", ("entity", (object)GetType().Name));
				return false;
			}
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("entity", GetType().Name);
			buffer[2] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "Entity清理执行异常", ex, buffer);
			return false;
		}
		ClearInternal();
		FlagInternal |= EExecutedFlag.Clear;
		return true;
	}

	private void ClearInternal()
	{
		DisableCount = 0;
		TickInterval = 0;
		TimeDilationInternal = 1f;
		IsEncloseSpaceInternal = false;
		TickComponentManager.Clear();
		DisableHandlesMap.Clear();
		DisableKeysMap.Clear();
		PendingEnable = null;
	}

	public bool Start()
	{
		if ((FlagInternal & EExecutedFlag.Start) != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("entity", GetType().Name);
			instance.Error((ELogModule)9, (ELogAuthor)1, "Entity重复执行Start", buffer);
			return false;
		}
		try
		{
			if (!OnStart())
			{
				Log.Instance.Error((ELogModule)9, (ELogAuthor)1, "Entity开始失败", ("entity", (object)GetType().Name));
				return false;
			}
		}
		catch (Exception ex)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("Id", Id);
			buffer2[1] = ("entity", GetType().Name);
			buffer2[2] = ("error", ex.Message);
			instance2.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "Entity开始执行异常", ex, buffer2);
			return false;
		}
		foreach (EntityComponent component in Components)
		{
			if (!component.Start())
			{
				return false;
			}
		}
		FlagInternal |= EExecutedFlag.Start;
		return true;
	}

	public void Activate()
	{
		foreach (EntityComponent component in Components)
		{
			component.Activate();
		}
		FlagInternal |= EExecutedFlag.Activate;
	}

	public void PostActivate()
	{
		if ((FlagInternal & EExecutedFlag.Activate) == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("entity", GetType().Name);
			instance.Error((ELogModule)9, (ELogAuthor)20, "Entity未执行Activate就执行PostActivate", buffer);
			return;
		}
		_ = (GetCreatureIdsHook?.Invoke(this))?.CreatureDataId.HasValue ?? false;
		foreach (EntityComponent component in Components)
		{
			component.PostActivate();
		}
		FlagInternal |= EExecutedFlag.PostActivate;
	}

	public bool End()
	{
		if ((FlagInternal & EExecutedFlag.Start) == 0)
		{
			return true;
		}
		bool flag = false;
		for (int num = Components.Count - 1; num >= 0; num--)
		{
			if (!Components[num].End())
			{
				flag = true;
			}
		}
		if (flag)
		{
			return false;
		}
		try
		{
			if (!OnEnd())
			{
				Log.Instance.Error((ELogModule)9, (ELogAuthor)1, "Entity结束失败", ("entity", (object)GetType().Name));
				return false;
			}
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("entity", GetType().Name);
			buffer[2] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "Entity结束执行异常", ex, buffer);
			return false;
		}
		FlagInternal |= EExecutedFlag.End;
		UKuroJsModelFunctionLibrary.RemoveEntity(Id);
		return true;
	}

	public bool Enable(int handle, string reason)
	{
		if (!DisableHandlesMap.Remove(handle))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", Id);
			buffer[1] = ("EntityName", GetType().Name);
			buffer[2] = ("Handle", handle);
			buffer[3] = ("Reason", reason);
			instance.Error((ELogModule)9, (ELogAuthor)1, "Entity实体激活失败句柄不存在", buffer);
			return false;
		}
		RefreshComponentsEnable(reason);
		return true;
	}

	public int Disable(string reason)
	{
		if (string.IsNullOrEmpty(reason))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "Disable的Reason不能使用undefined", ("Entity", (object)GetType().Name));
		}
		else if (reason.Length < 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", Id);
			buffer[1] = ("Entity", GetType().Name);
			buffer[2] = ("Reason", reason);
			buffer[3] = ("限制的字符数量", 4);
			instance.Error((ELogModule)9, (ELogAuthor)3, "Disable的Reason字符串长度必须大于等于限制字符数量", buffer);
		}
		int num = ++DisableCount;
		DisableHandlesMap[num] = reason;
		RefreshComponentsEnable(reason);
		return num;
	}

	public void EnableByKey(EEntityDisableKey key, bool removeAll = true)
	{
		if (key != EEntityDisableKey.SetEntityEnable)
		{
			EnableByKey(EEntityDisableKey.SetEntityEnable);
		}
		if (!DisableKeysMap.TryGetValue(key, out var value) || value <= 0)
		{
			if (value != 0)
			{
				DisableKeysMap.Remove(key);
			}
			return;
		}
		if (!removeAll && value > 1)
		{
			DisableKeysMap[key] = value - 1;
		}
		else
		{
			DisableKeysMap.Remove(key);
		}
		RefreshComponentsEnable(key);
	}

	public bool HasDisableKey(EEntityDisableKey key)
	{
		return DisableKeysMap.ContainsKey(key);
	}

	public void DisableByKey(EEntityDisableKey key, bool noDuplicate = true)
	{
		DisableKeysMap.TryGetValue(key, out var value);
		value = Math.Max(0, value);
		if (!noDuplicate || value <= 0)
		{
			DisableKeysMap[key] = value + 1;
			RefreshComponentsEnable(key);
		}
	}

	private void RefreshComponentsEnable(object reason)
	{
		if (!IsStart)
		{
			PendingEnable = reason;
			return;
		}
		for (int num = Components.Count - 1; num >= 0; num--)
		{
			Components[num].RefreshEnable(reason.ToString());
		}
	}

	public void ExecutePendingEnableProcess()
	{
		if (IsStart && PendingEnable != null)
		{
			for (int num = Components.Count - 1; num >= 0; num--)
			{
				Components[num].RefreshEnable(PendingEnable.ToString());
			}
			PendingEnable = null;
		}
	}

	public void ForceTick(float delta)
	{
		if (Active)
		{
			TickComponentManager.ForceTick(delta * TimeDilationInternal);
		}
	}

	public void ScheduledTick(float deltaSeconds, int deltaFrames, float distance)
	{
		DeltaSeconds = deltaSeconds;
		TickInterval = deltaFrames;
		LastTickFrame = Time.Instance.Frame;
		if (!MathUtils.Instance.IsNearlyEqual(DistanceWithCameraInternal, distance))
		{
			DistanceWithCameraInternal = distance;
			if (!EntitySystemHelper.Instance.IsSortDirty)
			{
				EntitySystemHelper.Instance.IsSortDirty = true;
			}
		}
		if (Valid && IsInit)
		{
			Tick(deltaSeconds * 1000f);
		}
	}

	public virtual void Tick(float delta)
	{
		if (!Active)
		{
			TickComponentManager.ClearDelta();
		}
		else
		{
			TickComponentManager.Tick(TickInterval, delta * TimeDilationInternal);
		}
	}

	public void ForceAfterTick(float delta)
	{
		if (Active)
		{
			TickComponentManager.ForceAfterTick(delta * TimeDilationInternal);
		}
	}

	public void ScheduledAfterTick(float deltaSeconds, int deltaFrames, float distance)
	{
		if (Valid && IsInit)
		{
			AfterTick(deltaSeconds * 1000f);
		}
	}

	public void OnEnabledChange(bool enable, float distance)
	{
		if (OnBudgetTickEnableChangeComponents == null)
		{
			return;
		}
		foreach (EntityComponent onBudgetTickEnableChangeComponent in OnBudgetTickEnableChangeComponents)
		{
			onBudgetTickEnableChangeComponent.OnEntityBudgetTickEnableChange(enable);
		}
	}

	public void OnWasRecentlyRenderedOnScreenChange(bool wasRecentlyRenderedOnScreen)
	{
		if (OnWasRecentlyRenderComponents == null)
		{
			return;
		}
		foreach (EntityComponent onWasRecentlyRenderComponent in OnWasRecentlyRenderComponents)
		{
			onWasRecentlyRenderComponent.OnEntityWasRecentlyRenderedOnScreenChange(wasRecentlyRenderedOnScreen);
		}
	}

	public GCHandle GetGCHandle()
	{
		return GameBudgetGCHandle;
	}

	public void AfterTick(float delta)
	{
		if (!Active)
		{
			TickComponentManager.ClearDelta();
		}
		else
		{
			TickComponentManager.AfterTick(TickInterval, delta * TimeDilationInternal);
		}
	}

	protected virtual bool OnCreate(IEntityArgs? args = null)
	{
		return true;
	}

	protected virtual bool OnInit()
	{
		return true;
	}

	protected virtual bool OnDeinit()
	{
		return true;
	}

	protected virtual bool OnClear()
	{
		return true;
	}

	protected virtual bool OnStart()
	{
		return true;
	}

	protected virtual bool OnEnd()
	{
		return true;
	}

	public override string ToString()
	{
		return $"[object {GetType().Name}(Id={Id}){(Valid ? "" : "(D)")}";
	}

	public string DumpDisableInfo()
	{
		List<string> list = new List<string>();
		string value = "";
		foreach (KeyValuePair<int, string> item in DisableHandlesMap)
		{
			list.Add($"{value}{{Handle:{item.Key},Reason:{item.Value}}}");
			value = " ";
		}
		return string.Join("", list);
	}

	public string DumpComponentsDisableInfo()
	{
		List<string> list = new List<string>();
		string text = "";
		foreach (EntityComponent component in Components)
		{
			string text2 = component.DumpDisableInfo();
			if (!string.IsNullOrEmpty(text2))
			{
				list.Add(text + text2);
				text = " ";
			}
		}
		return string.Join("", list);
	}

	public static bool operator !(Entity? entity)
	{
		if (entity != null)
		{
			return !entity.Valid;
		}
		return true;
	}
}

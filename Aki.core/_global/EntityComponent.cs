using System;
using System.Collections.Generic;
using System.Reflection;
using CSharpScript.Core.Framework;

[Obfuscation(Feature = "ClassName")]
[OverrideFunctionRoot]
public abstract class EntityComponent : IEntityComponentCleaner
{
	public const int DISABLE_REASON_LENGTH_LIMIT = 4;

	private Entity? EntityInternal;

	private int DisableCount;

	private readonly Dictionary<int, string> DisableHandlesMap = new Dictionary<int, string>();

	private readonly Dictionary<EEntityDisableKey, int> DisableKeysMap = new Dictionary<EEntityDisableKey, int>();

	public readonly bool NeedEnable;

	public readonly bool NeedDisable;

	public readonly bool NeedTick;

	public readonly bool NeedForceTick;

	public readonly bool NeedAfterTick;

	public readonly bool NeedForceAfterTick;

	public readonly bool NeedChangeTimeDilation;

	private bool ActiveInternal = true;

	public virtual Type[]? Dependencies => null;

	public bool Valid
	{
		get
		{
			if (EntityInternal != null)
			{
				return !EntityInternal.IsClear;
			}
			return false;
		}
	}

	public Entity Entity => EntityInternal;

	public bool Active
	{
		get
		{
			Entity? entityInternal = EntityInternal;
			if (entityInternal != null && entityInternal.Active)
			{
				return ActiveInternal;
			}
			return false;
		}
	}

	public float TimeDilation => Entity.TimeDilation;

	public virtual bool NeedCreateInternal => false;

	public virtual bool NeedInitInternal => false;

	public virtual bool NeedDeinitInternal => false;

	public virtual bool NeedClearInternal => false;

	public virtual bool NeedStartInternal => false;

	public virtual bool NeedActivateInternal => false;

	public virtual bool NeedPostActivateInternal => false;

	public virtual bool NeedEndInternal => false;

	public virtual bool NeedEnableInternal => false;

	public virtual bool NeedDisableInternal => false;

	public virtual bool NeedTickInternal => false;

	public virtual bool NeedForceTickInternal => false;

	public virtual bool NeedAfterTickInternal => false;

	public virtual bool NeedForceAfterTickInternal => false;

	public virtual bool NeedChangeTimeDilationInternal => false;

	public virtual bool NeedEntityWasRecentlyRenderedOnScreenChangeInternal => false;

	public virtual bool NeedEntityBudgetTickEnableChangeInternal => false;

	public EntityComponent()
	{
		NeedEnable = NeedEnableInternal;
		NeedDisable = NeedDisableInternal;
		NeedTick = NeedTickInternal;
		NeedForceTick = NeedForceTickInternal;
		NeedAfterTick = NeedAfterTickInternal;
		NeedForceAfterTick = NeedForceAfterTickInternal;
		NeedChangeTimeDilation = NeedChangeTimeDilationInternal;
	}

	private void ClearInternal()
	{
		DisableHandlesMap.Clear();
		DisableCount = 0;
		EntityInternal = null;
	}

	private bool Do(Func<EntityComponent, bool> handle, string name)
	{
		try
		{
			if (!handle(this))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("name", name);
				buffer[1] = ("Id", Entity.Id);
				buffer[2] = ("entity", Entity.GetType().Name);
				buffer[3] = ("component", GetType().Name);
				instance.Error((ELogModule)9, (ELogAuthor)1, "组件生命周期执行失败", buffer);
				return false;
			}
		}
		catch (Exception ex)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("name", name);
			buffer2[1] = ("Id", Entity.Id);
			buffer2[2] = ("entity", Entity.GetType().Name);
			buffer2[3] = ("component", GetType().Name);
			buffer2[4] = ("error", ex.Message);
			instance2.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "组件生命周期执行异常", ex, buffer2);
			return false;
		}
		return true;
	}

	private bool Do<T>(Func<EntityComponent, T?, bool> handle, string name, T? param = default(T?))
	{
		try
		{
			if (!handle(this, param))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("name", name);
				buffer[1] = ("Id", Entity.Id);
				buffer[2] = ("entity", Entity.GetType().Name);
				buffer[3] = ("component", GetType().Name);
				instance.Error((ELogModule)9, (ELogAuthor)1, "组件生命周期执行失败", buffer);
				return false;
			}
		}
		catch (Exception ex)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("name", name);
			buffer2[1] = ("Id", Entity.Id);
			buffer2[2] = ("entity", Entity.GetType().Name);
			buffer2[3] = ("component", GetType().Name);
			buffer2[4] = ("error", ex.Message);
			instance2.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "组件生命周期执行异常", ex, buffer2);
			return false;
		}
		return true;
	}

	public bool Create(Entity entity, IEntityArgs? args = null)
	{
		EntityInternal = entity;
		if (!NeedCreateInternal)
		{
			return true;
		}
		return Do((EntityComponent self, IEntityArgs? param) => self.OnCreate(param), "Create", args);
	}

	public bool Respawn(Entity entity, IEntityArgs? args = null)
	{
		EntityInternal = entity;
		if (!NeedCreateInternal)
		{
			return true;
		}
		return Do((EntityComponent self, IEntityArgs? param) => self.OnCreate(param), "Create", args);
	}

	public bool RespawnNew(Entity entity)
	{
		EntityInternal = entity;
		return true;
	}

	public bool InitData(IEntityArgs? args = null)
	{
		return OnInitData(args);
	}

	public bool Init()
	{
		if (!NeedInitInternal)
		{
			return true;
		}
		return Do((EntityComponent self) => self.OnInit(), "OnInit");
	}

	public bool Deinit()
	{
		if (!NeedDeinitInternal)
		{
			return true;
		}
		return Do((EntityComponent self) => self.OnDeinit(), "OnDeinit");
	}

	public bool Clear()
	{
		if (!NeedClearInternal)
		{
			ClearInternal();
			return true;
		}
		bool result = Do((EntityComponent self) => self.OnClear(), "OnClear");
		ClearInternal();
		return result;
	}

	public bool Start()
	{
		if (!NeedStartInternal)
		{
			return true;
		}
		return Do((EntityComponent self) => self.OnStart(), "OnStart");
	}

	public void Activate()
	{
		if (NeedActivateInternal)
		{
			Do((EntityComponent self) =>
			{
				self.OnActivate();
				return true;
			}, "OnActivate");
		}
	}

	public void PostActivate()
	{
		if (NeedPostActivateInternal)
		{
			Do((EntityComponent self) =>
			{
				self.OnPostActivate();
				return true;
			}, "OnPostActivate");
		}
	}

	public virtual bool End()
	{
		if (!NeedEndInternal)
		{
			return true;
		}
		return Do((EntityComponent self) => self.OnEnd(), "OnEnd");
	}

	public void RefreshEnable(EEntityDisableKey reason)
	{
		bool activeInternal = ActiveInternal;
		ActiveInternal = DisableHandlesMap.Count == 0 && DisableKeysMap.Count == 0;
		if (EntityInternal != null)
		{
			ActiveInternal = ActiveInternal && EntityInternal.Active;
		}
		if (ActiveInternal == activeInternal)
		{
			return;
		}
		if (ActiveInternal)
		{
			if (NeedEnable)
			{
				Do((EntityComponent self) =>
				{
					self.OnEnable();
					return true;
				}, "OnEnable");
			}
		}
		else if (NeedDisable)
		{
			string param = reason.ToString();
			Do((EntityComponent self, string? reason2) =>
			{
				self.OnDisable(reason2);
				return true;
			}, "OnDisable", param);
		}
	}

	public void RefreshEnable(string reason)
	{
		bool activeInternal = ActiveInternal;
		ActiveInternal = DisableHandlesMap.Count == 0 && DisableKeysMap.Count == 0;
		if (EntityInternal != null)
		{
			ActiveInternal = ActiveInternal && EntityInternal.Active;
		}
		if (ActiveInternal == activeInternal)
		{
			return;
		}
		if (ActiveInternal)
		{
			if (NeedEnable)
			{
				Do((EntityComponent self) =>
				{
					self.OnEnable();
					return true;
				}, "OnEnable");
			}
		}
		else if (NeedDisable)
		{
			Do((EntityComponent self, string? param) =>
			{
				self.OnDisable(param);
				return true;
			}, "OnDisable", reason);
		}
	}

	public bool Enable(int? handle, string reason)
	{
		if (!handle.HasValue || handle == 0 || !DisableHandlesMap.Remove(handle.Value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", Entity.Id);
			buffer[1] = ("EntityName", GetType().Name);
			buffer[2] = ("Handle", handle);
			buffer[3] = ("Reason", reason);
			instance.Error((ELogModule)9, (ELogAuthor)1, "组件激活失败句柄不存在", buffer);
			return false;
		}
		RefreshEnable(reason);
		return true;
	}

	public int Disable(string reason)
	{
		if (string.IsNullOrEmpty(reason))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "Disable的Reason不能使用undefined", ("Component", (object)GetType().Name));
		}
		else if (reason.Length < 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Component", GetType().Name);
			buffer[1] = ("Reason", reason);
			buffer[2] = ("限制的字符数量", 4);
			instance.Error((ELogModule)9, (ELogAuthor)3, "Disable的Reason字符串长度必须大于等于限制字符数量", buffer);
		}
		int num = ++DisableCount;
		DisableHandlesMap[num] = reason;
		RefreshEnable(reason);
		return num;
	}

	public void EnableByKey(EEntityDisableKey key, bool removeAll = true)
	{
		if (!DisableKeysMap.TryGetValue(key, out var value) || value <= 0)
		{
			DisableKeysMap.Remove(key);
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
		RefreshEnable(key);
	}

	public void DisableByKey(EEntityDisableKey reasonKey, bool noDuplicate = true)
	{
		int num = Math.Max(0, DisableKeysMap.GetValueOrDefault(reasonKey, 0));
		if (!noDuplicate || num <= 0)
		{
			DisableKeysMap[reasonKey] = num + 1;
			RefreshEnable(reasonKey);
		}
	}

	public void Tick(float delta)
	{
		if (!Active)
		{
			return;
		}
		try
		{
			OnTick(delta);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Id", Entity.Id);
			buffer[1] = ("entity", Entity.GetType().Name);
			buffer[2] = ("component", GetType().Name);
			buffer[3] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "组件 Tick 异常", ex, buffer);
		}
	}

	public void ForceTick(float delta)
	{
		if (!Active)
		{
			return;
		}
		try
		{
			OnForceTick(delta);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Id", Entity.Id);
			buffer[1] = ("entity", Entity.GetType().Name);
			buffer[2] = ("component", GetType().Name);
			buffer[3] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "组件 ForceTick 异常", ex, buffer);
		}
	}

	public void AfterTick(float delta)
	{
		if (!Active)
		{
			return;
		}
		try
		{
			OnAfterTick(delta);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Id", Entity.Id);
			buffer[1] = ("entity", Entity.GetType().Name);
			buffer[2] = ("component", GetType().Name);
			buffer[3] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "组件 AfterTick 异常", ex, buffer);
		}
	}

	public void ForceAfterTick(float delta)
	{
		if (!Active)
		{
			return;
		}
		try
		{
			OnForceAfterTick(delta);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Id", Entity.Id);
			buffer[1] = ("entity", Entity.GetType().Name);
			buffer[2] = ("component", GetType().Name);
			buffer[3] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)9, (ELogAuthor)1, "组件 ForceAfterTick 异常", ex, buffer);
		}
	}

	public void SetTimeDilation(float timeDilation)
	{
		if (NeedChangeTimeDilation)
		{
			Do((EntityComponent self, float param) =>
			{
				self.OnChangeTimeDilation(param);
				return true;
			}, "OnChangeTimeDilation", timeDilation);
		}
	}

	[OverrideFunction]
	protected virtual bool OnCreate(IEntityArgs? args = null)
	{
		return true;
	}

	protected virtual bool OnInitData(IEntityArgs? args = null)
	{
		return true;
	}

	[OverrideFunction]
	protected virtual bool OnInit()
	{
		return true;
	}

	[OverrideFunction]
	protected virtual bool OnDeinit()
	{
		return true;
	}

	[OverrideFunction]
	protected virtual bool OnClear()
	{
		return true;
	}

	[OverrideFunction]
	protected virtual bool OnStart()
	{
		return true;
	}

	[OverrideFunction]
	protected virtual void OnActivate()
	{
	}

	[OverrideFunction]
	protected virtual void OnPostActivate()
	{
	}

	[OverrideFunction]
	protected virtual bool OnEnd()
	{
		return true;
	}

	[OverrideFunction]
	protected virtual void OnEnable()
	{
	}

	[OverrideFunction]
	protected virtual void OnDisable(string reason)
	{
	}

	[OverrideFunction]
	protected virtual void OnTick(float delta)
	{
	}

	[OverrideFunction]
	protected virtual void OnForceTick(float delta)
	{
	}

	[OverrideFunction]
	protected virtual void OnAfterTick(float delta)
	{
	}

	[OverrideFunction]
	protected virtual void OnForceAfterTick(float delta)
	{
	}

	[OverrideFunction]
	protected virtual void OnChangeTimeDilation(float timeDilation)
	{
	}

	[OverrideFunction]
	public virtual void OnEntityWasRecentlyRenderedOnScreenChange(bool wasRecentlyRenderedOnScreen)
	{
	}

	[OverrideFunction]
	public virtual void OnEntityBudgetTickEnableChange(bool enable)
	{
	}

	public override string ToString()
	{
		return $"[object {GetType().Name}(Id={EntityInternal?.Id}){(Valid ? "" : "(D)")}]";
	}

	public string DumpDisableInfo()
	{
		List<string> list = new List<string>();
		string value = "";
		foreach (KeyValuePair<int, string> item in DisableHandlesMap)
		{
			list.Add($"{value}{{Component:{GetType().Name},Handle:{item.Key},Reason:{item.Value}}}");
			value = " ";
		}
		return string.Join("", list);
	}

	protected bool CheckClearObject(bool success, string objectName)
	{
		if (success)
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Component", GetType().Name);
		buffer[1] = ("Object", objectName);
		instance.Error((ELogModule)9, (ELogAuthor)30, "组件存在未定义清理方式的Object", buffer);
		return false;
	}

	public static bool operator !(EntityComponent? component)
	{
		if (component != null)
		{
			return !component.Valid;
		}
		return true;
	}

	public virtual bool ClearComponent(EntityComponent componentTemplate)
	{
		if (componentTemplate.EntityInternal == null)
		{
			EntityInternal = null;
		}
		else if (!CheckClearObject(EntityComponentSystem.ClearObject(EntityInternal), "EntityInternal"))
		{
			return false;
		}
		DisableCount = componentTemplate.DisableCount;
		if (componentTemplate.DisableHandlesMap != null && !CheckClearObject(EntityComponentSystem.ClearObject(DisableHandlesMap), "DisableHandlesMap"))
		{
			return false;
		}
		if (componentTemplate.DisableKeysMap != null && !CheckClearObject(EntityComponentSystem.ClearObject(DisableKeysMap), "DisableKeysMap"))
		{
			return false;
		}
		ActiveInternal = componentTemplate.ActiveInternal;
		return true;
	}
}

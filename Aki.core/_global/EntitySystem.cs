using System;
using System.Collections.Generic;

public class EntitySystem : Singleton
{
	private readonly TickEntityManager TickEntityManger = new TickEntityManager();

	private readonly TickEntityManager AfterTickEntityManger = new TickEntityManager();

	private TEntityDestroyHandle? DestroyHandle;

	private static EntitySystem? _instance;

	public static EntitySystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EntitySystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool Initialize()
	{
		TickEntityManger.Clear();
		AfterTickEntityManger.Clear();
		return true;
	}

	public void SetEntityDestroyHandle(TEntityDestroyHandle? handle)
	{
		DestroyHandle = handle;
	}

	public Entity? Create(Type typeOfEntity, int priority = 0, IEntityArgs? args = null)
	{
		Entity entity = (Entity)ObjectSystem.Instance.Create(typeOfEntity);
		if (!entity.Create(args))
		{
			ObjectSystem.Instance.Destroy(entity);
			return null;
		}
		if (entity.TickComponentManager.NeedTick)
		{
			TickEntityManger.Add(entity, priority);
		}
		if (entity.TickComponentManager.NeedAfterTick)
		{
			AfterTickEntityManger.Add(entity, priority);
		}
		return entity;
	}

	public T? Create<T>(int priority = 0, IEntityArgs? args = null) where T : Entity
	{
		return Create(typeof(T), priority, args) as T;
	}

	public bool CreateExternal(Entity entity, int priority = 0, IEntityArgs? args = null)
	{
		if (!ObjectSystem.Instance.CreateExternal(entity))
		{
			return false;
		}
		if (!entity.Create(args))
		{
			ObjectSystem.Instance.Destroy(entity);
			return false;
		}
		if (entity.TickComponentManager.NeedTick)
		{
			TickEntityManger.Add(entity, priority);
		}
		if (entity.TickComponentManager.NeedAfterTick)
		{
			AfterTickEntityManger.Add(entity, priority);
		}
		return true;
	}

	public bool Respawn(Entity entity, bool createExternal = false, int priority = 0, IEntityArgs? args = null)
	{
		if (!createExternal && !ObjectSystem.Instance.CreateExternal(entity))
		{
			return false;
		}
		if (!entity.Respawn(args))
		{
			return false;
		}
		if (entity.TickComponentManager.NeedTick)
		{
			TickEntityManger.Add(entity, priority);
		}
		if (entity.TickComponentManager.NeedAfterTick)
		{
			AfterTickEntityManger.Add(entity, priority);
		}
		return true;
	}

	public bool InitData(Entity entity, IEntityArgs? args = null)
	{
		return entity.InitData(args);
	}

	public bool Init(Entity entity)
	{
		if (!entity.Init())
		{
			ObjectSystem.Instance.Destroy(entity);
			return false;
		}
		return true;
	}

	public bool Start(Entity entity)
	{
		if (!entity.Start())
		{
			ObjectSystem.Instance.Destroy(entity);
			return false;
		}
		return true;
	}

	public void Activate(Entity entity)
	{
		entity.Activate();
	}

	public void PostActive(Entity entity)
	{
		entity.PostActivate();
	}

	public bool Destroy(Entity entity)
	{
		if (!ObjectSystem.Instance.Destroy(entity))
		{
			return false;
		}
		if (GameBudgetInterfaceController.IsOpen)
		{
			entity.UnregisterFromGameBudgetController();
		}
		if (entity.TickComponentManager.NeedTick)
		{
			TickEntityManger.Delete(entity.Id);
		}
		if (entity.TickComponentManager.NeedAfterTick)
		{
			AfterTickEntityManger.Delete(entity.Id);
		}
		if (!entity.End() || !entity.Clear())
		{
			return false;
		}
		DestroyHandle?.Invoke(entity);
		return true;
	}

	public bool DeSpawn(Entity entity)
	{
		if (!ObjectSystem.Instance.Destroy(entity))
		{
			return false;
		}
		if (GameBudgetInterfaceController.IsOpen)
		{
			entity.UnregisterFromGameBudgetController();
		}
		if (entity.TickComponentManager.NeedTick)
		{
			TickEntityManger.Delete(entity.Id);
		}
		if (entity.TickComponentManager.NeedAfterTick)
		{
			AfterTickEntityManger.Delete(entity.Id);
		}
		if (!entity.End() || !entity.Clear())
		{
			return false;
		}
		DestroyHandle?.Invoke(entity);
		return true;
	}

	public Entity? Get(int id)
	{
		List<ObjectBase> objects = ObjectSystem.Instance.Objects;
		int num = id >>> 16;
		Entity entity = ((num >= objects.Count) ? null : (objects[num] as Entity));
		if (entity == null)
		{
			return null;
		}
		if (entity.Id != id)
		{
			return null;
		}
		return entity;
	}

	public T? Get<T>(int id) where T : Entity
	{
		return Get(id) as T;
	}

	public T? GetComponent<T>(int id) where T : EntityComponent
	{
		Entity? entity = Get(id);
		if (entity == null)
		{
			return null;
		}
		return entity.GetComponent<T>();
	}

	public void ForceTick(float delta)
	{
		TickEntityManger.ForceTick(delta);
	}

	public void Tick(float delta)
	{
		TickEntityManger.Tick(delta);
	}

	public void ForceAfterTick(float delta)
	{
		TickEntityManger.ForceAfterTick(delta);
	}

	public void AfterTick(float delta)
	{
		AfterTickEntityManger.AfterTick(delta);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		EntitySystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EntitySystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

[Controller(0)]
public class BattleRegionController : ControllerBase
{
	private readonly Dictionary<int, HashSet<int>> ContainerToMembers = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, HashSet<int>> EntityToContainers = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, EBattleRegionType> ContainersTypes = new Dictionary<int, EBattleRegionType>();

	private static BattleRegionController? _Instance;

	public static BattleRegionController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		return ((ControllerBase)this).OnInit();
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (!EntityToContainers.Remove(handle.Id, out HashSet<int> value))
		{
			return;
		}
		foreach (int item in value)
		{
			if (ContainerToMembers.TryGetValue(item, out HashSet<int> value2))
			{
				value2.Remove(handle.Id);
			}
		}
	}

	private void AddContainerInternal(int containerId, EBattleRegionType regionType)
	{
		if (!ContainerToMembers.ContainsKey(containerId))
		{
			HashSet<int> value = new HashSet<int>();
			ContainerToMembers.Add(containerId, value);
			ContainersTypes.Add(containerId, regionType);
		}
	}

	private bool AddEntityToContainerInternal(int containerId, int entityId)
	{
		if (!ContainerToMembers[containerId].Add(entityId))
		{
			return false;
		}
		if (!EntityToContainers.TryGetValue(entityId, out HashSet<int> value))
		{
			value = new HashSet<int>();
			EntityToContainers[entityId] = value;
		}
		value.Add(containerId);
		return true;
	}

	public bool AddEntityToContainerWithType(int containerId, int entityId, EBattleRegionType regionType)
	{
		if (ContainersTypes.TryGetValue(containerId, out var value))
		{
			if (value != regionType)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("ContainerId", containerId);
				buffer[1] = ("ExistingType", value);
				buffer[2] = ("RequestedType", regionType);
				buffer[3] = ("EntityId", entityId);
				instance.Error((ELogModule)35, (ELogAuthor)116, "[BattleRegionController] 容器已存在且区域类型冲突", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
		}
		else
		{
			AddContainerInternal(containerId, regionType);
		}
		return AddEntityToContainerInternal(containerId, entityId);
	}

	public bool AddEntityToContainer(int containerId, int entityId)
	{
		if (!ContainerToMembers.ContainsKey(containerId))
		{
			return false;
		}
		return AddEntityToContainerInternal(containerId, entityId);
	}

	public bool RemoveEntityFromContainer(int containerId, int entityId)
	{
		if (!ContainerToMembers.TryGetValue(containerId, out HashSet<int> value) || !value.Remove(entityId))
		{
			return false;
		}
		if (EntityToContainers.TryGetValue(entityId, out HashSet<int> value2))
		{
			value2.Remove(containerId);
		}
		return true;
	}

	public void ClearContainer(int containerId)
	{
		if (!ContainerToMembers.Remove(containerId, out HashSet<int> value))
		{
			return;
		}
		foreach (int item in value)
		{
			if (EntityToContainers.TryGetValue(item, out HashSet<int> value2))
			{
				value2.Remove(containerId);
			}
		}
		ContainersTypes.Remove(containerId);
	}

	public IReadOnlySet<int>? GetContainerMembers(int containerId)
	{
		return ContainerToMembers.GetValueOrDefault(containerId);
	}

	public bool IsEntityInRegionType(int entityId, EBattleRegionType regionType)
	{
		if (!EntityToContainers.TryGetValue(entityId, out HashSet<int> value) || value.Count <= 0)
		{
			return false;
		}
		foreach (int item in value)
		{
			if (ContainersTypes.TryGetValue(item, out var value2) && value2 == regionType)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsEntityInContainer(int containerId, int entityId)
	{
		if (ContainerToMembers.TryGetValue(containerId, out HashSet<int> value))
		{
			return value.Contains(entityId);
		}
		return false;
	}

	public bool AreInSameContainer(int entityIdA, int entityIdB)
	{
		bool flag = EntityToContainers.TryGetValue(entityIdA, out HashSet<int> value) && value.Count > 0;
		bool flag2 = EntityToContainers.TryGetValue(entityIdB, out HashSet<int> value2) && value2.Count > 0;
		if (!flag && !flag2)
		{
			return true;
		}
		if (flag != flag2)
		{
			return false;
		}
		foreach (int item in value)
		{
			if (value2.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		ContainerToMembers.Clear();
		EntityToContainers.Clear();
		ContainersTypes.Clear();
		return ((ControllerBase)this).OnClear();
	}

	public static BattleRegionController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new BattleRegionController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleRegionController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

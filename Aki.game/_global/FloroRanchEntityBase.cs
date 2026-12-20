using System;
using System.Collections.Generic;
using Aki.Protocol;

public class FloroRanchEntityBase
{
	[StaticVariableRuleIgnore]
	private static Dictionary<Type, int> ComponentIndex = new Dictionary<Type, int>();

	public readonly int EntityId;

	public readonly EFloroRanchEntityType EntityType;

	private readonly List<FloroRanchEntityComponentBase?> ComponentList = new List<FloroRanchEntityComponentBase>();

	private static int GetByType(Type type)
	{
		if (ComponentIndex.TryGetValue(type, out var value))
		{
			return value;
		}
		EFloroRanchEntityComponent result;
		return ComponentIndex[type] = (int)(Enum.TryParse<EFloroRanchEntityComponent>(type.Name, out result) ? result : ((EFloroRanchEntityComponent)(-1)));
	}

	public FloroRanchEntityBase(FloroRanchPlayUnit entityData)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected I4, but got Unknown
		EntityId = entityData.PlayIncId;
		EntityType = (EFloroRanchEntityType)entityData.Type;
	}

	public void AddComponent<T>() where T : FloroRanchEntityComponentBase, new()
	{
		int index = FloroRanchEntityComponentIndexGetter<T>.Index;
		if (index < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entityName", GetType().Name);
			buffer[1] = ("componentName", typeof(T).Name);
			instance.Error((ELogModule)249, (ELogAuthor)59, "组件未注册, 请检查是否使用在EFloroRanchEntityComponent注册", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (index >= ComponentList.Count)
		{
			for (int i = ComponentList.Count; i <= index; i++)
			{
				ComponentList.Add(null);
			}
		}
		if (ComponentList[index] != null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("entityName", GetType().Name);
			buffer2[1] = ("componentName", typeof(T).Name);
			instance2.Error((ELogModule)249, (ELogAuthor)59, "添加组件失败：组件已存在，请勿重复添加！", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			T val = new T();
			val.Create(this);
			ComponentList[index] = val;
		}
	}

	public void AddComponent(Type componentType, Func<FloroRanchEntityComponentBase> ctor)
	{
		int byType = GetByType(componentType);
		if (byType < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entityName", GetType().Name);
			buffer[1] = ("componentName", componentType.Name);
			instance.Error((ELogModule)249, (ELogAuthor)59, "组件未注册, 请检查是否使用在EFloroRanchEntityComponent注册", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (byType >= ComponentList.Count)
		{
			for (int i = ComponentList.Count; i <= byType; i++)
			{
				ComponentList.Add(null);
			}
		}
		if (ComponentList[byType] != null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("entityName", GetType().Name);
			buffer2[1] = ("componentName", componentType.Name);
			instance2.Error((ELogModule)249, (ELogAuthor)59, "添加组件失败：组件已存在，请勿重复添加！", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			FloroRanchEntityComponentBase floroRanchEntityComponentBase = ctor();
			floroRanchEntityComponentBase.Create(this);
			ComponentList[byType] = floroRanchEntityComponentBase;
		}
	}

	public T? GetComponent<T>() where T : FloroRanchEntityComponentBase
	{
		int index = FloroRanchEntityComponentIndexGetter<T>.Index;
		return ComponentList[index] as T;
	}

	public T? CheckGetComponent<T>() where T : FloroRanchEntityComponentBase
	{
		T? component = GetComponent<T>();
		if (component == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("entityId", EntityId);
			buffer[1] = ("entityName", GetType().Name);
			buffer[2] = ("component", FloroRanchEntityComponentIndexGetter<T>.Index);
			instance.Error((ELogModule)249, (ELogAuthor)59, "获取组件失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		return component;
	}

	public List<FloroRanchEntityDataBaseComponent> GetDataComponentList()
	{
		List<FloroRanchEntityDataBaseComponent> list = new List<FloroRanchEntityDataBaseComponent>();
		foreach (FloroRanchEntityComponentBase component in ComponentList)
		{
			if (component != null && component is FloroRanchEntityDataBaseComponent item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public FloroRanchUiItemBaseComponent? GetUiItemComponent()
	{
		foreach (FloroRanchEntityComponentBase component in ComponentList)
		{
			if (component != null && component is FloroRanchUiItemBaseComponent result)
			{
				return result;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("entityId", EntityId);
		buffer[1] = ("entityName", GetType().Name);
		buffer[2] = ("component", "FloroRanchUiItemBaseComponent");
		instance.Error((ELogModule)249, (ELogAuthor)59, "获取组件失败", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	public void Init()
	{
		foreach (FloroRanchEntityComponentBase component in ComponentList)
		{
			component?.Init();
		}
	}

	public void Tick(float deltaTime)
	{
		foreach (FloroRanchEntityComponentBase component in ComponentList)
		{
			component?.Tick(deltaTime);
		}
	}

	public void End()
	{
		foreach (FloroRanchEntityComponentBase component in ComponentList)
		{
			component?.End();
		}
	}

	public void RefreshEntityData(FloroRanchPlayUnit entityData)
	{
		foreach (FloroRanchEntityDataBaseComponent dataComponent in GetDataComponentList())
		{
			dataComponent.RefreshEntityData(entityData);
		}
	}

	public int GetPoint()
	{
		return CheckGetComponent<FloroRanchEntityDataComponent>()?.Point ?? (-1);
	}

	public int GetRarity()
	{
		int result = -1;
		switch (EntityType)
		{
		case EFloroRanchEntityType.Card:
		{
			FloroRanchCardDataComponent floroRanchCardDataComponent = CheckGetComponent<FloroRanchCardDataComponent>();
			if (floroRanchCardDataComponent != null && floroRanchCardDataComponent.CardData != null)
			{
				result = floroRanchCardDataComponent.CardData.GetRarity();
			}
			break;
		}
		case EFloroRanchEntityType.Toy:
		{
			FloroRanchToyDataComponent floroRanchToyDataComponent = CheckGetComponent<FloroRanchToyDataComponent>();
			if (floroRanchToyDataComponent != null && floroRanchToyDataComponent.ToyData != null)
			{
				result = floroRanchToyDataComponent.ToyData.GetRarity();
			}
			break;
		}
		}
		return result;
	}

	public int GetRace()
	{
		int result = -1;
		switch (EntityType)
		{
		case EFloroRanchEntityType.Card:
		{
			FloroRanchCardDataComponent floroRanchCardDataComponent = CheckGetComponent<FloroRanchCardDataComponent>();
			if (floroRanchCardDataComponent != null && floroRanchCardDataComponent.CardData != null)
			{
				result = floroRanchCardDataComponent.CardData.GetRace();
			}
			break;
		}
		case EFloroRanchEntityType.Toy:
		{
			FloroRanchToyDataComponent floroRanchToyDataComponent = CheckGetComponent<FloroRanchToyDataComponent>();
			if (floroRanchToyDataComponent != null && floroRanchToyDataComponent.ToyData != null)
			{
				result = floroRanchToyDataComponent.ToyData.GetRace();
			}
			break;
		}
		}
		return result;
	}

	public string Info()
	{
		List<FloroRanchEntityDataBaseComponent> dataComponentList = GetDataComponentList();
		List<string> list = new List<string>();
		for (int num = dataComponentList.Count - 1; num >= 0; num--)
		{
			FloroRanchEntityDataBaseComponent floroRanchEntityDataBaseComponent = dataComponentList[num];
			list.Add(floroRanchEntityDataBaseComponent.Info());
		}
		return string.Join(" ", list);
	}

	public string DebugInfo()
	{
		List<FloroRanchEntityDataBaseComponent> dataComponentList = GetDataComponentList();
		List<string> list = new List<string>();
		foreach (FloroRanchEntityDataBaseComponent item in dataComponentList)
		{
			list.Add(item.DebugInfo());
		}
		string text = string.Join(" ", list);
		return "<color=Orange>【" + text + "】</color>";
	}

	public string DebugUiShowInfo()
	{
		List<FloroRanchEntityDataBaseComponent> dataComponentList = GetDataComponentList();
		List<string> list = new List<string>();
		foreach (FloroRanchEntityDataBaseComponent item in dataComponentList)
		{
			list.Add(item.DebugInfo());
		}
		string text = string.Join("\n", list);
		return "<color=Red>" + text + "</color>";
	}
}

using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class ItemMaterialManager : Singleton
{
	protected ItemMaterialGlobalController? GlobalController;

	protected List<ItemMaterialActorController> ActorControllers = new List<ItemMaterialActorController>();

	public Dictionary<int, ItemMaterialGlobalController> AllGlobalControllerInfoMap = new Dictionary<int, ItemMaterialGlobalController>();

	public Dictionary<int, ItemMaterialActorController> AllActorControllerInfoMap = new Dictionary<int, ItemMaterialActorController>();

	public Dictionary<int, ItemMaterialSimpleController> AllMaterialSimpleControllers = new Dictionary<int, ItemMaterialSimpleController>();

	public int IndexCountGlobal = -1;

	public int IndexCount = -1;

	public int IndexCountSimple = -1;

	public readonly int RefErrorCount = 5;

	public ItemMaterialDataMap? DataMap;

	public bool IsInit;

	public List<int> WaitList = new List<int>();

	private static ItemMaterialManager? _instance;

	public static ItemMaterialManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ItemMaterialManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		GlobalController = null;
		ActorControllers = new List<ItemMaterialActorController>();
		IndexCountGlobal = -1;
		IndexCount = -1;
		AllGlobalControllerInfoMap = new Dictionary<int, ItemMaterialGlobalController>();
		AllActorControllerInfoMap = new Dictionary<int, ItemMaterialActorController>();
		IsInit = true;
	}

	public void Tick(float delta)
	{
		RenderStats.Init();
		float deltaSecond = delta * 0.001f;
		List<int> list = new List<int>();
		if (!IsInit)
		{
			Initialize();
		}
		int key;
		if (AllGlobalControllerInfoMap.Count > 0)
		{
			foreach (KeyValuePair<int, ItemMaterialGlobalController> item2 in AllGlobalControllerInfoMap)
			{
				item2.Deconstruct(out key, out var value);
				int key2 = key;
				ItemMaterialGlobalController itemMaterialGlobalController = value;
				if (itemMaterialGlobalController.IsValid())
				{
					itemMaterialGlobalController.Update(deltaSecond);
					continue;
				}
				itemMaterialGlobalController.Destroy();
				AllGlobalControllerInfoMap.Remove(key2);
			}
		}
		if (AllActorControllerInfoMap.Count > 0)
		{
			foreach (KeyValuePair<int, ItemMaterialActorController> item3 in AllActorControllerInfoMap)
			{
				item3.Deconstruct(out key, out var value2);
				int item = key;
				ItemMaterialActorController itemMaterialActorController = value2;
				if (itemMaterialActorController.IsValid() && itemMaterialActorController.GetLifeTimeController() != null)
				{
					itemMaterialActorController.Update(deltaSecond);
				}
				else
				{
					list.Add(item);
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num = list[i];
			if (AllActorControllerInfoMap.Remove(num, out ItemMaterialActorController value3))
			{
				value3.Destroy();
			}
			else
			{
				Log.Instance.Error((ELogModule)79, (ELogAuthor)33, "单体交互物材质控制器队列已经没有目标控制器，卸载失败", new ReadOnlySpan<(string, object)>(("handle", (object)num)));
			}
			ItemMaterialDataMap? dataMap = DataMap;
			if (dataMap == null || !((UnrealObject)dataMap).IsValid())
			{
				return;
			}
			DataMap?.Map.Remove((float)num);
		}
		if (AllMaterialSimpleControllers.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ItemMaterialSimpleController> allMaterialSimpleController in AllMaterialSimpleControllers)
		{
			allMaterialSimpleController.Deconstruct(out key, out var value4);
			value4.UpdateParameters();
		}
	}

	public int AddMaterialData(AActor? actor, ItemMaterialControllerActorData? materialData)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)79, (ELogAuthor)33, "想要添加单体交互物材质控制器，但是传入的Actor是无效的", new ReadOnlySpan<(string, object)>(("Actor", (object)actor)));
			return -1;
		}
		if (materialData == null || !((UnrealObject)materialData).IsValid())
		{
			Log.Instance.Error((ELogModule)79, (ELogAuthor)33, "想要添加单体交互物材质控制器，但是传入的Data是无效的", new ReadOnlySpan<(string, object)>(("Actor", (object)actor)));
			return -1;
		}
		ItemMaterialDataMap? dataMap = DataMap;
		if (dataMap == null || !((UnrealObject)dataMap).IsValid())
		{
			DataMap = ActorSystem.Instance.Get(ItemMaterialDataMap.StaticClass(), FTransformDouble.Identity, (AActor)null, true) as ItemMaterialDataMap;
			DataMap.Map.Empty(0);
		}
		IndexCount++;
		int indexCount = IndexCount;
		ItemMaterialControllerActorData itemMaterialControllerActorData = default;
		if (!DataMap.Map.TryGetValue((float)indexCount, ref itemMaterialControllerActorData) || !((UnrealObject)itemMaterialControllerActorData).IsValid())
		{
			DataMap.Map[(float)indexCount] = materialData;
			AllActorControllerInfoMap[indexCount] = new ItemMaterialActorController(actor, materialData);
			return indexCount;
		}
		return -1;
	}

	public bool DisableActorData(int handle)
	{
		if (AllActorControllerInfoMap == null)
		{
			return false;
		}
		if (AllActorControllerInfoMap.TryGetValue(handle, out ItemMaterialActorController value))
		{
			if (value != null)
			{
				value.Stop();
				return true;
			}
			return false;
		}
		return false;
	}

	public bool DisableAllActorData()
	{
		if (AllActorControllerInfoMap == null)
		{
			Log.Instance.Error((ELogModule)79, (ELogAuthor)33, "不满足删除单体交互物材质控制器的条件，返回false", new ReadOnlySpan<(string, object)>(("handle", (object)(-1))));
			return false;
		}
		foreach (var (item, itemMaterialActorController2) in AllActorControllerInfoMap)
		{
			itemMaterialActorController2.Stop();
			WaitList.Add(item);
		}
		ItemMaterialDataMap? dataMap = DataMap;
		if (dataMap == null || !((UnrealObject)dataMap).IsValid())
		{
			return false;
		}
		DataMap?.Map.Empty(0);
		IndexCount = -1;
		return true;
	}

	public int AddSimpleMaterialController(AActor? actor, Dictionary<FName, float> scalarParameterValue, Dictionary<FName, FLinearColor> vectorParameterValue)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)79, (ELogAuthor)33, "想要添加单体交互物材质控制器，但是传入的Actor是无效的", new ReadOnlySpan<(string, object)>(("Actor", (object)actor)));
			return -1;
		}
		int num = 0;
		foreach (var (num3, itemMaterialSimpleController2) in AllMaterialSimpleControllers)
		{
			if (itemMaterialSimpleController2.GetActor() == actor)
			{
				num = num3;
				itemMaterialSimpleController2.ScalarParameterValue = scalarParameterValue;
				itemMaterialSimpleController2.VectorParameterValue = vectorParameterValue;
				return num;
			}
		}
		IndexCountSimple++;
		num = IndexCountSimple;
		ItemMaterialSimpleController itemMaterialSimpleController3 = new ItemMaterialSimpleController(actor);
		itemMaterialSimpleController3.ScalarParameterValue = scalarParameterValue;
		itemMaterialSimpleController3.VectorParameterValue = vectorParameterValue;
		AllMaterialSimpleControllers[num] = itemMaterialSimpleController3;
		return num;
	}

	public bool DisableSimpleMaterialController(int handle)
	{
		if (AllMaterialSimpleControllers == null)
		{
			return false;
		}
		AllMaterialSimpleControllers.Remove(handle);
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ItemMaterialManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ItemMaterialManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

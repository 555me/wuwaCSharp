using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class UiModelResourcesManager : Singleton
{
	private readonly Dictionary<int, int[]> LoadUiModelHandleMap;

	private int UiModelHandleIdInternal;

	private readonly HashSet<int> LoadingReasonScopedBatchIds = new HashSet<int>();

	public readonly int InvalidValue;

	private static UiModelResourcesManager? _instance;

	private int UiModelHandleId => UiModelHandleIdInternal++;

	public static UiModelResourcesManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiModelResourcesManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public UiModelResourcesManager()
	{
		LoadUiModelHandleMap = new Dictionary<int, int[]>();
		UiModelHandleIdInternal = 0;
		InvalidValue = 0;
	}

	public int LoadUiModelResources(List<string> paths, Action<EUiRoleLoadResult, Dictionary<string, UObject>?>? callback = null, EResourceLoadPriority priority = (EResourceLoadPriority)100, bool scopeLoadingReason = false)
	{
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		if (paths == null || paths.Count == 0)
		{
			Log.Instance.Error((ELogModule)188, (ELogAuthor)10, "加载资源内容为空,检查一下传进来的数据", default(ReadOnlySpan<(string, object)>));
			callback?.Invoke(EUiRoleLoadResult.Fail, null);
			return 0;
		}
		List<string> completeList = new List<string>();
		List<string> finishList = new List<string>();
		int modelHandleId = UiModelHandleId;
		if (scopeLoadingReason && modelHandleId == InvalidValue)
		{
			modelHandleId = UiModelHandleId;
		}
		Dictionary<string, UObject> loadedResources = new Dictionary<string, UObject>();
		LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)3, (ELoadModeReason)7);
		LoadUiModelHandleMap[modelHandleId] = Array.Empty<int>();
		if (scopeLoadingReason)
		{
			LoadingReasonScopedBatchIds.Add(modelHandleId);
		}
		List<int> list = new List<int>();
		foreach (string path in paths)
		{
			int item = ResourceSystem.Instance.LoadAsync<UObject>(path, (Action<UObject, string>)((UObject? result, string loadPath) =>
			{
				if (result != null)
				{
					completeList.Add(loadPath);
					loadedResources[loadPath] = result;
				}
				finishList.Add(loadPath);
				if (finishList.Count == paths.Count)
				{
					LoadUiModelHandleMap.Remove(modelHandleId);
					try
					{
						if (completeList.Count != finishList.Count)
						{
							callback?.Invoke(EUiRoleLoadResult.LoadingMissing, null);
						}
						else
						{
							callback?.Invoke(EUiRoleLoadResult.Success, loadedResources);
						}
					}
					finally
					{
						ReleaseLoadingReason(modelHandleId);
					}
				}
			}), priority, "js_undefined");
			if (LoadUiModelHandleMap.ContainsKey(modelHandleId))
			{
				list.Add(item);
			}
		}
		LoadUiModelHandleMap[modelHandleId] = list.ToArray();
		return modelHandleId;
	}

	public int LoadUiRoleAllResourceByRoleConfigId(int roleId, Action<EUiRoleLoadResult, Dictionary<string, UObject>?>? callback = null)
	{
		List<string> list = new List<string>();
		list.AddRange(GetRoleResourcesPath(roleId));
		list.Add(EffectUtil.GetEffectPath("ChangeRoleMaterialController"));
		return LoadUiModelResources(list, callback, (EResourceLoadPriority)100);
	}

	public void CancelUiModelResourceLoad(int handleId)
	{
		if (handleId != InvalidValue && LoadUiModelHandleMap.TryGetValue(handleId, out int[] value))
		{
			int[] array = value;
			foreach (int num in array)
			{
				ResourceSystem.Instance.CancelAsyncLoad(num);
			}
			ReleaseLoadingReason(handleId);
		}
	}

	private void ReleaseLoadingReason(int modelHandleId)
	{
		LoadingReasonScopedBatchIds.Remove(modelHandleId);
		if (LoadingReasonScopedBatchIds.Count <= 0 && LoadModeManager.Instance.IsReasonTargetNotDefault((ELoadModeReason)7))
		{
			LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)7);
		}
	}

	public List<string> GetRoleResourcesPath(int roleConfigId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleConfigId);
		RoleInfo value = roleConfig.Value;
		SModelConfig modelConfig = ModelUtil.GetModelConfig(value.UiMeshId);
		list.Add(((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName());
		value = roleConfig.Value;
		list.Add(value.UiScenePerformanceABP);
		TArray<SModelChildMeshConfig> uI用子网格体 = modelConfig.UI用子网格体;
		if (uI用子网格体 != null)
		{
			for (int i = 0; i < uI用子网格体.Num(); i++)
			{
				list.Add(((FSoftObjectPtr)uI用子网格体.Get(i).SkeletalMesh).ToAssetPathName());
			}
		}
		return list;
	}

	public List<string> GetWeaponResourcesPath(int weaponId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		WeaponConf value = WeaponConfig.Instance.GetWeaponConfigByItemId(weaponId).Value;
		Span<int> modelsBytes = value.GetModelsBytes();
		for (int i = 0; i < modelsBytes.Length; i++)
		{
			SModelConfig? modelConfig = ModelUtil.GetModelConfig(modelsBytes[i]);
			string text = ((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName();
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
			string text2 = ((FSoftObjectPtr)modelConfig.动画蓝图).ToAssetPathName();
			if (!string.IsNullOrEmpty(text2))
			{
				list.Add(text2);
			}
			FSoftObjectPath dA = modelConfig.DA;
			string text3 = ((dA != null) ? dA.GetAssetPathString() : null);
			if (!string.IsNullOrEmpty(text3))
			{
				list.Add(text3);
			}
		}
		return list;
	}

	public string[] GetHuluResourcesPath(int huluId)
	{
		List<string> list = new List<string>();
		SModelConfig? modelConfig = ModelUtil.GetModelConfig(huluId);
		string text = ((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName();
		if (!string.IsNullOrEmpty(text))
		{
			list.Add(text);
		}
		string text2 = ((FSoftObjectPtr)modelConfig.动画蓝图).ToAssetPathName();
		if (!string.IsNullOrEmpty(text2))
		{
			list.Add(text2);
		}
		return list.ToArray();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiModelResourcesManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiModelResourcesManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

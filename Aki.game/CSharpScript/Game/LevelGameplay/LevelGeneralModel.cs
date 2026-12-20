using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.LevelGamePlay.LevelConditions;
using CSharpScript.Game.LevelGamePlay.LevelEvents;
using CSharpScript.Game.LevelGamePlay.LevelListeners;

namespace CSharpScript.Game.LevelGamePlay;

[Model(0)]
public class LevelGeneralModel : ModelBase
{
	public const string LEVLE_CONDITION_DEBUG_KEY = "LevelCondition";

	public Dictionary<long, string>? CreatureGenAddTagList;

	public bool InteractionDebug;

	private List<GuaranteeActionInfo>? SceneGuaranteeInfos;

	private readonly Dictionary<EntityHandle, List<GuaranteeActionInfo>> EntityGuaranteeInfos = new Dictionary<EntityHandle, List<GuaranteeActionInfo>>();

	private int LevelConditionGroupIncId = -1;

	private static LevelGeneralModel? _Instance;

	public static LevelGeneralModel Instance => _Instance;

	protected override bool OnInit()
	{
		CreatureGenAddTagList = new Dictionary<long, string>();
		InteractionDebug = false;
		SceneGuaranteeInfos = new List<GuaranteeActionInfo>();
		LevelEventCenter.RegistEvents();
		LevelConditionCenter.Instance.RegistConditions();
		GuaranteeActionCenter.Instance.RegGuaranteeActions();
		LevelListenerCenter.Init();
		SceneInteractSearchStrategyRegistry.Instance.Init();
		LevelEntityAbilityCenter.Instance.Init();
		return true;
	}

	protected override bool OnClear()
	{
		CreatureGenAddTagList = null;
		InteractionDebug = false;
		SceneGuaranteeInfos = null;
		EntityGuaranteeInfos.Clear();
		LevelListenerCenter.Clear();
		LevelEntityAbilityCenter.Instance.Clear();
		SceneInteractPointManager.Instance.Clear();
		SceneInteractSearchStrategyRegistry.Instance.Clear();
		return true;
	}

	public void AddSceneGuaranteeActionInfo(GuaranteeActionInfo targetActionInfo)
	{
		SceneGuaranteeInfos.Add(targetActionInfo);
	}

	public GuaranteeActionInfo? PopSceneGuaranteeActionInfo(GuaranteeActionInfo targetActionInfo)
	{
		EActionFilterMode actionFilterMode = GuaranteeActionCenter.Instance.GetActionFilterMode(targetActionInfo.Name);
		if (actionFilterMode == EActionFilterMode.Never)
		{
			return null;
		}
		List<GuaranteeActionInfo> sceneGuaranteeInfos = SceneGuaranteeInfos;
		for (int num = sceneGuaranteeInfos.Count - 1; num >= 0; num--)
		{
			GuaranteeActionInfo guaranteeActionInfo = sceneGuaranteeInfos[num];
			if (guaranteeActionInfo.Name == targetActionInfo.Name && (actionFilterMode == EActionFilterMode.SameName || GuaranteeActionCenter.Instance.IsSameAction(guaranteeActionInfo, targetActionInfo)))
			{
				sceneGuaranteeInfos.RemoveAt(num);
				return guaranteeActionInfo;
			}
		}
		return null;
	}

	public bool HasSceneGuaranteeActionInfo(GuaranteeActionInfo targetActionInfo, EActionFilterMode compareMode)
	{
		if (compareMode == EActionFilterMode.Never)
		{
			return false;
		}
		return SceneGuaranteeInfos.Exists((GuaranteeActionInfo actionInfo) => (compareMode == EActionFilterMode.SameName) ? (actionInfo.Name == targetActionInfo.Name) : GuaranteeActionCenter.Instance.IsSameAction(actionInfo, targetActionInfo));
	}

	public List<GuaranteeActionInfo>? RemoveSceneGuaranteeActionInfos()
	{
		List<GuaranteeActionInfo>? sceneGuaranteeInfos = SceneGuaranteeInfos;
		SceneGuaranteeInfos = new List<GuaranteeActionInfo>();
		return sceneGuaranteeInfos;
	}

	public int MakeConditionGroupIncId()
	{
		LevelConditionGroupIncId++;
		return LevelConditionGroupIncId;
	}

	public void AddEntityGuaranteeActionInfo(int? entityId, GuaranteeActionInfo targetActionInfo)
	{
		if ((!entityId.HasValue || entityId.GetValueOrDefault() == 0) ? true : false)
		{
			return;
		}
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId.Value);
		if (handle != null && handle.Valid)
		{
			if (!EntityGuaranteeInfos.ContainsKey(handle))
			{
				EntityGuaranteeInfos[handle] = new List<GuaranteeActionInfo>();
			}
			EntityGuaranteeInfos[handle].Add(targetActionInfo);
		}
	}

	public GuaranteeActionInfo? PopEntityGuaranteeActionInfo(int? entityId, GuaranteeActionInfo targetActionInfo)
	{
		if ((!entityId.HasValue || entityId.GetValueOrDefault() == 0) ? true : false)
		{
			return null;
		}
		EActionFilterMode actionFilterMode = GuaranteeActionCenter.Instance.GetActionFilterMode(targetActionInfo.Name);
		if (actionFilterMode == EActionFilterMode.Never)
		{
			return null;
		}
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId.Value);
		if (handle != null && handle.Valid && EntityGuaranteeInfos.ContainsKey(handle))
		{
			List<GuaranteeActionInfo> list = EntityGuaranteeInfos[handle];
			for (int num = list.Count - 1; num >= 0; num--)
			{
				GuaranteeActionInfo guaranteeActionInfo = list[num];
				if (guaranteeActionInfo.Name == targetActionInfo.Name && (actionFilterMode == EActionFilterMode.SameName || GuaranteeActionCenter.Instance.IsSameAction(guaranteeActionInfo, targetActionInfo)))
				{
					list.RemoveAt(num);
					if (list.Count == 0)
					{
						EntityGuaranteeInfos.Remove(handle);
					}
					else
					{
						EntityGuaranteeInfos[handle] = list;
					}
					return guaranteeActionInfo;
				}
			}
		}
		return null;
	}

	public bool HasEntityGuaranteeActionInfo(int? entityId, GuaranteeActionInfo targetActionInfo, EActionFilterMode compareMode)
	{
		if ((!entityId.HasValue || entityId.GetValueOrDefault() == 0) ? true : false)
		{
			return false;
		}
		if (compareMode == EActionFilterMode.Never)
		{
			return false;
		}
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId.Value);
		if (handle != null && handle.Valid && EntityGuaranteeInfos.ContainsKey(handle))
		{
			return EntityGuaranteeInfos[handle].Exists((GuaranteeActionInfo actionInfo) => (compareMode == EActionFilterMode.SameName) ? (actionInfo.Name == targetActionInfo.Name) : GuaranteeActionCenter.Instance.IsSameAction(actionInfo, targetActionInfo));
		}
		return false;
	}

	public List<GuaranteeActionInfo>? RemoveEntityGuaranteeActionInfos(EntityHandle entityHandle)
	{
		if (EntityGuaranteeInfos.ContainsKey(entityHandle))
		{
			List<GuaranteeActionInfo> result = null;
			if (entityHandle != null && entityHandle.Valid)
			{
				result = EntityGuaranteeInfos[entityHandle];
			}
			EntityGuaranteeInfos.Remove(entityHandle);
			return result;
		}
		return null;
	}

	public Dictionary<EntityHandle, List<GuaranteeActionInfo>> GetEntityGuaranteeActionInfos()
	{
		return EntityGuaranteeInfos;
	}

	public void ClearEntityGuaranteeActionInfos()
	{
		EntityGuaranteeInfos.Clear();
	}

	public static LevelGeneralModel GetOrCreateInstance()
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
		_Instance = new LevelGeneralModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelGeneralModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

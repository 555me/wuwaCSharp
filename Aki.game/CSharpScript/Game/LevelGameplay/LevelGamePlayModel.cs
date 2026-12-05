using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.OperationRestrict;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Interface;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay;

public class LevelGamePlayModel : ModelBase
{
	private bool WorldLoad;

	private bool WorldTeleport;

	private Queue<Action>? LoadHandle;

	public bool LevelRestrictOperationBlockAll;

	public IFlowerPollutionManager? FlowerPollutionManager;

	public WeakMap<UPrimitiveComponent, string>? PreservedCollisionProfileMap;

	public WeakSet<AActor>? EndPlayHookedActors;

	private Dictionary<int, int>? GuidePathRegistered;

	private Dictionary<int, List<Action<IGuidePathVisibilityHost>>>? GuidePathPending;

	private static LevelGamePlayModel? _Instance;

	public static LevelGamePlayModel Instance => _Instance;

	private void HandleWorldDone()
	{
		SetWorldLoad(value: true);
	}

	private void OnDisActiveBattleView()
	{
		if (LevelRestrictOperationBlockAll)
		{
			OperationRestrictUtils.Instance.SetInputBlockRestrict(enable: false);
		}
	}

	private void OnActiveBattleView()
	{
		if (LevelRestrictOperationBlockAll)
		{
			OperationRestrictUtils.Instance.SetInputBlockRestrict(enable: true);
		}
	}

	protected override bool OnInit()
	{
		WorldLoad = false;
		WorldTeleport = true;
		LoadHandle = new Queue<Action>(4);
		PreservedCollisionProfileMap = new WeakMap<UPrimitiveComponent, string>();
		EndPlayHookedActors = new WeakSet<AActor>();
		GuidePathRegistered = new Dictionary<int, int>();
		GuidePathPending = new Dictionary<int, List<Action<IGuidePathVisibilityHost>>>();
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)HandleWorldDone);
		EventSystem.Instance.Add(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		return true;
	}

	public void AddLoadNotify(Action handle)
	{
		LoadHandle.Push(handle);
		UpdateLoadNotify();
	}

	public void SetWorldLoad(bool value)
	{
		WorldLoad = value;
		UpdateLoadNotify();
	}

	public void SetWorldTeleport(bool worldTeleport)
	{
		WorldTeleport = worldTeleport;
		UpdateLoadNotify();
	}

	public void UpdateLoadNotify()
	{
		if (WorldTeleport && WorldLoad)
		{
			while (LoadHandle.Size > 0)
			{
				LoadHandle.Pop()?.Invoke();
			}
		}
	}

	public void ExecuteActionsNew(List<ActionInfo> actions, GeneralContext context, Action<ELevelEventState>? finishCallback = null)
	{
		LevelGeneralController.Instance.ExecuteActionsNew(actions, context, finishCallback);
	}

	public void RegisterGuidePathHost(int pbDataId, int entityId)
	{
		if (pbDataId <= 0 || entityId <= 0 || GuidePathRegistered == null || GuidePathPending == null)
		{
			return;
		}
		GuidePathRegistered[pbDataId] = entityId;
		if (!GuidePathPending.TryGetValue(pbDataId, out List<Action<IGuidePathVisibilityHost>> value) || value.Count == 0)
		{
			return;
		}
		GuidePathPending.Remove(pbDataId);
		SceneItemGuidePathComponent component = EntitySystem.Instance.GetComponent<SceneItemGuidePathComponent>(entityId);
		if (component == null)
		{
			return;
		}
		foreach (Action<IGuidePathVisibilityHost> item in value)
		{
			item(component);
		}
	}

	public void UnregisterGuidePathHost(int pbDataId, int entityId)
	{
		if (pbDataId > 0 && entityId > 0 && GuidePathRegistered != null && GuidePathRegistered.TryGetValue(pbDataId, out var value) && value == entityId)
		{
			GuidePathRegistered.Remove(pbDataId);
		}
	}

	public IGuidePathVisibilityHost? GetGuidePathHost(int pbDataId)
	{
		if (pbDataId <= 0)
		{
			return null;
		}
		if (GuidePathRegistered == null || !GuidePathRegistered.TryGetValue(pbDataId, out var value) || value <= 0)
		{
			return null;
		}
		return EntitySystem.Instance.GetComponent<SceneItemGuidePathComponent>(value);
	}

	public Action? RegisterPendingGuidePathHandler(int pbDataId, Action<IGuidePathVisibilityHost> handler)
	{
		if (pbDataId <= 0)
		{
			return null;
		}
		if (GuidePathRegistered == null || GuidePathPending == null)
		{
			return null;
		}
		IGuidePathVisibilityHost guidePathHost = GetGuidePathHost(pbDataId);
		if (guidePathHost != null)
		{
			handler(guidePathHost);
			return null;
		}
		if (!GuidePathPending.TryGetValue(pbDataId, out List<Action<IGuidePathVisibilityHost>> value))
		{
			value = new List<Action<IGuidePathVisibilityHost>>();
			GuidePathPending[pbDataId] = value;
		}
		value.Add(handler);
		return () =>
		{
			if (GuidePathPending != null && GuidePathPending.TryGetValue(pbDataId, out List<Action<IGuidePathVisibilityHost>> value2))
			{
				int num = value2.IndexOf(handler);
				if (num >= 0)
				{
					value2.RemoveAt(num);
				}
				if (value2.Count == 0)
				{
					GuidePathPending?.Remove(pbDataId);
				}
			}
		};
	}

	protected override bool OnClear()
	{
		WorldLoad = false;
		WorldTeleport = false;
		LoadHandle = null;
		PreservedCollisionProfileMap = null;
		EndPlayHookedActors = null;
		GuidePathRegistered?.Clear();
		GuidePathRegistered = null;
		GuidePathPending?.Clear();
		GuidePathPending = null;
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)HandleWorldDone);
		EventSystem.Instance.Remove(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		LevelEventLockMaskModule.Clear();
		return true;
	}

	public static LevelGamePlayModel GetOrCreateInstance()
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
		_Instance = new LevelGamePlayModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelGamePlayModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

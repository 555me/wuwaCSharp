using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor.MechaRangedCollect;
using Aki.Game.NewWorld.Character.Role.Mecha.Stunt;
using Aki.Game.NewWorld.Player.Component;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Common.Event;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public class SceneInteractSessionHostComponent : EntityComponent
{
	private readonly Dictionary<SceneInteractSessionKey, ISceneInteractInputProcessor> Processors = new Dictionary<SceneInteractSessionKey, ISceneInteractInputProcessor>();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnEntityRemoved);
		SceneInteractPointManager.Instance.AddPointRemovedListener(OnPointRemoved);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.Remove<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnEntityRemoved);
		SceneInteractPointManager.Instance.RemovePointRemovedListener(OnPointRemoved);
		ClearProcessors();
		return true;
	}

	public ISceneInteractInputProcessor? GetProcessor(int ownerEntityId, ESceneInteractType interactType)
	{
		SceneInteractSessionKey key = new SceneInteractSessionKey(ownerEntityId, interactType);
		if (Processors.TryGetValue(key, out ISceneInteractInputProcessor value))
		{
			return value;
		}
		value = interactType switch
		{
			ESceneInteractType.FixedHook => (ISceneInteractInputProcessor)new FixedHookInputProcessor(ownerEntityId, ESceneInteractType.FixedHook), 
			ESceneInteractType.MechaFixedHook => new FixedHookInputProcessor(ownerEntityId, ESceneInteractType.MechaFixedHook), 
			ESceneInteractType.MechaBurrowHook => new FixedHookInputProcessor(ownerEntityId, ESceneInteractType.MechaBurrowHook), 
			ESceneInteractType.MechaPreInteractTransform => new MechaPreInteractTransformInputProcessor(ownerEntityId), 
			ESceneInteractType.MechaRangedCollect => new MechaRangedCollectInputProcessor(ownerEntityId), 
			_ => null, 
		};
		if (value != null)
		{
			Processors[key] = value;
		}
		return value;
	}

	public SInputCommand? HandlePress(ISceneInteractPoint point, SceneInteractInputContext inputContext, ESceneInteractType interactType)
	{
		int? num = inputContext.CurrentRoleHandle?.Id;
		if (num.HasValue)
		{
			return GetProcessor(num.Value, interactType)?.HandlePress(point, inputContext);
		}
		return null;
	}

	public IFixedHookService? GetOrCreateFixedHookService(int ownerEntityId, ESceneInteractType interactType)
	{
		if ((uint)(interactType - 10) > 1u)
		{
			return null;
		}
		return GetProcessor(ownerEntityId, interactType) as IFixedHookService;
	}

	public IFixedHookService? FindFixedHookService(int ownerEntityId, ESceneInteractType interactType)
	{
		if ((uint)(interactType - 10) > 1u)
		{
			return null;
		}
		return FindExistingProcessor<IFixedHookService>(ownerEntityId, interactType);
	}

	public IMechStuntService? FindStuntService()
	{
		return ((EntityComponent)this).Entity.GetComponent<MechaStuntSessionComponent>();
	}

	public T? FindService<T>(int ownerEntityId) where T : class
	{
		ESceneInteractType eSceneInteractType = ((typeof(T) == typeof(IMechaPreInteractTransformService)) ? ESceneInteractType.MechaPreInteractTransform : ((typeof(T) == typeof(IMechaRangedCollectService)) ? ESceneInteractType.MechaRangedCollect : ESceneInteractType.None));
		if (eSceneInteractType == ESceneInteractType.None || !Processors.TryGetValue(new SceneInteractSessionKey(ownerEntityId, eSceneInteractType), out ISceneInteractInputProcessor value))
		{
			return null;
		}
		return value as T;
	}

	private T? FindExistingProcessor<T>(int ownerEntityId, ESceneInteractType interactType) where T : class
	{
		if (!Processors.TryGetValue(new SceneInteractSessionKey(ownerEntityId, interactType), out ISceneInteractInputProcessor value))
		{
			return null;
		}
		return value as T;
	}

	public void OnPointRemoved(int pointId)
	{
		foreach (ISceneInteractInputProcessor value in Processors.Values)
		{
			value.OnPointRemoved(pointId);
		}
	}

	public void ClearOwner(int ownerEntityId)
	{
		SceneInteractSessionKey[] array = NoLinq.WhereToArray<SceneInteractSessionKey>((IEnumerable<SceneInteractSessionKey>)Processors.Keys, (Func<SceneInteractSessionKey, bool>)((SceneInteractSessionKey sceneInteractSessionKey) => sceneInteractSessionKey.OwnerEntityId == ownerEntityId));
		foreach (SceneInteractSessionKey key in array)
		{
			Processors[key].Clear();
			Processors.Remove(key);
		}
	}

	private void OnEntityRemoved(ERemoveEntityType _, EntityHandle handle)
	{
		ClearOwner(handle.Id);
	}

	private void ClearProcessors()
	{
		foreach (ISceneInteractInputProcessor value in Processors.Values)
		{
			value.Clear();
		}
		Processors.Clear();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		if (((SceneInteractSessionHostComponent)(object)componentTemplate).Processors != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Processors), "Processors"))
		{
			return false;
		}
		return true;
	}
}

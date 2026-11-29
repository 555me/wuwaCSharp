using System;
using AkiClient.Game.Aki.Character.Item;
using AkiClient.Game.Aki.CreatureTools;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Model;

[Model(0)]
public class SceneInteractionModel : ModelBase
{
	private bool IsInitBaseItemInfo;

	private readonly Stat StatGetEntityByActor = Stat.Create("SceneInteractionModel.GetEntityByActor", "", "");

	private static SceneInteractionModel? _Instance;

	public static SceneInteractionModel Instance => _Instance;

	public EntityHandle? GetEntityByBaseItem(AActor actor)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitBaseItemInfo)
		{
			IsInitBaseItemInfo = true;
			UKuroLevelPlayLibrary.RegisterBaseItemInfo(BP_BaseItem_C.StaticClass(), "EntityId");
		}
		int entityIdByBaseItem = UKuroLevelPlayLibrary.GetEntityIdByBaseItem(actor);
		return CreatureModel.Instance?.GetEntityById(entityIdByBaseItem);
	}

	public EntityHandle? GetEntityByActor(AActor actor, bool isAccurate = false)
	{
		AActor baseItemByActor = GetBaseItemByActor(actor, isAccurate);
		if (baseItemByActor == null)
		{
			return null;
		}
		return ActorUtils.GetEntityByActor(baseItemByActor);
	}

	public AActor? GetBaseItemByActor(AActor actor, bool isAccurate = false)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		AActor val = actor.GetOwner();
		if (val == null)
		{
			if (isAccurate)
			{
				return null;
			}
			val = GetEntityActorByChildActor(actor);
			if (val == null)
			{
				return null;
			}
		}
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, CharacterNameDefines.Instance.BP_BASEITEM))
		{
			return val;
		}
		if (isAccurate)
		{
			return null;
		}
		return GetEntityActorByChildActor(actor);
	}

	private AActor? GetEntityActorByChildActor(AActor childActor)
	{
		AActor val = childActor;
		while (val != null && !(val is IBPI_CreatureInterface_C))
		{
			val = val.GetAttachParentActor();
		}
		if (val == null)
		{
			return null;
		}
		IBPI_CreatureInterface_C iBPI_CreatureInterface_C = val as IBPI_CreatureInterface_C;
		Entity val2 = EntitySystem.Instance.Get(iBPI_CreatureInterface_C.GetEntityId());
		if (val2 == null || !((ObjectBase)val2).Valid)
		{
			return null;
		}
		return val;
	}

	public static SceneInteractionModel GetOrCreateInstance()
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
		_Instance = new SceneInteractionModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneInteractionModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

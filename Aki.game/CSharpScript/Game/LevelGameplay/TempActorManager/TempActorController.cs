using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.TempActorManager;

[Controller(0)]
public class TempActorController : ControllerBase
{
	private readonly Dictionary<int, AActor> Actors = new Dictionary<int, AActor>();

	private static TempActorController? _Instance;

	public static TempActorController Instance => _Instance;

	public bool Create(int playerId, TSubclassOf<AActor> actorClass, Nullable transform = null, AActor? owner = null)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (!GlobalData.IsPlayInEditor)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("playerId", playerId);
			buffer[1] = ("actorClass", actorClass.GetName());
			buffer[2] = ("transform", transform);
			instance.Error((ELogModule)86, (ELogAuthor)6, "[TempActor] not IsPlayInEditor", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Destroy(playerId);
		UWorld? world = GlobalData.World;
		TSubclassOf<AActor> val = actorClass;
		FTransformDouble val2 = transform ?? MathUtils.Instance.DefaultTransformDouble;
		AActor val3 = UKuroActorManager.D_SpawnActor((UObject)(object)world, val, ref val2, (ESpawnActorCollisionHandlingMethod)1, owner, (APawn)null, false);
		if (val3 == null || !((UnrealObject)val3).IsValid())
		{
			Log.Instance.Error((ELogModule)86, (ELogAuthor)6, "[TempActor] 创建临时Actor Failed", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Actors[playerId] = val3;
		return true;
	}

	public AActor? Get(int playerId)
	{
		return Actors.GetValueOrDefault(playerId);
	}

	public bool Destroy(int playerId)
	{
		if (Actors.TryGetValue(playerId, out AActor value))
		{
			value.K2_DestroyActor();
			Actors.Remove(playerId);
			return true;
		}
		return false;
	}

	public void DestroyAll()
	{
		foreach (AActor value in Actors.Values)
		{
			value.K2_DestroyActor();
		}
		Actors.Clear();
	}

	protected override bool OnLeaveLevel()
	{
		DestroyAll();
		return true;
	}

	protected override bool OnClear()
	{
		DestroyAll();
		return true;
	}

	public static TempActorController GetOrCreateInstance()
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
		_Instance = new TempActorController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TempActorController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

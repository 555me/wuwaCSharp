using System;
using System.Collections.Generic;
using UnrealEngine;

public class FormationDataModel : ModelBase
{
	private const int CACHE_ON_LAND_SIZE = 15;

	public readonly HashSet<int> PlayerAggroSet = new HashSet<int>();

	public Queue<Vector> OnLandPositionQueue = new Queue<Vector>(15);

	public ELockEnemyMode KeyboardLockEnemyMode;

	public ELockEnemyMode GamepadLockEnemyMode;

	private static FormationDataModel? _Instance;

	public static FormationDataModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		PlayerAggroSet.Clear();
		OnLandPositionQueue.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		OnLandPositionQueue.Clear();
		return true;
	}

	public void RefreshOnLandPosition()
	{
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			return;
		}
		CharacterUnifiedStateComponent component = ((Entity)worldEntity).GetComponent<CharacterUnifiedStateComponent>();
		ECharPositionState? eCharPositionState = component?.PositionState;
		ECharPositionSubState? eCharPositionSubState = component?.PositionSubState;
		if (eCharPositionState != ECharPositionState.Ground || eCharPositionSubState == ECharPositionSubState.WaterSurface || eCharPositionSubState == ECharPositionSubState.WalkOnAir)
		{
			return;
		}
		BaseActorComponent component2 = ((Entity)worldEntity).GetComponent<BaseActorComponent>();
		AActor val = component2?.Owner;
		if (val == null || val.bHidden)
		{
			return;
		}
		Vector actorLocationProxy = component2.ActorLocationProxy;
		if (actorLocationProxy != null)
		{
			Vector val2 = null;
			if (OnLandPositionQueue.Size >= 15)
			{
				val2 = OnLandPositionQueue.Pop();
			}
			if (val2 == null)
			{
				val2 = Vector.Create();
			}
			if (val2 != null)
			{
				val2.DeepCopy(actorLocationProxy);
			}
			OnLandPositionQueue.Push(val2);
		}
	}

	public Vector? GetLastPositionOnLand()
	{
		return OnLandPositionQueue.Front;
	}

	public static FormationDataModel GetOrCreateInstance()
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
		_Instance = new FormationDataModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FormationDataModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

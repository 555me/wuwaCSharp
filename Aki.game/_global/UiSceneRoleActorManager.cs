using System;
using System.Collections.Generic;
using UnrealEngine;

public class UiSceneRoleActorManager : Singleton
{
	private int CreateIndex;

	private readonly Dictionary<int, TsUiSceneRoleActor> UiSceneRoleActorMap = new Dictionary<int, TsUiSceneRoleActor>();

	private static UiSceneRoleActorManager? _instance;

	public static UiSceneRoleActorManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiSceneRoleActorManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public TsUiSceneRoleActor CreateUiSceneRoleActor(EUiModelUseWay useWay)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CreateIndex++;
		TsUiSceneRoleActor tsUiSceneRoleActor = ActorSystem.Instance.Spawn<TsUiSceneRoleActor>(TsUiSceneRoleActor.StaticClass(), new FTransformDouble(), (AActor)null);
		tsUiSceneRoleActor.Init(CreateIndex, useWay);
		UiSceneRoleActorMap[CreateIndex] = tsUiSceneRoleActor;
		return tsUiSceneRoleActor;
	}

	public bool DestroyUiSceneRoleActor(int index)
	{
		if (UiSceneRoleActorMap.TryGetValue(index, out TsUiSceneRoleActor value))
		{
			value.Destroy();
			return UiSceneRoleActorMap.Remove(index);
		}
		return true;
	}

	public void ClearAllUiSceneRoleActor()
	{
		foreach (TsUiSceneRoleActor value in UiSceneRoleActorMap.Values)
		{
			value.Destroy();
		}
		UiSceneRoleActorMap.Clear();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiSceneRoleActorManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiSceneRoleActorManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

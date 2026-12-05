using System;
using System.Collections.Generic;
using UnrealEngine;

public class UiSceneDangoActorManager : IStaticVariableResetter
{
	private static int CreateIndex;

	private static Dictionary<int, TsUiSceneDangoActor>? UiSceneDangoActorMap;

	static UiSceneDangoActorManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CreateIndex = 0;
		UiSceneDangoActorMap = new Dictionary<int, TsUiSceneDangoActor>();
	}

	public static void ResetStaticDefaultValue()
	{
		CreateIndex = 0;
		UiSceneDangoActorMap = null;
	}

	public static TsUiSceneDangoActor CreateUiSceneDangoActor(EUiModelUseWay useWay)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		CreateIndex++;
		TsUiSceneDangoActor tsUiSceneDangoActor = ActorSystem.Instance.Get<TsUiSceneDangoActor>(TsUiSceneDangoActor.StaticClass(), new FTransformDouble(), (AActor)null, true);
		tsUiSceneDangoActor.Init(CreateIndex, (int)useWay);
		UiSceneDangoActorMap.Add(CreateIndex, tsUiSceneDangoActor);
		return tsUiSceneDangoActor;
	}

	public static bool DestroyUiSceneDangoActor(int index)
	{
		if (UiSceneDangoActorMap.TryGetValue(index, out TsUiSceneDangoActor value))
		{
			value.Destroy();
			return UiSceneDangoActorMap.Remove(index);
		}
		return true;
	}

	public static void SetAllActorVisible(bool visible)
	{
		foreach (TsUiSceneDangoActor value in UiSceneDangoActorMap.Values)
		{
			value.Model.CheckGetComponent<UiModelDataComponent>()?.SetVisible(visible);
		}
	}

	public static void ClearAllUiSceneDangoActor()
	{
		foreach (TsUiSceneDangoActor value in UiSceneDangoActorMap.Values)
		{
			value.Destroy();
		}
		UiSceneDangoActorMap.Clear();
	}
}

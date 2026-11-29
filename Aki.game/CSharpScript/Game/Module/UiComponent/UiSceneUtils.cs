using System;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiComponent;

public class UiSceneUtils : IStaticVariableResetter
{
	private const string SceneFloorReflectionCVar = "r.Kuro.EnablePlanarReflection";

	private static float? SavedSceneFloorReflectionValue;

	private static float SceneFloorReflectionValue;

	static UiSceneUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		SavedSceneFloorReflectionValue = null;
		SceneFloorReflectionValue = 1f;
	}

	public static void ResetStaticDefaultValue()
	{
		SavedSceneFloorReflectionValue = null;
		SceneFloorReflectionValue = 1f;
	}

	public static void RecordSceneFloorReflection()
	{
		if (!SavedSceneFloorReflectionValue.HasValue)
		{
			SceneFloorReflectionValue = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.Kuro.EnablePlanarReflection");
			SavedSceneFloorReflectionValue = SceneFloorReflectionValue;
		}
	}

	public static void RestoreSceneFloorReflection()
	{
		if (SavedSceneFloorReflectionValue.HasValue)
		{
			float value = SavedSceneFloorReflectionValue.Value;
			SavedSceneFloorReflectionValue = null;
			if (UKismetSystemLibrary.GetConsoleVariableFloatValue("r.Kuro.EnablePlanarReflection") == SceneFloorReflectionValue)
			{
				UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float("r.Kuro.EnablePlanarReflection", value);
			}
		}
	}

	public static void SetSceneFloorReflection(bool isShow, bool isForce)
	{
		if (SavedSceneFloorReflectionValue.HasValue)
		{
			if (GameSettingsDeviceRender.Instance.IsQualcommGpu() && Info.Instance.IsPcPlatform())
			{
				isShow = false;
			}
			float consoleVariableFloatValue = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.Kuro.EnablePlanarReflection");
			if (consoleVariableFloatValue != SceneFloorReflectionValue)
			{
				SavedSceneFloorReflectionValue = consoleVariableFloatValue;
			}
			SceneFloorReflectionValue = (isShow ? 1f : 0f);
			if (consoleVariableFloatValue != SceneFloorReflectionValue || isForce)
			{
				UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float("r.Kuro.EnablePlanarReflection", SceneFloorReflectionValue);
			}
		}
	}
}

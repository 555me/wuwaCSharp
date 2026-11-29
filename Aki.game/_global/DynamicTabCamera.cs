using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;

public class DynamicTabCamera : IStaticVariableResetter
{
	private static UiCameraHandleData? CameraHandleData;

	private static Dictionary<string, Action>? CameraFinishedCallbackMap;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EUiViewName, Func<string, string>> TabCameraNameMap;

	static DynamicTabCamera()
	{
		TabCameraNameMap = new Dictionary<EUiViewName, Func<string, string>>
		{
			[EUiViewName.RoleRootView] = GetRoleUiCamera,
			[EUiViewName.RoleHandBookRootView] = GetRoleUiCamera
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CameraFinishedCallbackMap = new Dictionary<string, Action>();
	}

	public static void ResetStaticDefaultValue()
	{
		CameraHandleData = null;
		CameraFinishedCallbackMap = null;
	}

	private static string GetRoleUiCamera(string uiCameraSettingsName)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = RoleModel.Instance.GetCurSelectMainRoleInstance().GetRoleConfig();
		return uiCameraSettingsName + "_" + roleConfig.RoleBody;
	}

	public static UiCameraHandleData GetCameraHandleData()
	{
		return CameraHandleData;
	}

	public static void PlayTabUiCamera(EUiTabViewName tabViewName, string? uiCameraBlendName = null)
	{
	}

	public static void OnPlayCameraAnimationFinished(UiCameraDefine.IFinishData finishData)
	{
		string handleName = finishData.ToHandleData.GetHandleName();
		if (CameraFinishedCallbackMap.TryGetValue(handleName, out Action value))
		{
			value?.Invoke();
		}
	}

	public static string GetUiCameraHandleName(EUiTabViewName tabViewName)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab viewTab = DynamicTabConfig.Instance.GetViewTab(tabViewName);
		EUiViewName key = (EUiViewName)viewTab.ParentViewName;
		if (TabCameraNameMap.TryGetValue(key, out Func<string, string> value))
		{
			return value(viewTab.UiCameraSettingsName);
		}
		return viewTab.UiCameraSettingsName;
	}
}

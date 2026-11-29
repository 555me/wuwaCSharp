using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Module.Cursor;

[Controller(0)]
public class CursorController : UiControllerBase
{
	private static CursorController? _Instance;

	public static CursorController Instance => _Instance;

	public void CursorEnterExit(bool isEnter)
	{
		EnterCurrentCursor(isEnter);
	}

	private void EnterCurrentCursor(bool isEnter)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		if (characterController != null)
		{
			if (isEnter)
			{
				((APlayerController)characterController).CurrentMouseCursor = TEnumAsByte<EMouseCursor>.op_Implicit((EMouseCursor)16);
			}
			else
			{
				((APlayerController)characterController).CurrentMouseCursor = TEnumAsByte<EMouseCursor>.op_Implicit((EMouseCursor)1);
			}
		}
	}

	public void InitMouseByMousePos()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		FVector2D slateApplicationCursorPos = UKuroStaticLibrary.GetSlateApplicationCursorPos();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("viewPortMousePosition.X", slateApplicationCursorPos.X);
		buffer[1] = ("viewPortMousePosition.Y", slateApplicationCursorPos.Y);
		instance.Info((ELogModule)40, (ELogAuthor)28, "InitMouseByMousePos", (ReadOnlySpan<(string, object)>)buffer);
		if (slateApplicationCursorPos.X > 0f || slateApplicationCursorPos.Y > 0f)
		{
			Log.Instance.Info((ELogModule)40, (ELogAuthor)28, "Mouse在屏幕内", default(ReadOnlySpan<(string, object)>));
			UKuroStaticLibrary.DoGameViewPortMouseEnter(UKuroStaticLibrary.GetGameViewPort(), (int)slateApplicationCursorPos.X, (int)slateApplicationCursorPos.Y);
		}
	}

	public void SetWindowCursorStyle()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInKeyBoard())
		{
			string text = "";
			text = "Aki/Cursor";
			Nullable dynamicFName = FNameUtil.GetDynamicFName(text + "/CursorNor");
			Nullable dynamicFName2 = FNameUtil.GetDynamicFName(text + "/CursorHi");
			Nullable dynamicFName3 = FNameUtil.GetDynamicFName(text + "/CursorPre");
			FVector2D val = new FVector2D(0f, 0f);
			UWorld world = UObjectExtensions.GetWorld((UObject)(object)GlobalData.World);
			UWidgetBlueprintLibrary.SetHardwareCursor((UObject)(object)world, (EMouseCursor)1, dynamicFName.Value, val);
			UWidgetBlueprintLibrary.SetHardwareCursor((UObject)(object)world, (EMouseCursor)16, dynamicFName2.Value, val);
			UWidgetBlueprintLibrary.SetHardwareCursor((UObject)(object)world, (EMouseCursor)15, dynamicFName3.Value, val);
			string cursor = UBlueprintPathsLibrary.ProjectContentDir() + "/" + text + "/CursorNor.png";
			KuroSdkController.Instance.SetCursor(cursor);
		}
	}

	public static CursorController GetOrCreateInstance()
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
		_Instance = new CursorController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CursorController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

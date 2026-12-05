using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Launcher.Platform;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class CameraModel : ModelBase
{
	public const string MAIN_CAMERA = "MainCamera";

	public const float CAMER_DEFAULT_NEAR_CLIP = 10f;

	internal const int MIN_PHYSICAL_DENSITY_DPI = 160;

	internal const int DEFAULT_DPI = 180;

	private readonly Dictionary<string, CameraModelInstance> CameraModelInstanceMap = new Dictionary<string, CameraModelInstance>();

	private float GameScreenWidth;

	private float GameScreenHeight;

	private float PhysicalScreenWidth;

	private float PhysicalScreenHeight;

	private float PhysicalScreenWidthV2;

	private float PhysicalScreenHeightV2;

	private float DisplayScreenWidth;

	private float DisplayScreenHeight;

	private float PhysicalDensityDpi;

	private float RealPhysicalDensityDpi;

	public float MobileDensityYawScale;

	public float MobileDensityPitchScale;

	private static CameraModel? _Instance;

	public CameraModelInstance MainModel { get; private set; }

	public static CameraModel Instance => _Instance;

	public CameraModelInstance CreateSeparateCameraModel(string cameraName)
	{
		CameraModelInstance separateCameraModel = GetSeparateCameraModel(cameraName);
		if (separateCameraModel != null)
		{
			return separateCameraModel;
		}
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机][CameraModel]新建分屏相机", new ReadOnlySpan<(string, object)>(("cameraName", (object)cameraName)));
		CameraModelInstance cameraModelInstance = new CameraModelInstance(cameraName);
		CameraModelInstanceMap[cameraName] = cameraModelInstance;
		cameraModelInstance.Init();
		return cameraModelInstance;
	}

	public CameraModelInstance? GetSeparateCameraModel(string cameraName = "MainCamera")
	{
		if (cameraName == "MainCamera")
		{
			return MainModel;
		}
		return CameraModelInstanceMap.GetValueOrDefault(cameraName);
	}

	public bool HasSeparateCamera()
	{
		return CameraModelInstanceMap.Count > 0;
	}

	public CameraModelInstance? DetachSeparateCameraModel(string cameraName)
	{
		if (cameraName == "MainCamera")
		{
			return null;
		}
		CameraModelInstance separateCameraModel = GetSeparateCameraModel(cameraName);
		if (separateCameraModel == null)
		{
			return null;
		}
		CameraModelInstanceMap.Remove(cameraName);
		return separateCameraModel;
	}

	public void DestroySeparateCameraModel(string cameraName)
	{
		CameraModelInstance cameraModelInstance = DetachSeparateCameraModel(cameraName);
		if (cameraModelInstance != null)
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[分屏相机][CameraModel]销毁分屏相机", new ReadOnlySpan<(string, object)>(("cameraName", (object)cameraName)));
			cameraModelInstance.Clear();
		}
	}

	protected override bool OnInit()
	{
		UpdateCameraParam();
		MainModel = new CameraModelInstance("MainCamera");
		return MainModel.Init();
	}

	public void ModelIterator(Action<CameraModelInstance> action)
	{
		action(MainModel);
		foreach (var (_, obj) in new Dictionary<string, CameraModelInstance>(CameraModelInstanceMap))
		{
			action(obj);
		}
	}

	protected override bool OnClear()
	{
		ModelIterator((CameraModelInstance instance) =>
		{
			instance.Clear();
		});
		CameraModelInstanceMap.Clear();
		APlayerController? playerController = Global.PlayerController;
		if (playerController != null)
		{
			playerController.RemoveAdditionalPlayerCameraManagers();
		}
		return true;
	}

	private void UpdateCameraParam()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if (Info.Instance.IsMobilePlatform())
		{
			if (((int)Info.Instance.PlatformType == 2 && Platform.Instance.IsHuaWeiDevice()) || Platform.Instance.IsHonorDevice())
			{
				UpdateHuaWeiParam();
			}
			else
			{
				UpdateMobileParam();
			}
		}
		else if (CloudGameManager.Instance.IsCloudGame)
		{
			UpdateCloudGameParam();
		}
		else
		{
			MobileDensityYawScale = 1f / 180f;
			MobileDensityPitchScale = 1f / 180f;
		}
	}

	private void UpdateHuaWeiParam()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		FVector2D physicalScreenResolution = KuroScreen.GetPhysicalScreenResolution();
		float x = physicalScreenResolution.X;
		float y = physicalScreenResolution.Y;
		FVector2D physicalScreenResolutionV = KuroScreen.GetPhysicalScreenResolutionV2();
		float x2 = physicalScreenResolutionV.X;
		float y2 = physicalScreenResolutionV.Y;
		FVector2D displayScreenResolution = KuroScreen.GetDisplayScreenResolution();
		float x3 = displayScreenResolution.X;
		float y3 = displayScreenResolution.Y;
		FIntPoint defaultScreenResolution = GameSettingsDeviceRender.Instance.GetDefaultScreenResolution();
		int x4 = defaultScreenResolution.X;
		int y4 = defaultScreenResolution.Y;
		PhysicalScreenWidth = Math.Max(x, y);
		PhysicalScreenHeight = Math.Min(x, y);
		PhysicalScreenWidthV2 = Math.Max(x2, y2);
		PhysicalScreenHeightV2 = Math.Min(x2, y2);
		DisplayScreenWidth = Math.Max(x3, y3);
		DisplayScreenHeight = Math.Min(x3, y3);
		GameScreenWidth = Math.Max(x4, y4);
		GameScreenHeight = Math.Min(x4, y4);
		PhysicalDensityDpi = Math.Max((float)KuroScreen.GetPhysicalScreenDensityDPI(), 160f);
		RealPhysicalDensityDpi = PhysicalScreenWidth / DisplayScreenWidth * PhysicalDensityDpi;
		if (MathUtils.Instance.IsNearlyEqual((double)PhysicalScreenWidthV2, 0.0, (double?)null) || MathUtils.Instance.IsNearlyEqual((double)PhysicalScreenHeightV2, 0.0, (double?)null))
		{
			PhysicalScreenWidthV2 = GameScreenWidth;
			PhysicalScreenHeightV2 = GameScreenHeight;
		}
		MobileDensityYawScale = PhysicalScreenWidthV2 / (GameScreenWidth * RealPhysicalDensityDpi);
		MobileDensityPitchScale = PhysicalScreenHeightV2 / (GameScreenHeight * RealPhysicalDensityDpi);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray12<(string, object)> buffer = default;
		buffer[0] = ("GameScreenWidth", GameScreenWidth);
		buffer[1] = ("GameScreenHeight", GameScreenHeight);
		buffer[2] = ("PhysicalScreenWidth", PhysicalScreenWidth);
		buffer[3] = ("PhysicalScreenHeight", PhysicalScreenHeight);
		buffer[4] = ("PhysicalScreenWidthV2", PhysicalScreenWidthV2);
		buffer[5] = ("PhysicalScreenHeightV2", PhysicalScreenHeightV2);
		buffer[6] = ("DisplayScreenWidth", DisplayScreenWidth);
		buffer[7] = ("DisplayScreenHeight", DisplayScreenHeight);
		buffer[8] = ("PhysicalDensityDpi", PhysicalDensityDpi);
		buffer[9] = ("RealPhysicalDensityDpi", RealPhysicalDensityDpi);
		buffer[10] = ("MobileDensityYawScale", MobileDensityYawScale);
		buffer[11] = ("MobileDensityPitchScale", MobileDensityPitchScale);
		instance.Info((ELogModule)28, (ELogAuthor)58, "CameraModel HuaWeiParam", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void UpdateMobileParam()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		FVector2D physicalScreenResolution = KuroScreen.GetPhysicalScreenResolution();
		float x = physicalScreenResolution.X;
		float y = physicalScreenResolution.Y;
		FIntPoint defaultScreenResolution = GameSettingsDeviceRender.Instance.GetDefaultScreenResolution();
		int x2 = defaultScreenResolution.X;
		int y2 = defaultScreenResolution.Y;
		GameScreenWidth = Math.Max(x2, y2);
		GameScreenHeight = Math.Min(x2, y2);
		PhysicalScreenWidth = Math.Max(x, y);
		PhysicalScreenHeight = Math.Min(x, y);
		if ((int)Info.Instance.PlatformType == 1)
		{
			PhysicalDensityDpi = Math.Max((float)KuroScreen.ComputePhysicalScreenDensity(), 160f);
		}
		else
		{
			PhysicalDensityDpi = Math.Max((float)KuroScreen.GetPhysicalScreenDensityDPI(), 160f);
		}
		if (MathUtils.Instance.IsNearlyEqual((double)PhysicalScreenWidth, 0.0, (double?)null) || MathUtils.Instance.IsNearlyEqual((double)PhysicalScreenHeight, 0.0, (double?)null))
		{
			PhysicalScreenWidth = GameScreenWidth;
			PhysicalScreenHeight = GameScreenHeight;
		}
		MobileDensityYawScale = PhysicalScreenWidth / (GameScreenWidth * PhysicalDensityDpi);
		MobileDensityPitchScale = PhysicalScreenHeight / (GameScreenHeight * PhysicalDensityDpi);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("GameScreenWidth", GameScreenWidth);
		buffer[1] = ("GameScreenHeight", GameScreenHeight);
		buffer[2] = ("PhysicalScreenWidth", PhysicalScreenWidth);
		buffer[3] = ("PhysicalScreenHeight", PhysicalScreenHeight);
		buffer[4] = ("PhysicalDensityDpi", PhysicalDensityDpi);
		buffer[5] = ("MobileDensityYawScale", MobileDensityYawScale);
		buffer[6] = ("MobileDensityPitchScale", MobileDensityPitchScale);
		instance.Info((ELogModule)28, (ELogAuthor)58, "CameraModel MobileParam", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void UpdateCloudGameParam()
	{
		int deviceScreenWidth = CloudGameManager.Instance.DeviceScreenWidth;
		int deviceScreenHeight = CloudGameManager.Instance.DeviceScreenHeight;
		PhysicalDensityDpi = CloudGameManager.Instance.CloudGameDpi;
		int screenWidth = CloudGameManager.Instance.ScreenWidth;
		int screenHeight = CloudGameManager.Instance.ScreenHeight;
		GameScreenWidth = Math.Max(screenWidth, screenHeight);
		GameScreenHeight = Math.Min(screenWidth, screenHeight);
		PhysicalScreenWidth = Math.Max(deviceScreenWidth, deviceScreenHeight);
		PhysicalScreenHeight = Math.Min(deviceScreenWidth, deviceScreenHeight);
		if (MathUtils.Instance.IsNearlyEqual((double)PhysicalScreenWidth, 0.0, (double?)null) || MathUtils.Instance.IsNearlyEqual((double)PhysicalScreenHeight, 0.0, (double?)null))
		{
			PhysicalScreenWidth = GameScreenWidth;
			PhysicalScreenHeight = GameScreenHeight;
		}
		MobileDensityYawScale = PhysicalScreenWidth / (GameScreenWidth * PhysicalDensityDpi);
		MobileDensityPitchScale = PhysicalScreenHeight / (GameScreenHeight * PhysicalDensityDpi);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("GameScreenWidth", GameScreenWidth);
		buffer[1] = ("GameScreenHeight", GameScreenHeight);
		buffer[2] = ("PhysicalScreenWidth", PhysicalScreenWidth);
		buffer[3] = ("PhysicalScreenHeight", PhysicalScreenHeight);
		buffer[4] = ("PhysicalDensityDpi", PhysicalDensityDpi);
		buffer[5] = ("MobileDensityYawScale", MobileDensityYawScale);
		buffer[6] = ("MobileDensityPitchScale", MobileDensityPitchScale);
		instance.Info((ELogModule)28, (ELogAuthor)58, "CameraModel CloudGameParam", (ReadOnlySpan<(string, object)>)buffer);
	}

	public static CameraModel GetOrCreateInstance()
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
		_Instance = new CameraModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CameraModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.SignalDeviceControl;

public class SignalDeviceController : UiControllerBase
{
	private Action? FinishCallback;

	private static SignalDeviceController? _Instance;

	public static SignalDeviceController Instance => _Instance;

	public void OpenGameplay(List<IColorPiece> config, Action finishCallback)
	{
		SignalDeviceModel.Instance.InitData(config);
		SignalDeviceModel.Instance.ViewType = EViewType.Normal;
		UiManager.Instance.OpenView(EUiViewName.SignalDeviceView, config);
		FinishCallback = finishCallback;
	}

	public void OpenGameplayChasingMoon(List<IColorPiece> config, Action finishCallback)
	{
		SignalDeviceModel.Instance.InitData(config);
		SignalDeviceModel.Instance.ViewType = EViewType.ChasingMoon;
		UiManager.Instance.OpenView(EUiViewName.SignalDeviceChasingMoonView, config);
		FinishCallback = finishCallback;
	}

	public void OnDotPressed(int index, EPieceColorType color)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!SignalDeviceModel.Instance.IsGridFinished(index))
		{
			SignalDeviceModel.Instance.LinkingStart(index, color);
		}
	}

	public void OnHovering(int index)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if ((int)SignalDeviceModel.Instance.CurrentColor != 0)
		{
			SignalDeviceModel.Instance.Linking(index);
		}
	}

	public void CheckLinking(int index)
	{
		SignalDeviceModel.Instance.CheckLinking(index);
	}

	public void ResetAll()
	{
		SignalDeviceModel.Instance.ResetData();
	}

	public void CallFinishCallback()
	{
		if (FinishCallback != null)
		{
			FinishCallback();
		}
		if (SignalDeviceModel.Instance.ViewType == EViewType.ChasingMoon)
		{
			UiManager.Instance.CloseView(EUiViewName.SignalDeviceChasingMoonView);
		}
		else
		{
			UiManager.Instance.CloseView(EUiViewName.SignalDeviceView);
		}
	}

	public static SignalDeviceController GetOrCreateInstance()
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
		_Instance = new SignalDeviceController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SignalDeviceController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

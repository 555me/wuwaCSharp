using System;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.Cipher;

[Controller(0)]
public class CipherController : UiControllerBase
{
	private static CipherController? _Instance;

	public static CipherController Instance => _Instance;

	public void OpenCipherView(string inId)
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.CipherView))
		{
			CipherModel.Instance.InitCipherConfig(inId);
			UiManager.Instance.OpenView(EUiViewName.CipherView);
		}
	}

	public void RequestCipherComplete()
	{
		UiGamePlayRequest val = UiGamePlayRequest.Create();
		val.GamePlayKey = CipherModel.Instance.GetCipherConfigId();
		val.Type = (UiGamePlayType)0;
		Net.Instance.Call((ERequestMessageId)24744, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	public static CipherController GetOrCreateInstance()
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
		_Instance = new CipherController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CipherController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

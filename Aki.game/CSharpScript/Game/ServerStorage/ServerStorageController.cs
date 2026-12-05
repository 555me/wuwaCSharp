using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

namespace CSharpScript.Game.ServerStorage;

[Controller(0)]
public class ServerStorageController : ControllerBase
{
	private static ServerStorageController? _Instance;

	public static ServerStorageController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)17245, (Action<IMessage, CallbackStatus>)OnStorageInfoInitNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17245);
		return true;
	}

	private void OnStorageInfoInitNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		StorageInfoNotify val = (StorageInfoNotify)msg;
		if (val != null)
		{
			ServerStorageModel.Instance.InitStorageInfo(val.Infos);
			EventSystem.Instance.Emit(EEventName.OnServerStorageInfoInited);
		}
	}

	public void SendStorageInfoUpdateRequest(StorageInfoUpdateRequest request, Action<bool> onResult)
	{
		Net.Instance.Call((ERequestMessageId)22023, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			StorageInfoUpdateResponse val = (StorageInfoUpdateResponse)msg;
			if (val == null)
			{
				onResult?.Invoke(obj: false);
			}
			else if ((int)val.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 24640);
				onResult?.Invoke(obj: false);
			}
			else
			{
				onResult?.Invoke(obj: true);
			}
		}), 0);
	}

	public static ServerStorageController GetOrCreateInstance()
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
		_Instance = new ServerStorageController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ServerStorageController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

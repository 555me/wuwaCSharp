using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf;

[Controller(0)]
public class PerformController : ControllerBase
{
	private static PerformController? _Instance;

	public static PerformController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)24799, (Action<IMessage, CallbackStatus>)OnCharacterLookAtNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24799);
		return true;
	}

	private void OnCharacterLookAtNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (CharacterLookAtInfo characterLookAtInfo in ((CharacterLookAtNotify)msg).CharacterLookAtInfos)
		{
			PerformModel.Instance.SetSightTarget(characterLookAtInfo);
		}
	}

	public void RecoverTreeInfo(IList<CharacterLookAtInfo> data)
	{
		foreach (CharacterLookAtInfo datum in data)
		{
			PerformModel.Instance.SetSightTarget(datum);
		}
	}

	protected override bool OnLeaveLevel()
	{
		PerformActionPool.Clear();
		return true;
	}

	public static PerformController GetOrCreateInstance()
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
		_Instance = new PerformController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PerformController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

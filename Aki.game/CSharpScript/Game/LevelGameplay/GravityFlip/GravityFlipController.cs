using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.GravityFlip;

[Controller(0)]
public class GravityFlipController : UiControllerBase
{
	private Action<int>? TeleportCompleteCallback;

	private static GravityFlipController? _Instance;

	public static GravityFlipController Instance => _Instance;

	public void OnChangeGravityDirection(EGravityDirection offsetAngle)
	{
		GravityFlipModel.Instance.GravityFlipComp?.UpdatePrefabState();
	}

	public void ListenTeleportCompleteEvent(Action<int>? callback)
	{
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		TeleportCompleteCallback = callback;
	}

	private void OnTeleportComplete(TeleportContext? context = null)
	{
		EventSystem.Instance.Remove(EEventName.TeleportComplete, (Delegate)new _003C_003Ef__AnonymousDelegate11<TeleportContext>(OnTeleportComplete));
		TeleportCompleteCallback?.Invoke(3);
	}

	public void CancelWaitTeleport()
	{
		if (EventSystem.Instance.Has(EEventName.TeleportComplete, new _003C_003Ef__AnonymousDelegate11<TeleportContext>(OnTeleportComplete)))
		{
			EventSystem.Instance.Remove(EEventName.TeleportComplete, (Delegate)new _003C_003Ef__AnonymousDelegate11<TeleportContext>(OnTeleportComplete));
		}
		TeleportCompleteCallback?.Invoke(3);
	}

	public static GravityFlipController GetOrCreateInstance()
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
		_Instance = new GravityFlipController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GravityFlipController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

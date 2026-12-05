using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Interaction;

public class InteractionController : UiControllerBase
{
	private static InteractionController? _Instance;

	public static InteractionController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.LocalStorageInitPlayerId, (Action)OnLocalStorageInitPlayerId);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.LocalStorageInitPlayerId, (Action)OnLocalStorageInitPlayerId);
	}

	private void OnLocalStorageInitPlayerId()
	{
		InteractionModel instance = InteractionModel.Instance;
		instance.LoadInteractGuideData();
		instance.LoadAutoInteractionGuideAppearCount();
	}

	public static InteractionController GetOrCreateInstance()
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
		_Instance = new InteractionController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InteractionController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

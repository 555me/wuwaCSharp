using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

[Controller(0)]
public class CreateCharacterController : UiControllerBase
{
	private static CreateCharacterController? _Instance;

	public static CreateCharacterController Instance => _Instance;

	public static void TriggerInputName()
	{
		EventSystem.Instance.Emit(EEventName.CreateRoleShowInputName);
	}

	public static void AddBurstEyeRenderingMaterial(bool isBoy)
	{
		int roleId = CreateCharacterConfig.Instance.GetInitialRoles()[isBoy ? 1 : 0];
		string effectId = (isBoy ? "RoleMaleBurstEyeMaterialController" : "RoleFemaleBurstEyeMaterialController");
		int burstEyeMaterialId = UiLoginSceneManager.Instance.SetRoleRenderingMaterial(roleId, effectId);
		UiLoginSceneManager.Instance.SetBurstEyeMaterialId(burstEyeMaterialId);
	}

	public static void RemoveBurstEyeRenderingMaterial(bool isBoy)
	{
		int roleId = CreateCharacterConfig.Instance.GetInitialRoles()[isBoy ? 1 : 0];
		int burstEyeMaterialId = UiLoginSceneManager.Instance.GetBurstEyeMaterialId();
		UiLoginSceneManager.Instance.RemoveRoleRenderingMaterial(roleId, burstEyeMaterialId);
	}

	public static CreateCharacterController GetOrCreateInstance()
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
		_Instance = new CreateCharacterController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CreateCharacterController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

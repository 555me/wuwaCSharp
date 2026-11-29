using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.JoinTeam;

[Model(0)]
public class JoinTeamModel : ModelBase
{
	private int? RoleDescriptionId;

	private static JoinTeamModel? _Instance;

	public static JoinTeamModel Instance => _Instance;

	public void SetRoleDescriptionId(int? roleDescriptionId)
	{
		RoleDescriptionId = roleDescriptionId;
		EventSystem.Instance.Emit(EEventName.OnRefreshJoinTeamRole);
	}

	public int? GetRoleDescriptionId()
	{
		return RoleDescriptionId;
	}

	public static JoinTeamModel GetOrCreateInstance()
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
		_Instance = new JoinTeamModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static JoinTeamModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

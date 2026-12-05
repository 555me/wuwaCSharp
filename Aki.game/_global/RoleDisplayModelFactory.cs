using System;

public class RoleDisplayModelFactory : IStaticVariableResetter
{
	private static RoleDisplayModelFactory? InstanceInternal;

	public static RoleDisplayModelFactory Instance
	{
		get
		{
			if (InstanceInternal == null)
			{
				InstanceInternal = new RoleDisplayModelFactory();
			}
			return InstanceInternal;
		}
	}

	static RoleDisplayModelFactory()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		InstanceInternal = null;
	}

	public static void ResetStaticDefaultValue()
	{
		InstanceInternal = null;
	}

	public RoleDisplayModelBase BuildRoleDisplayModel(int roleId, bool forceRuntime = false)
	{
		if (RoleDevUtils.GetRoleTypeTagByRoleId(roleId) == ERoleTypeTag.Forecast)
		{
			ForecastRoleDisplayModel forecastRoleDisplayModel = new ForecastRoleDisplayModel();
			forecastRoleDisplayModel.InitByRoleId(roleId);
			return forecastRoleDisplayModel;
		}
		RuntimeRoleDisplayModel runtimeRoleDisplayModel = new RuntimeRoleDisplayModel();
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById != null)
		{
			runtimeRoleDisplayModel.InitByRoleData(roleDataById);
		}
		else
		{
			runtimeRoleDisplayModel.InitByRoleId(roleId);
		}
		return runtimeRoleDisplayModel;
	}
}

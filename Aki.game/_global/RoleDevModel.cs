using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using Google.Protobuf.Collections;

[Model(0)]
public class RoleDevModel : ModelBase
{
	private readonly List<RoleDisplayModelBase> HotRoleDataListInternal;

	private int DevTargetRoleIdInternal;

	private string VersionInternal = string.Empty;

	private static RoleDevModel? _Instance;

	public string Version
	{
		get
		{
			return VersionInternal;
		}
		set
		{
			VersionInternal = value;
		}
	}

	public int DevTargetRoleId => DevTargetRoleIdInternal;

	public bool IsConfigDataInitialized => (RoleDevConfig.Instance.GetAllRoleDevProsListConfig() ?? Array.Empty<IRoleDevProsConfig>()).Count > 0;

	public List<RoleDisplayModelBase> HotRoleDataList => HotRoleDataListInternal;

	public static RoleDevModel Instance => _Instance;

	public RoleDevModel()
	{
		HotRoleDataListInternal = new List<RoleDisplayModelBase>();
	}

	public void UpdateRoleDevConfig(RoleDevelopConfigs configs)
	{
		RepeatedField<RoleDevPropsConfig> devPropsList = configs.DevPropsList;
		if (devPropsList != null && devPropsList.Count > 0)
		{
			RoleDevConfig.Instance.UpdateDevProsListConfig(devPropsList);
		}
		if (configs.DevTargetRole > 0)
		{
			DevTargetRoleIdInternal = configs.DevTargetRole;
		}
		RepeatedField<RoleDevPropsProjectConfig> devPropsProjectList = configs.DevPropsProjectList;
		if (devPropsProjectList != null && devPropsProjectList.Count > 0)
		{
			RoleDevConfig.Instance.UpdateDevPropsProjectConfig(devPropsProjectList);
		}
		if (!string.IsNullOrEmpty(configs.Version))
		{
			Version = configs.Version;
		}
	}

	public void UpdateDevTargetRoleId(int roleId)
	{
		DevTargetRoleIdInternal = roleId;
	}

	public IRoleDevProsConfig? GetRoleDevPropsConfig(int configId)
	{
		foreach (IRoleDevProsConfig item in RoleDevConfig.Instance.GetAllRoleDevProsListConfig() ?? Array.Empty<IRoleDevProsConfig>())
		{
			if (item.Id == configId)
			{
				return item;
			}
		}
		return null;
	}

	public static RoleDevModel GetOrCreateInstance()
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
		_Instance = new RoleDevModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleDevModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.VehicleSystem.Data;
using CSharpScript.Game.Common;

namespace Aki.Game.Module.VehicleSystem;

[Model(0)]
public class VehicleSystemModel : ModelBase
{
	private static VehicleSystemModel? _Instance;

	public int LastAccessedVehicleFunctionId
	{
		get
		{
			int num = LocalStorage.GetPlayer(ELocalStoragePlayerKey.LastAccessedVehicleFunctionId, 0);
			if (!IsOpen(num))
			{
				num = GetDefaultVehicleFunctionId();
			}
			return num;
		}
		set
		{
			if (IsOpen(value))
			{
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.LastAccessedVehicleFunctionId, value);
			}
		}
	}

	public static VehicleSystemModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public bool IsVehicleFunction(int functionId)
	{
		return VehicleSystemConfig.Instance.GetVehicleEntryConfig(functionId).HasValue;
	}

	public bool IsVehicleRelevantFunction(EFunctionType functionType)
	{
		if (functionType != EFunctionType.Vehicle)
		{
			return IsVehicleFunction((int)functionType);
		}
		return true;
	}

	public bool IsOpen(int functionId)
	{
		if (IsVehicleFunction(functionId))
		{
			return FunctionModel.Instance.IsOpen(functionId);
		}
		return false;
	}

	public (VehicleSystemDisplayData?, List<VehicleSystemDisplayData>) GetVehicleSystemDisplayDataList(int selectedFunctionId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		VehicleSystemDisplayData item = null;
		List<VehicleSystemDisplayData> list = new List<VehicleSystemDisplayData>();
		IReadOnlyList<VehicleEntry> vehicleEntryConfigList = VehicleSystemConfig.Instance.GetVehicleEntryConfigList();
		if (vehicleEntryConfigList != null)
		{
			foreach (VehicleEntry item2 in vehicleEntryConfigList)
			{
				VehicleEntry current = item2;
				FunctionCondition value;
				if (current.FunctionId == selectedFunctionId)
				{
					VehicleSystemDisplayData vehicleSystemDisplayData = new VehicleSystemDisplayData
					{
						FunctionId = selectedFunctionId
					};
					value = FunctionConfig.Instance.GetFunctionCondition(current.FunctionId).Value;
					vehicleSystemDisplayData.TitleTextId = value.Title;
					vehicleSystemDisplayData.AccessPath = current.AccessPath;
					vehicleSystemDisplayData.IconPath = current.IconTexturePath;
					vehicleSystemDisplayData.CardBasePath = current.CardBaseTexturePath;
					vehicleSystemDisplayData.CardGhostPath = current.CardGhostTexturePath;
					vehicleSystemDisplayData.BackgroundWireframePath = current.BackgroundWireframeTexturePath;
					item = vehicleSystemDisplayData;
				}
				else
				{
					VehicleSystemDisplayData vehicleSystemDisplayData2 = new VehicleSystemDisplayData
					{
						FunctionId = current.FunctionId
					};
					value = FunctionConfig.Instance.GetFunctionCondition(current.FunctionId).Value;
					vehicleSystemDisplayData2.TitleTextId = value.Title;
					vehicleSystemDisplayData2.AccessPath = current.AccessPath;
					vehicleSystemDisplayData2.IconPath = current.IconTexturePath;
					vehicleSystemDisplayData2.CardBasePath = current.CardBaseTexturePath;
					vehicleSystemDisplayData2.CardGhostPath = current.CardGhostTexturePath;
					vehicleSystemDisplayData2.BackgroundWireframePath = current.BackgroundWireframeTexturePath;
					list.Add(vehicleSystemDisplayData2);
				}
			}
			list.Sort(VehicleSystemDisplayData.Comparison);
		}
		return (item, list);
	}

	private static int GetDefaultVehicleFunctionId()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		IReadOnlyList<VehicleEntry> vehicleEntryConfigList = VehicleSystemConfig.Instance.GetVehicleEntryConfigList();
		if (vehicleEntryConfigList != null)
		{
			foreach (VehicleEntry item in vehicleEntryConfigList)
			{
				VehicleEntry current = item;
				if (FunctionModel.Instance.IsOpen(current.FunctionId) && num < current.FunctionId)
				{
					num = current.FunctionId;
				}
			}
		}
		return num;
	}

	public bool HasVehicleRedDot(int functionId)
	{
		if (!IsOpen(functionId))
		{
			return false;
		}
		return (EFunctionType)functionId switch
		{
			EFunctionType.MechaDevelop => MechaSystemModel.Instance.HasEquippedMechaDevelopRedDot(), 
			EFunctionType.MotorDevelop => MotorcycleDevelopModel.Instance.HasMotorcycleDevelopRedDot(), 
			_ => false, 
		};
	}

	public bool HasAnyVehicleRedDot()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (FunctionModel.Instance.IsOpen(EFunctionType.Vehicle))
		{
			IReadOnlyList<VehicleEntry> vehicleEntryConfigList = VehicleSystemConfig.Instance.GetVehicleEntryConfigList();
			if (vehicleEntryConfigList != null)
			{
				foreach (VehicleEntry item in vehicleEntryConfigList)
				{
					VehicleEntry current = item;
					if (HasVehicleRedDot(current.FunctionId))
					{
						return true;
					}
				}
				return false;
			}
		}
		return false;
	}

	public bool HasOtherVehicleRedDot(int currentFunctionId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<VehicleEntry> vehicleEntryConfigList = VehicleSystemConfig.Instance.GetVehicleEntryConfigList();
		if (vehicleEntryConfigList == null)
		{
			return false;
		}
		foreach (VehicleEntry item in vehicleEntryConfigList)
		{
			VehicleEntry current = item;
			if (current.FunctionId != currentFunctionId && HasVehicleRedDot(current.FunctionId))
			{
				return true;
			}
		}
		return false;
	}

	public static VehicleSystemModel GetOrCreateInstance()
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
		_Instance = new VehicleSystemModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VehicleSystemModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

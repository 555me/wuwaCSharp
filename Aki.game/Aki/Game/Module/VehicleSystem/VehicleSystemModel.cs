using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.VehicleSystem.Data;
using CSharpScript.Game.Common;

namespace Aki.Game.Module.VehicleSystem;

[Model(0)]
public class VehicleSystemModel : ModelBase
{
	private readonly Dictionary<int, VehicleEntry> VehicleEntryConfigMap = new Dictionary<int, VehicleEntry>();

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
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<VehicleEntry> vehicleEntryConfigList = VehicleSystemConfig.Instance.GetVehicleEntryConfigList();
		if (vehicleEntryConfigList != null)
		{
			foreach (VehicleEntry item in vehicleEntryConfigList)
			{
				VehicleEntry current = item;
				VehicleEntryConfigMap[current.FunctionId] = current;
			}
		}
		return true;
	}

	protected override bool OnClear()
	{
		VehicleEntryConfigMap.Clear();
		return true;
	}

	public Nullable GetVehicleEntryConfig(int functionId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!VehicleEntryConfigMap.TryGetValue(functionId, out var value))
		{
			return null;
		}
		return value;
	}

	public bool IsVehicleFunction(int functionId)
	{
		return VehicleEntryConfigMap.ContainsKey(functionId);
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
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		VehicleSystemDisplayData item = null;
		List<VehicleSystemDisplayData> list = new List<VehicleSystemDisplayData>();
		foreach (VehicleEntry value2 in VehicleEntryConfigMap.Values)
		{
			VehicleEntry current = value2;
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
		return (item, list);
	}

	private int GetDefaultVehicleFunctionId()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (VehicleEntry value in VehicleEntryConfigMap.Values)
		{
			VehicleEntry current = value;
			if (FunctionModel.Instance.IsOpen(current.FunctionId) && num < current.FunctionId)
			{
				num = current.FunctionId;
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
		if (!FunctionModel.Instance.IsOpen(EFunctionType.Vehicle) || VehicleEntryConfigMap.Count == 0)
		{
			return false;
		}
		foreach (int key in VehicleEntryConfigMap.Keys)
		{
			if (HasVehicleRedDot(key))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasOtherVehicleRedDot(int currentFunctionId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (VehicleEntryConfigMap.Count == 0)
		{
			return false;
		}
		foreach (VehicleEntry value in VehicleEntryConfigMap.Values)
		{
			VehicleEntry current = value;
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

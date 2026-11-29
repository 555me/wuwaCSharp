using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraDebugTool
{
	private const string UiCameraSettingTablePath = "/Game/Aki/Data/UiCameraAnimation/DT_UiCameraSetting.DT_UiCameraSetting";

	private UCompositeDataTable? UiCameraSettingTable;

	private bool DtSyncEnabled;

	private bool ArmLengthSyncEnabled;

	private readonly Dictionary<string, string> DebugCameraProps = new Dictionary<string, string>();

	public void Initialize()
	{
		UiCameraSettingTable = ResourceSystem.Instance.GetLoadedAsset<UCompositeDataTable>("/Game/Aki/Data/UiCameraAnimation/DT_UiCameraSetting.DT_UiCameraSetting");
	}

	public bool GetDtSyncEnabled()
	{
		return DtSyncEnabled;
	}

	public void StartDtSync()
	{
		if (DtSyncEnabled)
		{
			return;
		}
		if (UiCameraSettingTable == null)
		{
			UiCameraSettingTable = ResourceSystem.Instance.GetLoadedAsset<UCompositeDataTable>("/Game/Aki/Data/UiCameraAnimation/DT_UiCameraSetting.DT_UiCameraSetting");
		}
		UCompositeDataTable? uiCameraSettingTable = UiCameraSettingTable;
		TArray<UDataTable> val = ((uiCameraSettingTable != null) ? uiCameraSettingTable.ParentTables : null);
		if (val != null)
		{
			FOnDataTableChanged val2 = DelegateUtils.ToManualReleaseDelegate<FOnDataTableChanged>((Delegate)new Action(OnDataTableChanged));
			for (int i = 0; i < val.Num(); i++)
			{
				UKuroDataTableFunctionLibrary.AddOnDataTableChangedDelegate(val.Get(i), (UObject)(object)GlobalData.World, ref val2);
			}
			DtSyncEnabled = true;
		}
	}

	public void EndDtSync()
	{
		if (!DtSyncEnabled)
		{
			return;
		}
		UCompositeDataTable? uiCameraSettingTable = UiCameraSettingTable;
		TArray<UDataTable> val = ((uiCameraSettingTable != null) ? uiCameraSettingTable.ParentTables : null);
		if (val != null)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				UKuroDataTableFunctionLibrary.RemoveOnDataTableChangedDelegate(val.Get(i), (UObject)(object)GlobalData.World);
			}
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnDataTableChanged));
		DtSyncEnabled = false;
	}

	public void UpdateDebugCameraProps()
	{
		UiCameraHandleData lastHandleData = UiCameraModel.Instance.GetLastHandleData();
		DebugCameraProps["CurrentHandleName"] = lastHandleData?.GetHandleName() ?? string.Empty;
		DebugCameraProps["DtSync"] = (DtSyncEnabled ? "true" : "false");
		DebugCameraProps["ArmLengthSync"] = (ArmLengthSyncEnabled ? "true" : "false");
	}

	public IReadOnlyDictionary<string, string> GetDebugCameraProps()
	{
		return DebugCameraProps;
	}

	public bool GetArmLengthSyncEnabled()
	{
		return ArmLengthSyncEnabled;
	}

	public void StartArmLengthSync()
	{
		ArmLengthSyncEnabled = true;
	}

	public void EndArmLengthSync()
	{
		ArmLengthSyncEnabled = false;
	}

	public void ArmLengthSync(float armLength)
	{
		UiCameraModel.Instance.GetOrCreateCamera().GetComponent<UiCameraLogicComponent>().SetArmLength(armLength);
	}

	private void OnDataTableChanged()
	{
		UiCameraModel.Instance.ReactivateCameraHandle();
	}
}

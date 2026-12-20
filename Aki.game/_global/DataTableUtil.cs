using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Typing;
using UnrealEngine;
using UnrealEngine.Interface;

public class DataTableUtil : IStaticVariableResetter
{
	public static readonly IReadOnlyDictionary<EDataTable, string> dataTablePaths;

	private static Dictionary<EDataTable, UDataTable>? _dataTableCacheMap;

	private static Dictionary<EDataTable, UDataTable> DataTableCacheMap => _dataTableCacheMap;

	static DataTableUtil()
	{
		dataTablePaths = new Dictionary<EDataTable, string>
		{
			[EDataTable.ModelConfig] = "/Game/Aki/Data/Entity/CDT_ModelConfig.CDT_ModelConfig",
			[EDataTable.EntityProperty] = "/Game/Aki/Data/Fight/DT_EntityProperty.DT_EntityProperty",
			[EDataTable.AiWeaponSocket] = "/Game/Aki/Character/Monster/Common/Data/DT_AiWeaponSocket.DT_AiWeaponSocket",
			[EDataTable.RoleQualityInfo] = "/Game/Aki/Data/Role/DT_RoleQualityInfo.DT_RoleQualityInfo",
			[EDataTable.CipherGameplay] = "/Game/Aki/GamePlay/Cipher/DT_SCipherGameplay.DT_SCipherGameplay",
			[EDataTable.ConditionGroup] = "/Game/Aki/Data/Condition/DT_ConditionGroup.DT_ConditionGroup",
			[EDataTable.HitMapping] = "/Game/Aki/Data/Fight/DT_HitMapping.DT_HitMapping",
			[EDataTable.InteractionConfigs] = "/Game/Aki/Data/Interaction/CDT_InteractionConfigs.CDT_InteractionConfigs",
			[EDataTable.ManipulateItem] = "/Game/Aki/Data/Manipulate/Item/DT_Manipulate_Item.DT_Manipulate_Item",
			[EDataTable.ManipulatePrecast] = "/Game/Aki/Data/Manipulate/Precast/DT_Manipulate_Precast.DT_Manipulate_Precast",
			[EDataTable.Parkour] = "/Game/Aki/Data/Parkour/DT_Parkour.DT_Parkour",
			[EDataTable.SceneDecorativeUi] = "/Game/Aki/Data/Scene3DUI/DT_SceneDecorativeUI.DT_SceneDecorativeUI",
			[EDataTable.SceneUiTag] = "/Game/Aki/Data/Scene3DUI/DT_SceneUITag.DT_SceneUITag",
			[EDataTable.ServerInfo] = "/Game/Aki/Data/Server/DT_ServerInfo.DT_ServerInfo",
			[EDataTable.UiCameraAnimationBlendSettings] = "/Game/Aki/Data/UiCameraAnimation/DT_UiCameraAnimationBlendSettings.DT_UiCameraAnimationBlendSettings",
			[EDataTable.UiCameraAnimationSettings] = "/Game/Aki/Data/UiCameraAnimation/DT_UiCameraSetting.DT_UiCameraSetting",
			[EDataTable.Vision] = "/Game/Aki/Character/Vision/DT_Vision.DT_Vision",
			[EDataTable.UiRoleCameraSettings] = "/Game/Aki/Data/UiRoleCamera/DT_UiRoleCameraSettings.DT_UiRoleCameraSettings",
			[EDataTable.UiRoleCameraOffsetSettings] = "/Game/Aki/Data/UiRoleCamera/DT_UiRoleCameraOffsetSettings.DT_UiRoleCameraOffsetSettings",
			[EDataTable.Footprint] = "/Game/Aki/Character/Role/Common/Data/DT/DT_Footprint.DT_Footprint",
			[EDataTable.SCharacterFootPrint] = "/Game/Aki/Character/Role/Common/Data/DT/DT_CharacterFootprint.DT_CharacterFootprint",
			[EDataTable.SequenceMember] = "/Game/Aki/Sequence/Manager/DT_SequenceMember.DT_SequenceMember",
			[EDataTable.GachaWeaponTransform] = "/Game/Aki/Data/GaCha/GachaWeaponTransform.GachaWeaponTransform",
			[EDataTable.FightSettlementCamera] = "/Game/Aki/Data/Camera/DT_FightSettlementCamera.DT_FightSettlementCamera",
			[EDataTable.InputCommandTransform] = "/Game/Aki/Data/Fight/DT_InputCommandTransform.DT_InputCommandTransform",
			[EDataTable.FreeCameraConfig] = "/Game/Aki/Data/Camera/DT_FreeCameraConfigList.DT_FreeCameraConfigList",
			[EDataTable.FightPhotographCameraConfig] = "/Game/Aki/Data/UiCameraAnimation/DT_UiCameraFightPhotographSetting.DT_UiCameraFightPhotographSetting",
			[EDataTable.DestructibleTable] = "/Game/Aki/Data/Level/Destructible/DestructibleTable.DestructibleTable",
			[EDataTable.GameplayABP] = "/Game/Aki/Data/Character/DT_GameplayABPConfig.DT_GameplayABPConfig",
			[EDataTable.DecorationConfig] = "/Game/Aki/Data/Entity/CDT_DecorationConfig.CDT_DecorationConfig",
			[EDataTable.DecorationMechConfig] = "/Game/Aki/Data/Entity/Sub_DT_DecorationConfig/DT_DecorationConfig_Mech.DT_DecorationConfig_Mech",
			[EDataTable.UiModelRotateSettings] = "/Game/Aki/Data/UiModel/DT_UiModelRotateSetting.DT_UiModelRotateSetting"
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public unsafe static bool TryGetDataTableRowStruct<T>(UDataTable? table, string rowName, out T? value) where T : unmanaged, IUnrealScriptStruct
	{
		if (table == null || string.IsNullOrEmpty(rowName))
		{
			value = null;
			return false;
		}
		nint dataTableRowFromName = FKuroDataTableFunctionLibrary.GetDataTableRowFromName(table, rowName);
		if (dataTableRowFromName == IntPtr.Zero)
		{
			value = null;
			return false;
		}
		T* ptr = (T*)((IntPtr)dataTableRowFromName).ToPointer();
		value = *ptr;
		return true;
	}

	public static bool TryGetDataTableRowStruct<T>(EDataTable dtEnum, string rowName, out T? value) where T : unmanaged, IUnrealScriptStruct
	{
		return DataTableUtil.TryGetDataTableRowStruct<T>(GetDataTable(dtEnum), rowName, out value);
	}

	public static T? GetDataTableRow<T>(UDataTable? table, string rowName) where T : UnrealScriptStructProxy, IUnrealScriptStructProxy
	{
		if (table == null || string.IsNullOrEmpty(rowName))
		{
			return default;
		}
		return DataTableCacheData.Instance.GetOrCreate<T>(table, rowName, (Func<T>)(() =>
		{
			nint dataTableRowFromName = FKuroDataTableFunctionLibrary.GetDataTableRowFromName(table, rowName);
			return (dataTableRowFromName == IntPtr.Zero) ? default(T) : CreateDataTableRowReference<T>(dataTableRowFromName, table);
		}));
	}

	public static T? GetDataTableRowFromName<T>(EDataTable dtEnum, string rowName) where T : UnrealScriptStructProxy, IUnrealScriptStructProxy
	{
		UDataTable dataTable = GetDataTable(dtEnum);
		T? dataTableRow = GetDataTableRow<T>(dataTable, rowName);
		if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null && dataTable != null && !string.IsNullOrEmpty(rowName))
		{
			Log.Instance.Warn((ELogModule)198, (ELogAuthor)44, "获取预加载DT行配置失败", new ReadOnlySpan<(string, object)>(("RowName", (object)rowName)));
		}
		return dataTableRow;
	}

	private static T CreateDataTableRowReference<T>(nint rowPtr, UDataTable table) where T : UnrealScriptStructProxy, IUnrealScriptStructProxy
	{
		return (T)(object)((IUnrealScriptStructProxy)T/*cast due to constrained. prefix*/).CreateReferenceFromPointer(rowPtr, (UnrealObject)(object)table);
	}

	private static bool TryGetDataTableAllRowsWithKeys(UDataTable table, out TArray<FName> rowNames, out nint[] rows)
	{
		rowNames = new TArray<FName>();
		nint nativePtr = ((UnrealObject)rowNames).NativePtr;
		rows = Array.Empty<nint>();
		FKuroDataTableFunctionLibrary.GetDataTableAllRowWithKeys(table, ref nativePtr, ref rows);
		if (nativePtr != IntPtr.Zero && rows.Length != 0)
		{
			return rowNames.Num() == rows.Length;
		}
		return false;
	}

	private static UDataTable? GetDataTable(EDataTable dtEnum)
	{
		if (DataTableCacheMap.TryGetValue(dtEnum, out UDataTable value))
		{
			return value;
		}
		if (!dataTablePaths.TryGetValue(dtEnum, out string value2))
		{
			Log.Instance.Warn((ELogModule)198, (ELogAuthor)37, "所获取的DT不在DataTableUtil管理中", new ReadOnlySpan<(string, object)>(("DTEnum", (object)dtEnum)));
			return null;
		}
		value = ResourceSystem.Instance.GetLoadedAsset<UDataTable>(value2);
		if (value == null)
		{
			Log.Instance.Error((ELogModule)198, (ELogAuthor)37, "获取预加载DT失败,请检查是否在预加载前访问该接口", new ReadOnlySpan<(string, object)>(("DTPath", (object)value2)));
		}
		else
		{
			DataTableCacheMap[dtEnum] = value;
		}
		return value;
	}

	public static TArray<FName>? GetDataTableAllRowNames(EDataTable dtEnum)
	{
		UDataTable dataTable = GetDataTable(dtEnum);
		if (dataTable == null)
		{
			return null;
		}
		nint dataTableAllRowNames = FKuroDataTableFunctionLibrary.GetDataTableAllRowNames(dataTable);
		if (dataTableAllRowNames == IntPtr.Zero)
		{
			return null;
		}
		return new TArray<FName>(dataTableAllRowNames, (UnrealObject)null);
	}

	public static void GetDataTableAllRowNamesFromTable(UDataTable? table, List<string> result)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		result.Clear();
		if (table == null)
		{
			return;
		}
		nint dataTableAllRowNames = FKuroDataTableFunctionLibrary.GetDataTableAllRowNames(table);
		if (dataTableAllRowNames == IntPtr.Zero)
		{
			return;
		}
		TArray<FName> val = new TArray<FName>(dataTableAllRowNames, (UnrealObject)null);
		int num = val.Num();
		result.EnsureCapacity(num);
		for (int i = 0; i < num; i++)
		{
			Nullable val2 = val[i];
			if (val2.HasValue)
			{
				result.Add(val2.ToString());
			}
		}
	}

	public static List<T> GetDataTableAllRow<T>(EDataTable dtEnum) where T : UnrealScriptStructProxy, IUnrealScriptStructProxy
	{
		return GetDataTableAllRowFromTable<T>(GetDataTable(dtEnum));
	}

	public static List<T> GetDataTableAllRowFromTable<T>(UDataTable? table) where T : UnrealScriptStructProxy, IUnrealScriptStructProxy
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (table == null)
		{
			return new List<T>();
		}
		if (!TryGetDataTableAllRowsWithKeys(table, out TArray<FName> rowNames, out nint[] rows))
		{
			return new List<T>();
		}
		int num = rows.Length;
		List<T> list = new List<T>(num);
		for (int i = 0; i < num; i++)
		{
			Nullable val = rowNames[i];
			nint rowPtr = rows[i];
			if (val.HasValue && rowPtr != IntPtr.Zero)
			{
				string text = ((object)val.Value/*cast due to constrained. prefix*/).ToString();
				list.Add(DataTableCacheData.Instance.GetOrCreate<T>(table, text, (Func<T>)(() => CreateDataTableRowReference<T>(rowPtr, table))));
			}
		}
		return list;
	}

	public static void GetDataTableAllRowWithKeysFromTable<T>(UDataTable? table, List<DataTableKeyRow<T>> result) where T : UnrealScriptStructProxy, IUnrealScriptStructProxy
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		result.Clear();
		if (table == null || !TryGetDataTableAllRowsWithKeys(table, out TArray<FName> rowNames, out nint[] rows))
		{
			return;
		}
		int num = rows.Length;
		result.EnsureCapacity(num);
		for (int i = 0; i < num; i++)
		{
			Nullable val = rowNames[i];
			nint rowPtr = rows[i];
			if (val.HasValue && rowPtr != IntPtr.Zero)
			{
				string text = ((object)val.Value/*cast due to constrained. prefix*/).ToString();
				T orCreate = DataTableCacheData.Instance.GetOrCreate<T>(table, text, (Func<T>)(() => CreateDataTableRowReference<T>(rowPtr, table)));
				result.Add(new DataTableKeyRow<T>(text, orCreate));
			}
		}
	}

	public static List<Tuple<string, T>> GetAllDataTableRowFromTableWithRowName<T>(UDataTable? table) where T : UnrealScriptStructProxy, IUnrealScriptStructProxy
	{
		List<DataTableKeyRow<T>> list = new List<DataTableKeyRow<T>>();
		GetDataTableAllRowWithKeysFromTable(table, list);
		List<Tuple<string, T>> list2 = new List<Tuple<string, T>>(list.Count);
		foreach (DataTableKeyRow<T> item in list)
		{
			list2.Add(Tuple.Create(item.Key, item.Value));
		}
		return list2;
	}

	public static SWeaponSocketItem? LoadAiWeaponSocketConfigs(string rowName, int key)
	{
		SAiWeaponSocket dataTableRowFromName = DataTableUtil.GetDataTableRowFromName<SAiWeaponSocket>(EDataTable.AiWeaponSocket, rowName);
		if ((UnrealScriptStructProxy)(object)dataTableRowFromName == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return dataTableRowFromName.AiModelConfig.GetValueOrDefault(key)?.Weapon;
	}

	public static Dictionary<int, SAiWeaponSocket> LoadAllAiWeaponSockets()
	{
		UDataTable dataTable = GetDataTable(EDataTable.AiWeaponSocket);
		if (dataTable == null)
		{
			return new Dictionary<int, SAiWeaponSocket>();
		}
		List<DataTableKeyRow<SAiWeaponSocket>> list = new List<DataTableKeyRow<SAiWeaponSocket>>();
		DataTableUtil.GetDataTableAllRowWithKeysFromTable<SAiWeaponSocket>(dataTable, list);
		Dictionary<int, SAiWeaponSocket> dictionary = new Dictionary<int, SAiWeaponSocket>(list.Count);
		foreach (DataTableKeyRow<SAiWeaponSocket> item in list)
		{
			dictionary[int.Parse(item.Key)] = item.Value;
		}
		return dictionary;
	}

	public static void CreateStaticDefaultValue()
	{
		_dataTableCacheMap = new Dictionary<EDataTable, UDataTable>();
	}

	public static void ResetStaticDefaultValue()
	{
		_dataTableCacheMap = null;
	}
}

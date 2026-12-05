using UnrealEngine;

public static class WorldDefine
{
	[StaticVariableRuleIgnore]
	public static readonly string[] dataLayerRuntimeHLOD = new string[3] { "DataLayerRuntime_GenerateHLOD", "DataLayerRuntime_GenerateHLOD_Middle", "DataLayerRuntime_GenerateHLOD_Small" };

	[StaticVariableRuleIgnore]
	public static readonly FName voxelGridName = FNameUtil.GetDynamicFName("Grid_VoxelPartition").Value;

	[StaticVariableRuleIgnore]
	public static readonly FName[] lowMemoryDeviceExcludeGridNames = new FName[2]
	{
		FNameUtil.GetDynamicFName("Grid_PVS").Value,
		FNameUtil.GetDynamicFName("Grid_GPUNPC").Value
	};

	[StaticVariableRuleIgnore]
	public static readonly FName[] firstHLODGridNames = new FName[4]
	{
		FNameUtil.GetDynamicFName("HLOD0_200m_300m").Value,
		FNameUtil.GetDynamicFName("HLOD0_300m_500m").Value,
		FNameUtil.GetDynamicFName("HLOD0_500m_1000m").Value,
		FNameUtil.GetDynamicFName("HLOD0_500m_1500m").Value
	};

	[StaticVariableRuleIgnore]
	public static readonly FName[] secondHLODGridNames = new FName[4]
	{
		FNameUtil.GetDynamicFName("HLOD1_400m_800m").Value,
		FNameUtil.GetDynamicFName("HLOD1_600m_1200m").Value,
		FNameUtil.GetDynamicFName("HLOD1_800m_2500m").Value,
		FNameUtil.GetDynamicFName("HLOD1_800m_4000m").Value
	};

	[StaticVariableRuleIgnore]
	public static readonly FName[] allBaseDataLayers = new FName[15]
	{
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25FC01").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25FC02").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25FD01").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25FD02").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25FD03").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25NYC01").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25NYC02").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25PYC01").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25PYC02").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25ZT03").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25ZT02").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_25ZT01").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_26SLZ01").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_26SLZ02").Value,
		FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_26CL04").Value
	};

	[StaticVariableRuleIgnore]
	public static FName SpecificVolumeDatalayer1 = FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_26SLZ01").Value;

	[StaticVariableRuleIgnore]
	public static FName SpecificVolumeDatalayer2 = FNameUtil.GetDynamicFName("DataLayerRuntime_DLTask_26SLZ02").Value;

	static WorldDefine()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
	}
}

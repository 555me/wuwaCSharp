using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BattleUiSet;

[Model(0)]
public class BattleUiSetModel : ModelBase
{
	private readonly Dictionary<int, BattleUiSetPanelData> PanelDataMap = new Dictionary<int, BattleUiSetPanelData>();

	private readonly Dictionary<int, BattleUiSetPanelItemData> PanelItemDataMap = new Dictionary<int, BattleUiSetPanelItemData>();

	public BattleUiSetPanelItemData? SelectedPanelItemData;

	private readonly Dictionary<EFingerIndex, TouchFingerData> TouchFingerDataMap = new Dictionary<EFingerIndex, TouchFingerData>();

	public float MinTouchMoveDifference;

	public float MaxTouchMoveDifference;

	public float MaxTouchMoveValue;

	public float MinTouchMoveValue;

	public float ControlScaleRate;

	private static BattleUiSetModel? _Instance;

	public static BattleUiSetModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 9; i++)
		{
			IReadOnlyList<MobileBattleUiSet>? mobileBattleUiSetConfigList = BattleUiSetConfig.GetMobileBattleUiSetConfigList(i);
			List<BattleUiSetPanelItemData> list = new List<BattleUiSetPanelItemData>();
			foreach (MobileBattleUiSet item in mobileBattleUiSetConfigList)
			{
				MobileBattleUiSet config = item;
				int id = config.Id;
				BattleUiSetPanelItemData battleUiSetPanelItemData = new BattleUiSetPanelItemData(config.ItemIndex, in config);
				list.Add(battleUiSetPanelItemData);
				PanelItemDataMap[id] = battleUiSetPanelItemData;
			}
			BattleUiSetPanelData value = new BattleUiSetPanelData(i, list.ToArray());
			PanelDataMap[i] = value;
		}
		MinTouchMoveDifference = ConfigCommonParamById.GetIntConfig("MinTouchMoveDifference").Value;
		MaxTouchMoveDifference = ConfigCommonParamById.GetIntConfig("MaxTouchMoveDifference").Value;
		MaxTouchMoveValue = ConfigCommonParamById.GetFloatConfig("MaxTouchMoveValue").Value;
		MinTouchMoveValue = ConfigCommonParamById.GetFloatConfig("MinTouchMoveValue").Value;
		ControlScaleRate = ConfigCommonParamById.GetFloatConfig("ControlScaleRate").Value;
		return true;
	}

	protected override bool OnClear()
	{
		PanelDataMap.Clear();
		PanelItemDataMap.Clear();
		SelectedPanelItemData = null;
		return true;
	}

	public IReadOnlyDictionary<int, BattleUiSetPanelData> GetPanelDataMap()
	{
		return PanelDataMap;
	}

	public IReadOnlyDictionary<int, BattleUiSetPanelItemData> GetPanelItemDataMap()
	{
		return PanelItemDataMap;
	}

	public BattleUiSetPanelItemData? GetPanelItemDataByConfigId(int configId)
	{
		return PanelItemDataMap.GetValueOrDefault(configId);
	}

	public void SetPanelItemSelected(BattleUiSetPanelItemData? panelItemData)
	{
		if (panelItemData != null && panelItemData.CanEdit)
		{
			SelectedPanelItemData = panelItemData;
			EventSystem.Instance.Emit(EEventName.OnSelectedEditPanelItem, SelectedPanelItemData);
		}
	}

	public void ResetSettings()
	{
		foreach (BattleUiSetPanelItemData value in GetPanelItemDataMap().Values)
		{
			value.EditSize = value.SourceSize;
			value.EditAlpha = value.SourceAlpha;
			value.EditOffsetX = value.SourceOffsetX;
			value.EditOffsetY = value.SourceOffsetY;
			value.EditorHierarchyIndex = value.SourceHierarchyIndex;
		}
	}

	public void SaveSettings()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		IReadOnlyDictionary<int, BattleUiSetPanelItemData> panelItemDataMap = GetPanelItemDataMap();
		List<MobileButtonSetting> list = new List<MobileButtonSetting>();
		foreach (BattleUiSetPanelItemData value in panelItemDataMap.Values)
		{
			float editSize = value.EditSize;
			float editAlpha = value.EditAlpha;
			float editOffsetX = value.EditOffsetX;
			float editOffsetY = value.EditOffsetY;
			int editorHierarchyIndex = value.EditorHierarchyIndex;
			MobileButtonSetting item = new MobileButtonSetting
			{
				Id = value.ConfigId,
				Size = editSize,
				Transparency = editAlpha,
				ScreenX = editOffsetX,
				ScreenY = editOffsetY,
				ButtonLevel = editorHierarchyIndex,
				PanelLevel = 0
			};
			value.Size = editSize;
			value.Alpha = editAlpha;
			value.OffsetX = editOffsetX;
			value.OffsetY = editOffsetY;
			value.HierarchyIndex = editorHierarchyIndex;
			list.Add(item);
		}
		BattleUiSetController.MobileButtonSettingUpdateRequest(list);
	}

	public void ReInitSettings()
	{
		foreach (BattleUiSetPanelItemData value in GetPanelItemDataMap().Values)
		{
			value.ReInit();
		}
	}

	public void AddTouchFingerData(TouchFingerData touchFingerData)
	{
		EFingerIndex fingerIndex = touchFingerData.GetFingerIndex();
		TouchFingerDataMap[fingerIndex] = touchFingerData;
	}

	public void RemoveTouchFingerData(TouchFingerData touchFingerData)
	{
		EFingerIndex fingerIndex = touchFingerData.GetFingerIndex();
		TouchFingerDataMap.Remove(fingerIndex);
	}

	public int GetTouchFingerDataCount()
	{
		return TouchFingerDataMap.Count;
	}

	public TouchFingerData? GetTouchFingerData(EFingerIndex fingerIndex)
	{
		return TouchFingerDataMap.GetValueOrDefault(fingerIndex);
	}

	public static BattleUiSetModel GetOrCreateInstance()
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
		_Instance = new BattleUiSetModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleUiSetModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

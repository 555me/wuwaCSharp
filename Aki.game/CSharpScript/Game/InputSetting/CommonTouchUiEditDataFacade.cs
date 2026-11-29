using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.GenericPrompt;
using Google.Protobuf;

namespace CSharpScript.Game.InputSetting;

public class CommonTouchUiEditDataFacade : ITouchUiEditDataFacade
{
	private int Group;

	private readonly Dictionary<int, ITouchUiEditData> DataMap = new Dictionary<int, ITouchUiEditData>();

	private readonly Dictionary<string, ITouchUiEditData> DataMapFromNotify = new Dictionary<string, ITouchUiEditData>();

	private IReadOnlyList<CommonTouchUiEdit>? ConfigList;

	private Nullable GroupConfig;

	public int MinTouchMoveDifference { get; set; }

	public int MaxTouchMoveDifference { get; set; }

	public float MaxTouchMoveValue { get; set; }

	public float MinTouchMoveValue { get; set; }

	public float ControlScaleRate { get; set; }

	public void Init()
	{
		MinTouchMoveDifference = ConfigCommonParamById.GetIntConfig("MinTouchMoveDifference").Value;
		MaxTouchMoveDifference = ConfigCommonParamById.GetIntConfig("MaxTouchMoveDifference").Value;
		MaxTouchMoveValue = ConfigCommonParamById.GetFloatConfig("MaxTouchMoveValue").Value;
		MinTouchMoveValue = ConfigCommonParamById.GetFloatConfig("MinTouchMoveValue").Value;
		ControlScaleRate = ConfigCommonParamById.GetFloatConfig("ControlScaleRate").Value;
		Net.Instance.Register((ENotifyMessageId)28955, (Action<IMessage, CallbackStatus>)OnSettingUpdate);
	}

	public void Clear()
	{
		DataMap.Clear();
		DataMapFromNotify.Clear();
		ConfigList = null;
		Net.Instance.UnRegister((ENotifyMessageId)28955);
	}

	public void SetGroup(int group)
	{
		Group = group;
		ConfigList = CommonTouchUiEditConfig.Instance.GetConfigListByEditGroup(Group);
		GroupConfig = CommonTouchUiEditConfig.Instance.GetGroupConfigById(Group);
	}

	public Nullable GetGroupConfig()
	{
		return GroupConfig;
	}

	public string[] GetResIdList()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> hashSet = new HashSet<string>();
		if (ConfigList == null)
		{
			return new string[0];
		}
		for (int i = 0; i < ConfigList.Count; i++)
		{
			CommonTouchUiEdit val = ConfigList[i];
			hashSet.Add(val.PanelResId);
		}
		string[] array = new string[hashSet.Count];
		int num = 0;
		foreach (string item in hashSet)
		{
			array[num] = item;
			num++;
		}
		return array;
	}

	public int GetStorageId(string resId, int index)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigList == null)
		{
			return 0;
		}
		for (int i = 0; i < ConfigList.Count; i++)
		{
			CommonTouchUiEdit val = ConfigList[i];
			if (val.PanelResId == resId && val.ItemIndex == index)
			{
				return val.Id;
			}
		}
		return 0;
	}

	public (string, int)? GetResPair(int storageId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable configById = CommonTouchUiEditConfig.Instance.GetConfigById(storageId);
		if (!configById.HasValue)
		{
			return null;
		}
		CommonTouchUiEdit value = configById.Value;
		string panelResId = value.PanelResId;
		value = configById.Value;
		return (panelResId, value.ItemIndex);
	}

	public ITouchUiEditData? GetDefaultData(string resId, int index)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		int storageId = GetStorageId(resId, index);
		if (storageId == 0)
		{
			return null;
		}
		Nullable configById = CommonTouchUiEditConfig.Instance.GetConfigById(storageId);
		if (!configById.HasValue)
		{
			return null;
		}
		TouchUiEditDataImpl touchUiEditDataImpl = new TouchUiEditDataImpl
		{
			StorageId = storageId
		};
		CommonTouchUiEdit value = configById.Value;
		touchUiEditDataImpl.OffsetX = value.SourceOffsetX;
		value = configById.Value;
		touchUiEditDataImpl.OffsetY = value.SourceOffsetY;
		value = configById.Value;
		touchUiEditDataImpl.Scale = value.SourceSize;
		value = configById.Value;
		touchUiEditDataImpl.Alpha = value.SourceAlpha;
		value = configById.Value;
		touchUiEditDataImpl.HierarchyIndex = value.SourceHierarchyIndex;
		value = configById.Value;
		touchUiEditDataImpl.Editable = value.Editable;
		value = configById.Value;
		touchUiEditDataImpl.DefaultSelect = value.IsDefaultSelected;
		value = configById.Value;
		touchUiEditDataImpl.ShouldCheckOverlap = value.IsCheckOverlap;
		return touchUiEditDataImpl;
	}

	public void SaveData(ITouchUiEditData[] dataList)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		List<MobileButtonSetting> list = new List<MobileButtonSetting>();
		foreach (ITouchUiEditData touchUiEditData in dataList)
		{
			if (touchUiEditData.StorageId != 0)
			{
				DataMap[touchUiEditData.StorageId] = touchUiEditData;
				list.Add(new MobileButtonSetting
				{
					Id = touchUiEditData.StorageId,
					Size = touchUiEditData.Scale,
					ScreenX = touchUiEditData.OffsetX,
					ScreenY = touchUiEditData.OffsetY,
					Transparency = touchUiEditData.Alpha,
					PanelLevel = touchUiEditData.HierarchyIndex,
					ButtonLevel = touchUiEditData.HierarchyIndex
				});
			}
		}
		CommonTouchUiSettingUpdateRequest val = CommonTouchUiSettingUpdateRequest.Create();
		MobileButtonSetting[] array = new MobileButtonSetting[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			array[j] = list[j];
		}
		val.MobileButtonSettings.AddRange((IEnumerable<MobileButtonSetting>)array);
		Net.Instance.Call((ERequestMessageId)26749, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			CommonTouchUiSettingUpdateResponse val2 = (CommonTouchUiSettingUpdateResponse)msg;
			if (!ErrorCodeController.Instance.CheckErrorCode((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null), (EResponseMessageId)22144))
			{
				DataMapFromNotify.Clear();
				foreach (ITouchUiEditData touchUiEditData2 in dataList)
				{
					TouchUiEditDataImpl value = new TouchUiEditDataImpl
					{
						StorageId = touchUiEditData2.StorageId,
						OffsetX = touchUiEditData2.OffsetX,
						OffsetY = touchUiEditData2.OffsetY,
						Scale = touchUiEditData2.Scale,
						Alpha = touchUiEditData2.Alpha,
						HierarchyIndex = touchUiEditData2.HierarchyIndex,
						Editable = touchUiEditData2.Editable,
						DefaultSelect = touchUiEditData2.DefaultSelect,
						ShouldCheckOverlap = touchUiEditData2.ShouldCheckOverlap
					};
					DataMapFromNotify[touchUiEditData2.StorageId.ToString()] = value;
				}
				BattleUiModel instance = BattleUiModel.Instance;
				if (instance != null && instance.PureModeData?.IsOpen == true)
				{
					GenericPromptController.Instance.ShowPromptByCode("SaveButtonPureMode");
				}
				else
				{
					GenericPromptController.Instance.ShowPromptByCode("SaveButton");
				}
			}
		}), 0);
	}

	public ITouchUiEditData? GetData(string resId, int index)
	{
		int storageId = GetStorageId(resId, index);
		if (DataMap.TryGetValue(storageId, out ITouchUiEditData value))
		{
			return value;
		}
		return GetDefaultData(resId, index);
	}

	public void ResetEditData()
	{
		DataMap.Clear();
		foreach (ITouchUiEditData value in DataMapFromNotify.Values)
		{
			TouchUiEditDataImpl touchUiEditDataImpl = new TouchUiEditDataImpl();
			touchUiEditDataImpl.StorageId = value.StorageId;
			touchUiEditDataImpl.OffsetX = value.OffsetX;
			touchUiEditDataImpl.OffsetY = value.OffsetY;
			touchUiEditDataImpl.Scale = value.Scale;
			touchUiEditDataImpl.Alpha = value.Alpha;
			touchUiEditDataImpl.HierarchyIndex = value.HierarchyIndex;
			touchUiEditDataImpl.Editable = value.Editable;
			touchUiEditDataImpl.DefaultSelect = value.DefaultSelect;
			touchUiEditDataImpl.ShouldCheckOverlap = value.ShouldCheckOverlap;
			DataMap[value.StorageId] = touchUiEditDataImpl;
		}
	}

	private void OnSettingUpdate(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		CommonUiSettingNotify val = (CommonUiSettingNotify)msg;
		if (val.CommonUiButtonSetting != null)
		{
			DataMap.Clear();
			DataMapFromNotify.Clear();
			for (int i = 0; i < val.CommonUiButtonSetting.Count; i++)
			{
				MobileButtonSetting val2 = val.CommonUiButtonSetting[i];
				int id = val2.Id;
				Nullable configById = CommonTouchUiEditConfig.Instance.GetConfigById(id);
				TouchUiEditDataImpl touchUiEditDataImpl = new TouchUiEditDataImpl
				{
					StorageId = id,
					OffsetX = val2.ScreenX,
					OffsetY = val2.ScreenY,
					Scale = val2.Size,
					Alpha = val2.Transparency,
					HierarchyIndex = val2.ButtonLevel
				};
				CommonTouchUiEdit value = configById.Value;
				touchUiEditDataImpl.Editable = value.Editable;
				value = configById.Value;
				touchUiEditDataImpl.DefaultSelect = value.IsDefaultSelected;
				value = configById.Value;
				touchUiEditDataImpl.ShouldCheckOverlap = value.IsCheckOverlap;
				ITouchUiEditData value2 = touchUiEditDataImpl;
				DataMap[id] = value2;
				DataMapFromNotify[val2.Id.ToString()] = value2;
			}
		}
	}
}

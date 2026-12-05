using System;

namespace CSharpScript.Game.InputSetting;

public interface ITouchUiEditDataFacade
{
	int MinTouchMoveDifference { get; }

	int MaxTouchMoveDifference { get; }

	float MaxTouchMoveValue { get; }

	float MinTouchMoveValue { get; }

	float ControlScaleRate { get; }

	void Init();

	Nullable GetGroupConfig();

	string[] GetResIdList();

	int GetStorageId(string resId, int index);

	(string, int)? GetResPair(int storageId);

	ITouchUiEditData? GetDefaultData(string resId, int index);

	void SaveData(ITouchUiEditData[] dataList);

	ITouchUiEditData? GetData(string resId, int index);

	void Clear();

	void ResetEditData();
}

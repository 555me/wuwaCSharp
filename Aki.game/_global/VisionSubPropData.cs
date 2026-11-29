using Aki.Config;
using Aki.Protocol;

public class VisionSubPropData
{
	private readonly int SlotIndex;

	private readonly PhantomDataBase? Data;

	public EVisionSlotState SlotState;

	public PhantomPropInfo? PhantomSubProp;

	public VisionSubPropData(int slotIndex, PhantomDataBase sourceData)
	{
		SlotIndex = slotIndex;
		Data = sourceData;
	}

	public string GetSubPropName()
	{
		return GetSubPropNameByPropId(PhantomSubProp.PhantomPropId);
	}

	public string GetSubPropNameByPropId(int propId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(propId);
		int propId2 = phantomSubPropertyById.PropId;
		PropertyIndex value = PropertyIndexConfig.Instance.GetPropertyIndexInfo(propId2).Value;
		return value.Name;
	}

	public int GetSlotIndex()
	{
		return SlotIndex;
	}

	public string GetAttributeValueString()
	{
		return GetAttributeValueStringByPropId(PhantomSubProp.PhantomPropId, PhantomSubProp.Value);
	}

	public string GetAttributeValueStringByPropId(int propId, int propValue)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(propId);
		bool isRatio = phantomSubPropertyById.AddType == 2;
		double propRatioValue = TipsDataTool.GetPropRatioValue(propValue, isRatio);
		return AttributeModel.Instance.GetFormatAttributeValueString(phantomSubPropertyById.PropId, propRatioValue, isRatio);
	}

	public int GetUnlockLevel()
	{
		int quality = Data.GetQuality();
		int[] phantomSlotUnlockLevel = PhantomBattleConfig.Instance.GetPhantomSlotUnlockLevel(quality);
		if (phantomSlotUnlockLevel.Length > SlotIndex)
		{
			return phantomSlotUnlockLevel[SlotIndex];
		}
		return 0;
	}
}

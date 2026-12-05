using System.Collections.Generic;

public class PhantomTrialBattleData : PhantomBattleData
{
	private readonly Dictionary<int, AttributeValueData> MainPropValue;

	private readonly AttributeValueData? BreachPropValue;

	private readonly Dictionary<int, AttributeValueData> SubPropValueMap;

	private int SlotIndex;

	private int TrailFetterGroup;

	public PhantomTrialBattleData()
	{
		MainPropValue = new Dictionary<int, AttributeValueData>();
		SubPropValueMap = new Dictionary<int, AttributeValueData>();
	}

	public void SetMainPropValue(int propId, double propValue, bool isRadio)
	{
		AttributeValueData value = new AttributeValueData(propId, propValue, isRadio);
		MainPropValue[propId] = value;
	}

	public void SetSubPropValue(int propId, double propValue, bool isRadio)
	{
		AttributeValueData value = new AttributeValueData(propId, propValue, isRadio);
		SubPropValueMap[propId] = value;
	}

	public void SetFetterGroupId(int id)
	{
		TrailFetterGroup = id;
	}

	public override int GetFetterGroupId()
	{
		return TrailFetterGroup;
	}

	public void SetSlotIndex(int slot)
	{
		SlotIndex = slot;
	}

	public bool GetIfMain()
	{
		return SlotIndex == 0;
	}

	public override int GetUniqueId()
	{
		return GetIncrId();
	}

	public Dictionary<int, AttributeValueData> GetMainTrailProp()
	{
		return MainPropValue;
	}

	public Dictionary<int, AttributeValueData> GetSubTrailPropMap()
	{
		return SubPropValueMap;
	}

	public AttributeValueData? GetBreachProp()
	{
		return BreachPropValue;
	}

	public override bool IsBreach()
	{
		return true;
	}
}

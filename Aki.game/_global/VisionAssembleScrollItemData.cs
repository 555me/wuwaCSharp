using System;

public class VisionAssembleScrollItemData
{
	public int GroupIndex;

	public Action<VisionEquipGroupData> ClickCallback = (VisionEquipGroupData _) =>
	{
	};

	public bool CurrentSelectState;

	public VisionEquipGroupData? VisionEquipGroupData;

	public Func<bool> CheckIfCanSelect = () => true;
}

using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.MechaSystem.Data;

public class MechaStuntData
{
	private readonly int[] FreeStuntWheelSlots = new int[4];

	private readonly Dictionary<int, int> DynamicStuntMap = new Dictionary<int, int>();

	public int GetEquippedFreeStunt(int slotNumber)
	{
		return slotNumber switch
		{
			1 => FreeStuntWheelSlots[0], 
			2 => FreeStuntWheelSlots[1], 
			3 => FreeStuntWheelSlots[2], 
			4 => FreeStuntWheelSlots[3], 
			_ => 0, 
		};
	}

	public int GetFreeStuntEquipSlotNumber(int stuntId)
	{
		for (int i = 0; i < 4; i++)
		{
			if (FreeStuntWheelSlots[i] == stuntId)
			{
				return i + 1;
			}
		}
		return 0;
	}

	public List<int> GetRouletteIdList()
	{
		return NoLinq.ToList<int>((IEnumerable<int>)FreeStuntWheelSlots);
	}

	public int GetEquippedDynamicStunt(int dynamicStuntType)
	{
		return DynamicStuntMap.GetValueOrDefault(dynamicStuntType, 0);
	}

	public void RefreshFreeStuntWheelSlots(IReadOnlyList<int> freeStuntSlots)
	{
		if (freeStuntSlots.Count == 4)
		{
			for (int i = 0; i < 4; i++)
			{
				FreeStuntWheelSlots[i] = freeStuntSlots[i];
			}
		}
	}

	public void RefreshDynamicStuntMap(IReadOnlyList<int> dynamicStunts)
	{
		DynamicStuntMap.Clear();
		for (int i = 0; i < dynamicStunts.Count; i++)
		{
			DynamicStuntMap[i + 1] = dynamicStunts[i];
		}
	}

	public void RefreshDynamicStuntMap(IEnumerable<DicIntInt> dynamicStunts)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		DynamicStuntMap.Clear();
		foreach (DicIntInt dynamicStunt in dynamicStunts)
		{
			DicIntInt current = dynamicStunt;
			DynamicStuntMap[current.Key] = current.Value;
		}
	}
}

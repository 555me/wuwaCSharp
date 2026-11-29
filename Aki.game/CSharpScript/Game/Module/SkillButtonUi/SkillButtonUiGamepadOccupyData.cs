using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonUiGamepadOccupyData
{
	private EOccupyLeftThumbstickType OccupyLeftThumbstick;

	public HashSet<EOccupyLeftThumbstickType> OccupyLeftThumbstickSet = new HashSet<EOccupyLeftThumbstickType>();

	public void OccupyLeftThumbstickKey(EOccupyLeftThumbstickType type)
	{
		OccupyLeftThumbstickSet.Add(type);
		if (type > OccupyLeftThumbstick)
		{
			OccupyLeftThumbstick = type;
			EmitOccupyLeftThumbstickChangeEvent();
		}
	}

	public void ReleaseLeftThumbstickKey(EOccupyLeftThumbstickType type)
	{
		OccupyLeftThumbstickSet.Remove(type);
		if (OccupyLeftThumbstick == type)
		{
			RefreshOccupyLeftThumbstick();
		}
	}

	private void RefreshOccupyLeftThumbstick()
	{
		EOccupyLeftThumbstickType eOccupyLeftThumbstickType = EOccupyLeftThumbstickType.None;
		foreach (EOccupyLeftThumbstickType item in OccupyLeftThumbstickSet)
		{
			if (item > eOccupyLeftThumbstickType)
			{
				eOccupyLeftThumbstickType = item;
			}
		}
		if (eOccupyLeftThumbstickType != OccupyLeftThumbstick)
		{
			OccupyLeftThumbstick = eOccupyLeftThumbstickType;
			EmitOccupyLeftThumbstickChangeEvent();
		}
	}

	public EOccupyLeftThumbstickType GetOccupyLeftThumbstick()
	{
		return OccupyLeftThumbstick;
	}

	private void EmitOccupyLeftThumbstickChangeEvent()
	{
		EventSystem.Instance.Emit(EEventName.OccupyLeftThumbstickChange, OccupyLeftThumbstick);
	}
}

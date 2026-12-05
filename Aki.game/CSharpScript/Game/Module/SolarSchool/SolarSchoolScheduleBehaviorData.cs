using System;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScheduleBehaviorData
{
	public int BehaviorId;

	public ESolarSchoolBehaviorType BehaviorType;

	public ESolarSchoolTimeSlot[] AvailableSlots = Array.Empty<ESolarSchoolTimeSlot>();

	public int StarLevel;

	public int Level;

	public string Name = string.Empty;

	public string Desc = string.Empty;

	public string IconPath = string.Empty;

	public string BgNmlPath = string.Empty;

	public string BgHoldPath = string.Empty;

	public bool IsAddEnabled = true;
}

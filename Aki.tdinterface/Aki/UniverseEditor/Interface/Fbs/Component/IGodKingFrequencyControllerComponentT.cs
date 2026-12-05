using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGodKingFrequencyControllerComponentT
{
	public bool Disabled { get; set; }

	public List<int> StatueEntityIdList { get; set; }

	public int InitialAttachStatue { get; set; }

	public int GodKingFrequencyEntity { get; set; }

	public string AttachSocket { get; set; }

	public float FlySpeed { get; set; }

	public float MaxFlyTime { get; set; }

	public byte NullMask { get; set; }

	public IGodKingFrequencyControllerComponentT()
	{
		Disabled = false;
		StatueEntityIdList = null;
		InitialAttachStatue = 0;
		GodKingFrequencyEntity = 0;
		AttachSocket = null;
		FlySpeed = 0f;
		MaxFlyTime = 0f;
		NullMask = 0;
	}
}

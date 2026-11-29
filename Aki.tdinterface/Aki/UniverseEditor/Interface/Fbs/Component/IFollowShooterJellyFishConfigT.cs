using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowShooterJellyFishConfigT
{
	public EFollowShooterType Type { get; set; }

	public float ResetRange { get; set; }

	public float ShineRadius { get; set; }

	public int ShineEffect { get; set; }

	public List<int> ShineEffects { get; set; }

	public List<IFollowShooterMontageT> MontageList { get; set; }

	public byte NullMask { get; set; }

	public IFollowShooterJellyFishConfigT()
	{
		Type = EFollowShooterType.JellyFish;
		ResetRange = 0f;
		ShineRadius = 0f;
		ShineEffect = 0;
		ShineEffects = null;
		MontageList = null;
		NullMask = 0;
	}
}

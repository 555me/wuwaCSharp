using System;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScratchTicketCellData
{
	public readonly int Index;

	public Nullable PlacedReward { get; private set; }

	public bool IsRevealed { get; private set; }

	public SolarSchoolScratchTicketCellData(int index)
	{
		Index = index;
	}

	public void SetReward(SolarSchoolReward reward)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		PlacedReward = reward;
	}

	public void Reveal()
	{
		IsRevealed = true;
	}

	public bool IsLock()
	{
		return !IsRevealed;
	}
}

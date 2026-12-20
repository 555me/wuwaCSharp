using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScratchTicketRoundData
{
	public int CurrentRoundId { get; private set; }

	public SolarSchoolScratchTicketData? Data { get; private set; }

	public SolarSchoolScratchTicketData? GetCurrentData(int startRoundId = 1)
	{
		if (Data == null)
		{
			LoadRound(startRoundId);
		}
		else if (Data.IsFinish)
		{
			AdvanceToNextRound();
		}
		return Data;
	}

	public bool AdvanceToNextRound()
	{
		if (Data == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)113, "[SolarSchool][ScratchTicket] 推进下一轮失败：当前无进度", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return LoadRound(CurrentRoundId + 1);
	}

	public void Clear()
	{
		CurrentRoundId = 0;
		Data = null;
	}

	private bool LoadRound(int roundId)
	{
		SolarSchoolScratchTicketData solarSchoolScratchTicketData = BuildRoundData(roundId);
		if (solarSchoolScratchTicketData == null)
		{
			return false;
		}
		CurrentRoundId = roundId;
		Data = solarSchoolScratchTicketData;
		return true;
	}

	private SolarSchoolScratchTicketData? BuildRoundData(int roundId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable scratchTicket = SolarSchoolConfig.Instance.GetScratchTicket(roundId);
		if (!scratchTicket.HasValue)
		{
			return null;
		}
		IReadOnlyList<SolarSchoolScratchTicketRe> scratchTicketRewardList = SolarSchoolConfig.Instance.GetScratchTicketRewardList(roundId);
		SolarSchoolScratchTicketData solarSchoolScratchTicketData = new SolarSchoolScratchTicketData();
		if (!solarSchoolScratchTicketData.Init(scratchTicket.Value, scratchTicketRewardList))
		{
			return null;
		}
		return solarSchoolScratchTicketData;
	}
}

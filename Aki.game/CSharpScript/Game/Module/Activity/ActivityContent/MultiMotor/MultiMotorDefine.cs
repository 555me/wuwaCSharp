using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public static class MultiMotorDefine
{
	public static readonly Dictionary<int, string> MultiMotorRankSprite;

	public static readonly Dictionary<int, string> MultiMotorBattleRankSprite;

	public static readonly Dictionary<int, string> MultiMotorFinishItem1RankColor;

	public static readonly Dictionary<int, string> MultiMotorFinishItem2RankColor;

	public static readonly Dictionary<int, string> MultiMotorFinishItem3RankColor;

	public static readonly Dictionary<int, string> MultiMotorNameRankColor;

	public static readonly Dictionary<int, string> MultiMotorFinishNiagaraColor;

	public static readonly Dictionary<int, string> MultiMotorFinishNiagaraLineColor;

	public static readonly Dictionary<int, EMultiMotorBroadcastGroup> MultiMotorRankToBroadcastGroup;

	public const string MultiMotorSelfNameColor = "#000000FF";

	static MultiMotorDefine()
	{
		MultiMotorRankSprite = new Dictionary<int, string>
		{
			{ 1, "SP_RaceRank1" },
			{ 2, "SP_RaceRank2" },
			{ 3, "SP_RaceRank3" }
		};
		MultiMotorBattleRankSprite = new Dictionary<int, string>
		{
			{ 1, "SP_IconGamePlayRank1st" },
			{ 2, "SP_IconGamePlayRank2nd" },
			{ 3, "SP_IconGamePlayRank3rd" }
		};
		MultiMotorFinishItem1RankColor = new Dictionary<int, string>
		{
			{ 1, "FFF7B3" },
			{ 2, "A9E7FC" },
			{ 3, "EFBD82" }
		};
		MultiMotorFinishItem2RankColor = new Dictionary<int, string>
		{
			{ 1, "F4CA37" },
			{ 2, "31A0B4" },
			{ 3, "AE783F" }
		};
		MultiMotorFinishItem3RankColor = new Dictionary<int, string>
		{
			{ 1, "FDEF55" },
			{ 2, "82D8E4" },
			{ 3, "DE9C5C" }
		};
		MultiMotorNameRankColor = new Dictionary<int, string>
		{
			{ 1, "F7F2CB" },
			{ 2, "D2F2F2" },
			{ 3, "FBE3D4" }
		};
		MultiMotorFinishNiagaraColor = new Dictionary<int, string>
		{
			{ 1, "B2973F" },
			{ 2, "12A9B2" },
			{ 3, "B2844E" }
		};
		MultiMotorFinishNiagaraLineColor = new Dictionary<int, string>
		{
			{ 1, "FFF29B" },
			{ 2, "77DDE4" },
			{ 3, "E4B593" }
		};
		MultiMotorRankToBroadcastGroup = new Dictionary<int, EMultiMotorBroadcastGroup>
		{
			{
				1,
				EMultiMotorBroadcastGroup.ChampionPassLine
			},
			{
				2,
				EMultiMotorBroadcastGroup.RunnerUpPassLine
			},
			{
				3,
				EMultiMotorBroadcastGroup.ThirdPlacePassLine
			}
		};
	}
}

using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.RacingBets;

public class RacingBetsDungeonDangoInfo
{
	public readonly int DangoId;

	public readonly int DiceId;

	public readonly long EntityId;

	public readonly int BpId;

	public int CurPoint;

	public int High;

	public int Rank;

	public int LastRank;

	public RacingBetsDungeonDangoInfo(RacingBetsInstanceDangoInfo message)
	{
		DangoId = message.DangoId;
		CurPoint = message.CurPoint;
		DiceId = message.DiceId;
		High = message.High;
		EntityId = MathUtils.Instance.LongToNumber(message.EntityId);
		BpId = message.BpId;
	}

	public int RealPoint()
	{
		int? num = RacingBetsModel.Instance.GetRacingBetsSeasonData()?.Id;
		if (!num.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)79, "无法获取当前赛季ID", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		int num2 = RacingBetsConfig.Instance?.GetPointTotal(num.Value) ?? 0;
		return ((CurPoint - 1) % num2 + num2) % num2 + 1;
	}

	public Nullable GetDiceConfig()
	{
		return DangoConfig.Instance?.GetDiceById(DiceId);
	}

	public string GetDiceIcon(int diceNum)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		Nullable diceConfig = GetDiceConfig();
		if (!diceConfig.HasValue)
		{
			return "";
		}
		Dice value;
		switch (diceNum)
		{
		case 1:
			value = diceConfig.Value;
			return value.DicePointOneIcon;
		case 2:
			value = diceConfig.Value;
			return value.DicePointTwoIcon;
		case 3:
			value = diceConfig.Value;
			return value.DicePointThreeIcon;
		case 4:
			value = diceConfig.Value;
			return value.DicePointFourIcon;
		case 5:
			value = diceConfig.Value;
			return value.DicePointFiveIcon;
		case 6:
			value = diceConfig.Value;
			return value.DicePointSixIcon;
		default:
			return "";
		}
	}

	public bool IsHalfPass()
	{
		int? num = RacingBetsModel.Instance.GetRacingBetsSeasonData()?.Id;
		if (!num.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)79, "无法获取当前赛季ID", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int num2 = RacingBetsConfig.Instance?.GetPointTotal(num.Value) ?? 0;
		return CurPoint >= num2 / 2;
	}

	public bool IsAbuDango()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = DangoConfig.Instance?.GetDangoById(DangoId);
		if (!val.HasValue)
		{
			return false;
		}
		Dango valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.Type == 1;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.NewWorld.MechaScore.UI;

public sealed class MechaScoreFinishFloatTips(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private static class EComponent
	{
		public const int ScoreLevelBg = 0;

		public const int Bg = 1;

		public const int BgText = 2;

		public const int ScoreLevelIcon = 3;

		public const int ResultTipsText = 4;

		public const int ProgressFill = 5;

		public const int DescText = 6;
	}

	private enum EMechaScoreRank
	{
		B,
		A,
		S
	}

	private const float DISPLAY_DURATION_MILLISECONDS = 5000f;

	private const string SCORE_BG_B = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreBgB.SP_MechStuntScoreBgB";

	private const string SCORE_BG_A = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreBgA.SP_MechStuntScoreBgA";

	private const string SCORE_BG_S = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreBgS.SP_MechStuntScoreBgS";

	private const string FINISHED_BG_B = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntFinishedBgB.T_MechStuntFinishedBgB";

	private const string FINISHED_BG_A = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntFinishedBgA.T_MechStuntFinishedBgA";

	private const string FINISHED_BG_S = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntFinishedBgS.T_MechStuntFinishedBgS";

	private const string SCORE_ICON_B = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreB.SP_MechStuntScoreB";

	private const string SCORE_ICON_A = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreA.SP_MechStuntScoreA";

	private const string SCORE_ICON_S = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreS.SP_MechStuntScoreS";

	private const string BG_TEXT_COLOR_B = "45D77FFF";

	private const string BG_TEXT_COLOR_A = "63D0E5FF";

	private const string BG_TEXT_COLOR_S = "E4CA6AFF";

	private bool HasReportedResult;

	private int IncId = -1;

	private bool IsCountingDown;

	private double DisplayDeadlineMs;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (!(OpenParam is MechaScoreFinishFloatTipsParam mechaScoreFinishFloatTipsParam))
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道评分UI:打开参数无效", default(ReadOnlySpan<(string, object)>));
			CloseMe();
			return;
		}
		IncId = mechaScoreFinishFloatTipsParam.IncId;
		EMechaScoreRank rank = GetRank(mechaScoreFinishFloatTipsParam);
		UiViewSequence.StartSequenceName = ((rank == EMechaScoreRank.S) ? "Success" : "Start");
		ApplyRankVisuals(rank);
		GetSprite(5).SetFillAmount(1f);
		DisplayDeadlineMs = Time.Instance.FlowTime + 5000.0;
		IsCountingDown = true;
	}

	protected override void OnTick(float delta)
	{
		if (IsCountingDown && !(Time.Instance.TimeDilation <= 0f) && !(Time.Instance.FlowTimeDilation <= 0f))
		{
			float num = (float)Math.Max(DisplayDeadlineMs - Time.Instance.FlowTime, 0.0);
			GetSprite(5).SetFillAmount(num / 5000f);
			if (!(num > 0f))
			{
				IsCountingDown = false;
				CloseMe();
			}
		}
	}

	protected override void OnAfterDestroy()
	{
		if (!HasReportedResult && IncId >= 0)
		{
			HasReportedResult = true;
			GeneralLogicTreeController.Instance.OpenSystemBoardResultRequest(0, IncId);
		}
	}

	private static EMechaScoreRank GetRank(MechaScoreFinishFloatTipsParam param)
	{
		if (param.Score >= param.RankS)
		{
			return EMechaScoreRank.S;
		}
		if (param.Score < param.RankA)
		{
			return EMechaScoreRank.B;
		}
		return EMechaScoreRank.A;
	}

	private void ApplyRankVisuals(EMechaScoreRank rank)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		var (path, path2, path3, text) = rank switch
		{
			EMechaScoreRank.S => ("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreBgS.SP_MechStuntScoreBgS", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntFinishedBgS.T_MechStuntFinishedBgS", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreS.SP_MechStuntScoreS", "E4CA6AFF"), 
			EMechaScoreRank.A => ("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreBgA.SP_MechStuntScoreBgA", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntFinishedBgA.T_MechStuntFinishedBgA", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreA.SP_MechStuntScoreA", "63D0E5FF"), 
			_ => ("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreBgB.SP_MechStuntScoreBgB", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/MechStunt/T_MechStuntFinishedBgB.T_MechStuntFinishedBgB", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity40/MechStunt/SP_MechStuntScoreB.SP_MechStuntScoreB", "45D77FFF"), 
		};
		SetSpriteByPath(path, GetSprite(0), setSize: false);
		SetTextureByPath(path2, GetTexture(1));
		SetSpriteByPath(path3, GetSprite(3), setSize: false);
		((UUIItem)GetTexture(2)).SetColor(FColor.FromHex(text));
	}
}

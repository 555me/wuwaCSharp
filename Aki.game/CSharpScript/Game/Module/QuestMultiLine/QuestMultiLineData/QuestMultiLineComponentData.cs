using System;
using Aki.Config;

namespace CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;

public class QuestMultiLineComponentData
{
	private readonly Nullable Config;

	public int Id
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.Id;
		}
	}

	public Nullable Location
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.Location;
		}
	}

	public string TipsTitle
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.TipsTitle;
		}
	}

	public string TipsDesc
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.TipsDesc;
		}
	}

	public int Type
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.Type;
		}
	}

	public int FightingArea
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			IntVector2D value2 = value.Location.Value;
			return value2.X;
		}
	}

	public int StatusType
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.StatusType;
		}
	}

	public string[] ComponentIcon
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.ComponentIcon();
		}
	}

	public string[] MultiPersonAvatar
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.MultiPersonAvatar();
		}
	}

	public string TipsArea
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.TipsArea;
		}
	}

	public string TipsStatusDesc
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.TipsStatusDesc;
		}
	}

	public int[] BranchFinishQuestNode
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.BranchFinishQuestNode();
		}
	}

	public string OnGoingDesc
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.OnGoingDesc;
		}
	}

	public string ComponentQualityFrame
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.ComponentQualityFrame;
		}
	}

	public string ComponentQualityFrameHold
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.ComponentQualityFrameHold;
		}
	}

	public string HeadIconBgInTip
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.HeadIconBgInTip;
		}
	}

	public string TipsQualityBg
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.TipsQualityBg;
		}
	}

	public IntVector2D[] AnimMovePoint
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.AnimMovePoint();
		}
	}

	public int MoveSpeed
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.MoveSpeed;
		}
	}

	public int PathSpeed
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.PathSpeed;
		}
	}

	public string HeadLoopEffect
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimeComponentConfig value = Config.Value;
			return value.HeadLoopEffect;
		}
	}

	public QuestMultiLineComponentData(int configId)
	{
		Config = QuestMultiLineConfig.GetComponentConfigById(configId);
	}
}

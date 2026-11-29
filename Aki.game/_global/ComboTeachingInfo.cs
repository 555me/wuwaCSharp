using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;

public class ComboTeachingInfo : IComboTeachingInfo
{
	public int Index { get; set; }

	public ComboTeaching Config
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float HoldTotalTime { get; set; }

	public float SuccessDelay { get; set; }

	public TimerHandle? SuccessHandle { get; set; }

	public BaseCheckCondition SuccessCondition { get; set; }

	public List<BaseCheckCondition> FailUpdateCondition { get; set; } = new List<BaseCheckCondition>();

	public float FailDelay { get; set; }

	public TimerHandle? FailHandle { get; set; }

	public List<BaseCheckCondition> FailEventCondition { get; set; } = new List<BaseCheckCondition>();

	public bool IsEmit { get; set; }

	public bool IsHoldAction { get; set; }

	public bool IsShowTag { get; set; }

	public string ActionInfo { get; set; } = "";

	public int? DisplaySkillId { get; set; }

	public int BackgroundNodeCount { get; set; } = 1;

	public bool NeedTickSummon { get; set; }
}

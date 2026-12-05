using System.Runtime.CompilerServices;
using UnrealEngine;

public class TDPlayerDefine
{
	public enum ESkillType
	{
		KscSkill,
		MontageSkill
	}

	public enum EFollowerState
	{
		None,
		InCD,
		CDReady
	}

	public interface ISkill
	{
		ESkillType SkillType { get; set; }

		int SkillId { get; set; }

		float Time { get; set; }

		int ChargeCueId { get; set; }

		int ChargeFullCueId { get; set; }

		string PsFeedback { get; set; }

		EKSC_OperateType OperateType { get; set; }
	}

	public class Skill : ISkill
	{
		public ESkillType SkillType { get; set; }

		public int SkillId { get; set; }

		public float Time { get; set; }

		public int ChargeCueId { get; set; }

		public int ChargeFullCueId { get; set; }

		public string PsFeedback { get; set; } = "";

		public EKSC_OperateType OperateType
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
	}
}

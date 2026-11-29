using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;

public class ExploreToolResponse : IExploreToolResponse
{
	public ERouletteExploreId PhantomSkillId { get; set; }

	public OneOf<AddTemporaryTeleportResponse, AddTreasureBoxSlotResponse, CheckUseSoundBoxSkillResponse, UseSoundBoxSkillResponse> Content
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

	public ErrorCode GetErrorCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		return Content.Match<ErrorCode>((Func<AddTemporaryTeleportResponse, ErrorCode>)((AddTemporaryTeleportResponse t1) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return t1.Code;
		}), (Func<AddTreasureBoxSlotResponse, ErrorCode>)((AddTreasureBoxSlotResponse t2) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return t2.Code;
		}), (Func<CheckUseSoundBoxSkillResponse, ErrorCode>)((CheckUseSoundBoxSkillResponse t3) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return t3.Code;
		}), (Func<UseSoundBoxSkillResponse, ErrorCode>)((UseSoundBoxSkillResponse t4) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return t4.Code;
		}));
	}
}

using System.Collections.Generic;

public class PhantomDiscardLockPlanReport : PlayerCommonLogData
{
	public int i_suit_id;

	public int i_success;

	public int i_type;

	public int i_if_finish;

	public List<PhantomDiscardPlanPlanLogData>? o_setting_plan;

	public override string event_id { get; set; } = "1845";
}

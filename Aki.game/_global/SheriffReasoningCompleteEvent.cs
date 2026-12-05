using System.Collections.Generic;

public class SheriffReasoningCompleteEvent : PlayerCommonLogData
{
	public int i_quest_id;

	public int i_question_id;

	public int i_result_id;

	public List<int>? o_clue_id;

	public override string event_id { get; set; } = "1920";
}

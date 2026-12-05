using System.Collections.Generic;

public class BabelTowerEnterSelectionLogEvent : PlayerCommonLogData
{
	public string s_trace_id = "";

	public string s_battle_id = "";

	public bool s_buff_selection;

	public string s_debuff_selection = "";

	public List<BuffSelectionData> o_buff_selection = new List<BuffSelectionData>();

	public List<DeBuffSelectionData> o_debuff_selection = new List<DeBuffSelectionData>();

	public override string event_id { get; set; } = "1933";
}

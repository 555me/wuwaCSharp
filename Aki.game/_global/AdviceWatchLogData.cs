using System.Collections.Generic;

public class AdviceWatchLogData : PlayerCommonLogData
{
	public string l_advice_id = " ";

	public List<LogAdviceData> o_content;

	public int i_creator_id;

	public float f_pos_x;

	public float f_pos_y;

	public float f_pos_z;

	public int i_area_id;

	public int i_father_area_id;

	public int i_expression;

	public int i_motion;

	public override string event_id { get; set; } = "1008";
}

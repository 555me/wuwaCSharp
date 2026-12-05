public class QuestDiscoverLogData : PlayerCommonLogData
{
	public int i_quest_id;

	public int i_quest_type;

	public int i_icon_distance;

	public int i_area_id;

	public int i_father_area_id;

	public float f_pos_x;

	public float f_pos_y;

	public float f_pos_z;

	public override string event_id { get; set; } = "1007";
}

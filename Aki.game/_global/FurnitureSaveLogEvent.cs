using System.Collections.Generic;

public class FurnitureSaveLogEvent : PlayerCommonLogData
{
	public int i_area_id;

	public List<FurniturePlaceLogData>? o_old_place;

	public List<FurniturePlaceLogData>? o_new_place;

	public List<FurniturePlaceDiffLogData>? o_diff;

	public int i_old_atmosphere;

	public int i_new_atmosphere;

	public int i_is_save;

	public string s_trace_id = "";

	public override string event_id { get; set; } = "1836";
}

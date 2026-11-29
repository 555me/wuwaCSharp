using System.Collections.Generic;

public class SubPackageKeySubPackageLogEvent : CommonLogData
{
	public int i_download_time;

	public int i_download_status;

	public List<int> o_phantoms = new List<int>();

	public override string event_id { get; set; } = "1705";
}

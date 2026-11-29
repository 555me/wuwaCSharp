using System.Collections.Generic;

public class LoginProcessLink : CommonLogData
{
	public string s_trace_id = "";

	public string s_user_id = "";

	public string s_user_name = "";

	public string s_login_step = "";

	public string s_app_version = "";

	public string s_launcher_version = "";

	public string s_resource_version = "";

	public string s_client_version = "";

	public int i_error_code;

	public string s_cpu_info = "";

	public string s_device_info = "";

	public string s_driver_date = "";

	public string s_device_id = "";

	public string s_command_line = "";

	public string s_os = "";

	public string s_os_version = "";

	public List<KuroConfigMonitorData> o_ini_info;

	public string s_selected_udp_host = "";

	public bool b_udp_host_pick_by_detection;

	public int i_connect_family;

	public int i_udp_port;

	public string s_resolved_ip = "";

	public string s_ping_results = "";

	public string s_ping_gar_results = "";

	public int s_quality_version;

	public override string event_id { get; set; } = "18000";
}

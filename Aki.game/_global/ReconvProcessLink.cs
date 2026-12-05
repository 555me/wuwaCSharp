public class ReconvProcessLink : CommonLogData
{
	public string s_trace_id = "";

	public string s_player_id = "";

	public string s_user_id = "";

	public string s_user_name = "";

	public string s_reconv_step = "";

	public string s_app_version = "";

	public string s_launcher_version = "";

	public string s_resource_version = "";

	public string s_client_version = "";

	public int i_error_code;

	public override string event_id { get; set; } = "18001";
}

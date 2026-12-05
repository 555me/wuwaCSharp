public class MessageDecodeData : CommonLogData
{
	public uint i_kcp_conv;

	public int i_seq_no;

	public int i_message_id;

	public int i_crc;

	public int i_error_code;

	public string s_channel_id = string.Empty;

	public string s_client_ip = string.Empty;

	public string s_before_hexdump = string.Empty;

	public string s_after_hexdump = string.Empty;

	public override string event_id { get; set; } = "1022";
}

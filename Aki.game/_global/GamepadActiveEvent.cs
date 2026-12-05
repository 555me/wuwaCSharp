public class GamepadActiveEvent : PlayerCommonLogData
{
	public int i_gamepad_count;

	public float i_gamepad_time;

	public string s_suit_name = "";

	public override string event_id { get; set; } = "1050";
}

public class OnOpenGiftPackageDetailsViewLogEvent : PlayerCommonLogData
{
	public int i_id;

	public int i_shop_id;

	public int i_tab_id;

	public int i_buy_through_third_party;

	public int i_position_id;

	public override string event_id { get; set; } = "1828";
}

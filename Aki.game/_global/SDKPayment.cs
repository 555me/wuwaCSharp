public class SDKPayment : ISDKPayment
{
	public string product_id { get; set; }

	public string cpOrderId { get; set; }

	public string price { get; set; }

	public string goodsName { get; set; }

	public string goodsDesc { get; set; }

	public string? extraParams { get; set; }

	public string? callbackUrl { get; set; }

	public string currency { get; set; }
}

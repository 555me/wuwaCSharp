public interface ISDKPayment
{
	string product_id { get; set; }

	string cpOrderId { get; set; }

	string price { get; set; }

	string goodsName { get; set; }

	string goodsDesc { get; set; }

	string? extraParams { get; set; }

	string? callbackUrl { get; set; }

	string currency { get; set; }
}

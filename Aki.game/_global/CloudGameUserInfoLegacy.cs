public class CloudGameUserInfoLegacy : ICloudGameUserInfoLegacy, ILoginInfo
{
	public string TraceId { get; set; }

	public int LoginCode { get; set; }

	public string Uid { get; set; }

	public string UserName { get; set; }

	public string Token { get; set; }
}

public class CloudGameUserInfo : ICloudGameUserInfo
{
	public LoginInfo LoginInfo { get; set; }

	public string TraceId { get; set; }

	public string Platform { get; set; }

	public float Fps { get; set; }

	public float Dpi { get; set; }

	public ResolutionInfo DeviceResolution { get; set; }

	public ResolutionInfo ScreenResolution { get; set; }

	public string ServerTag { get; set; }

	public string Device { get; set; }
}

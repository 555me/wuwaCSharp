public interface ICloudGameUserInfo
{
	LoginInfo LoginInfo { get; set; }

	string TraceId { get; set; }

	string Platform { get; set; }

	float Fps { get; set; }

	float Dpi { get; set; }

	ResolutionInfo DeviceResolution { get; set; }

	ResolutionInfo ScreenResolution { get; set; }

	string ServerTag { get; set; }

	string Device { get; set; }
}

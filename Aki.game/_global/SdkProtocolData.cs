public class SdkProtocolData
{
	public string Url = "";

	public string Title = "";

	public static SdkProtocolData Create(string url, string title)
	{
		return new SdkProtocolData
		{
			Url = url,
			Title = title
		};
	}
}

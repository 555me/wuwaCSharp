public readonly struct WebViewOpenSource
{
	public EWebViewOpenSource Type { get; }

	public int Id { get; }

	public static WebViewOpenSource Default => default;

	public static WebViewOpenSource Notice => new WebViewOpenSource(EWebViewOpenSource.Notice);

	public static WebViewOpenSource GameIntroduction => new WebViewOpenSource(EWebViewOpenSource.GameIntroduction);

	public static WebViewOpenSource GachaRecord => new WebViewOpenSource(EWebViewOpenSource.GachaRecord);

	public static WebViewOpenSource AdvanceNotice => new WebViewOpenSource(EWebViewOpenSource.AdvanceNotice);

	public static WebViewOpenSource InviteNewbie => new WebViewOpenSource(EWebViewOpenSource.InviteNewbie);

	public static WebViewOpenSource Feedback => new WebViewOpenSource(EWebViewOpenSource.Feedback);

	private WebViewOpenSource(EWebViewOpenSource type, int id = 0)
	{
		Type = type;
		Id = id;
	}

	public static WebViewOpenSource H5Activity(int id)
	{
		return new WebViewOpenSource(EWebViewOpenSource.H5Activity, id);
	}
}

using System;

public class SdkPayProductInformationViewData
{
	public string ProductName = "";

	public string ContentName = "";

	public string ProductId = "";

	public Action<string> OnClickConfirmBtn = (string productId) =>
	{
	};

	public static SdkPayProductInformationViewData Create(string? productName, string? contentName, string? productId, Action<string> onClickConfirmBtn)
	{
		return new SdkPayProductInformationViewData
		{
			ProductName = (productName ?? ""),
			ContentName = (contentName ?? ""),
			ProductId = (productId ?? ""),
			OnClickConfirmBtn = onClickConfirmBtn
		};
	}
}

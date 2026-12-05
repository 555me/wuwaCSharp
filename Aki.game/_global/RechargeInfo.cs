public class RechargeInfo
{
	public int PayId;

	public string Amount = "";

	public string ProductId = "";

	public void Init(int payId, string amount, string productId)
	{
		PayId = payId;
		Amount = amount;
		ProductId = productId;
	}
}

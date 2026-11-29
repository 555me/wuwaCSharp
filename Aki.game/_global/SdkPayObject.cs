public class SdkPayObject : ISDKPayObject
{
	public ISDKPayment? OrderInfo { get; set; }

	public ISDKPayRole? RoleInfo { get; set; }
}

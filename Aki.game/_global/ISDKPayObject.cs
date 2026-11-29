public interface ISDKPayObject
{
	ISDKPayment? OrderInfo { get; set; }

	ISDKPayRole? RoleInfo { get; set; }
}

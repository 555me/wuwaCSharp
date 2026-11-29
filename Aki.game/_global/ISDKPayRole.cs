public interface ISDKPayRole
{
	string serverId { get; set; }

	string serverName { get; set; }

	string roleId { get; set; }

	string roleName { get; set; }

	string roleLevel { get; set; }

	string vipLevel { get; set; }

	int setBalanceLevelOne { get; set; }

	int setBalanceLevelTwo { get; set; }

	string partyName { get; set; }
}

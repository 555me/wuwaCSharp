using System.Collections.Generic;

public class Spring25MainViewData
{
	public required string TitleTextId;

	public required string InviteRemainCount;

	public required Dictionary<ESpring25RoleType, bool> CharacterInvitedMap;

	public ESpring25RoleType? NewRoleType;
}

using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public interface IRoleDevelopSettlementJumpData
{
	bool CanShow { get; set; }

	int RoleId { get; set; }

	string RoleIconPath { get; set; }

	List<int> MatchedItemIds { get; set; }

	List<int> NeedCheckItemIds { get; set; }

	ERoleDevelopSettlementSourceDungeonType SourceDungeonType { get; set; }
}

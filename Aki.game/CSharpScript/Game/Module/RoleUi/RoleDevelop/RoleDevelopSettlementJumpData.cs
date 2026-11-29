using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevelopSettlementJumpData : IRoleDevelopSettlementJumpData
{
	public bool CanShow { get; set; }

	public int RoleId { get; set; }

	public string RoleIconPath { get; set; }

	public List<int> MatchedItemIds { get; set; }

	public List<int> NeedCheckItemIds { get; set; }

	public ERoleDevelopSettlementSourceDungeonType SourceDungeonType { get; set; }
}

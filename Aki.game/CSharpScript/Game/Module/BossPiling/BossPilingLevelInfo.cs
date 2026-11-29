using System.Collections.Generic;

namespace CSharpScript.Game.Module.BossPiling;

public class BossPilingLevelInfo : IBossPilingLevelInfo
{
	public int Id { get; set; }

	public int UnlockTime { get; set; }

	public int BossHp { get; set; }

	public List<int> SelectedRoleIds { get; set; }

	public List<int> SelectedTagBranchIds { get; set; }

	public bool IsUnlock { get; set; }
}

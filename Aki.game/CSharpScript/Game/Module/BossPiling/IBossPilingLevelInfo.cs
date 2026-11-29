using System.Collections.Generic;

namespace CSharpScript.Game.Module.BossPiling;

public interface IBossPilingLevelInfo
{
	int Id { get; set; }

	int UnlockTime { get; set; }

	int BossHp { get; set; }

	List<int> SelectedRoleIds { get; set; }

	List<int> SelectedTagBranchIds { get; set; }

	bool IsUnlock { get; set; }
}

using System.Collections.Generic;
using System.Reflection;

[Obfuscation]
public class QuestReviewRecallLocalState
{
	public Dictionary<int, bool> NodeRedDot = new Dictionary<int, bool>();

	public Dictionary<int, bool> NodeUnlockAnim = new Dictionary<int, bool>();

	public Dictionary<int, bool> LineUnlockAnim = new Dictionary<int, bool>();

	public Dictionary<int, bool> LineDestroyAnim = new Dictionary<int, bool>();

	public Dictionary<int, bool> TabUnlockAnim = new Dictionary<int, bool>();

	public bool MainViewEntryAnim = true;

	public bool HasFused;

	public bool NewLineHasFused;
}

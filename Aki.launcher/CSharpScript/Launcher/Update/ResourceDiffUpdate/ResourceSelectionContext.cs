using System.Collections.Generic;
using CSharpScript.Launcher.Ui.HotFix;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate;

public class ResourceSelectionContext
{
	public List<int> ActiveQuestIds = new List<int>();

	public readonly HashSet<int> FinishedQuests = new HashSet<int>();

	public List<int> CurrentBlockIds = new List<int>();

	public int Gender = -1;

	public List<ResourcePackagePositionData> Positions = new List<ResourcePackagePositionData>();
}

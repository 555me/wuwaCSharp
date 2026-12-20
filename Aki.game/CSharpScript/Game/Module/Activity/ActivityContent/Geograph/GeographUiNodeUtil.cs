using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public static class GeographUiNodeUtil
{
	public static bool HasSequence(UUIItem? root, string sequenceName)
	{
		if (root != null && root.LevelSequences != null)
		{
			return root.LevelSequences.Contains(sequenceName);
		}
		return false;
	}
}

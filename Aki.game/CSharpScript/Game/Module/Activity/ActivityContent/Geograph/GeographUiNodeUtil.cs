using System;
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

	public static UUIItem? FindByName(UUIItem? root, string displayName)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (root == null)
		{
			return null;
		}
		if (root.GetDisplayName() == displayName)
		{
			return root;
		}
		Enumerator<UUIItem> enumerator = root.GetAttachUIChildren().GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UUIItem val = FindByName(enumerator.Current, displayName);
				if (val != null)
				{
					return val;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return null;
	}
}

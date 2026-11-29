using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;

public class RestoreReport
{
	public readonly List<int> FailedUids = new List<int>();

	public bool HasFailure => FailedUids.Count > 0;
}

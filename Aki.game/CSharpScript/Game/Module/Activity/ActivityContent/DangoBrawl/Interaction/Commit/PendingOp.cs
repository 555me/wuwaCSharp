using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;

internal class PendingOp
{
	public int SourceUid;

	public Func<DangoBrawlBagOpInfo[]> BuildOp;
}

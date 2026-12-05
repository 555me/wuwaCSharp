using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Letter;

public class LetterBackupDisplayViewOpenParam : ILetterBackupDisplayViewOpenParam
{
	public required int LetterId { get; set; }

	public IReadOnlyList<ITalkItem>? Items { get; set; }

	public ELetterStyle? LetterStyle { get; set; }
}

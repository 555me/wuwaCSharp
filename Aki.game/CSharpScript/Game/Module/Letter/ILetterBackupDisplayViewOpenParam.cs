using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Letter;

public interface ILetterBackupDisplayViewOpenParam
{
	int LetterId { get; set; }

	IReadOnlyList<ITalkItem>? Items { get; set; }

	ELetterStyle? LetterStyle { get; set; }
}

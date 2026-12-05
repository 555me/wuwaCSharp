using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDaemonHackT
{
	public ESimpleGameplayType Type { get; set; }

	public List<int> Ids { get; set; }

	public bool FinishOnClose { get; set; }

	public byte NullMask { get; set; }

	public IDaemonHackT()
	{
		Type = ESimpleGameplayType.Cipher;
		Ids = null;
		FinishOnClose = false;
		NullMask = 0;
	}
}

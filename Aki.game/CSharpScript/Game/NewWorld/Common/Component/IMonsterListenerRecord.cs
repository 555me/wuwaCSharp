using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.Common.Component;

internal class IMonsterListenerRecord
{
	public int EmotionId;

	public bool Once;

	public HashSet<int> TagIds = new HashSet<int>();
}

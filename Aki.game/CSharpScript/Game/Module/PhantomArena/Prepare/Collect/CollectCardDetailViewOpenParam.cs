using System;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public class CollectCardDetailViewOpenParam : ICollectCardDetailViewOpenParam
{
	public int CardId { get; set; }

	public int ActivityId { get; set; }

	public Action<int> CallbackOnClose { get; set; }
}

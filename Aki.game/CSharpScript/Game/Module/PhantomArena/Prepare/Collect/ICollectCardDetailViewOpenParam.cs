using System;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public interface ICollectCardDetailViewOpenParam
{
	int CardId { get; set; }

	int ActivityId { get; set; }

	Action<int> CallbackOnClose { get; set; }
}

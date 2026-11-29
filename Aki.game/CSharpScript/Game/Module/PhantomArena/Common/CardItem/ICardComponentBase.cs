using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem;

public interface ICardComponentBase
{
	UniTask CreateByActorAsync(AActor actor, object? parameters = null, bool usePool = false);

	UniTask CreateByResourceIdAsync(string resourceId, UUIItem? parentItem = null, bool usePool = false);
}

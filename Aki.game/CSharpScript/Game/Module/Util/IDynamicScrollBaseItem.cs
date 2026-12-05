using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public interface IDynamicScrollBaseItem<TData>
{
	FVector2D GetItemSize(TData data);

	UniTask Init(UUIItem actor);

	void ClearItem();
}

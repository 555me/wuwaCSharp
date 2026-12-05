using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public interface IDynamicScrollItem<TData>
{
	bool SkipDestroyActor { set; }

	AUIBaseActor? GetUsingItem(TData data);

	void Update(TData data, int index);

	UniTask Init(UUIItem actor);

	void ClearItem();

	void SetUiActive(bool visibility);
}

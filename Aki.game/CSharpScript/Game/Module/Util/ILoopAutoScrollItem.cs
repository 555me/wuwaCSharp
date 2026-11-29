using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public interface ILoopAutoScrollItem<in TData>
{
	void Refresh(TData data)
	{
	}

	UniTask RefreshAsync(TData data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	UniTask CreateByActorAsync(AActor actor);

	UUIItem GetRootItem();
}

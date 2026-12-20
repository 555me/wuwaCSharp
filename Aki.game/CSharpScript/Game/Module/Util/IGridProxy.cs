using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public interface IGridProxy
{
	IScrollViewDelegate? ScrollViewDelegate { get; set; }

	int GridIndex { get; set; }

	int DisplayIndex { get; set; }

	void Clear();

	void OnSelected(bool fireEvent);

	void OnDeselected(bool fireEvent);

	void CreateThenShowByActor(AActor actor, object? parameters = null);

	UniTask CreateThenShowByActorAsync(AActor actor, object? parameters = null, bool usePool = false);

	UniTask CreateByActorAsync(AActor actor, object? parameters = null, bool usePool = false);
}
public interface IGridProxy<TData> : IGridProxy
{
	void Refresh(TData data, bool isSelected, int gridIndex)
	{
	}

	UniTask RefreshAsync(TData data, bool isSelected, int gridIndex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	object GetKey(TData data, int gridIndex);
}

using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public interface IDangobrawlInputAdapter
{
	EInputPlatform Platform { get; }

	void Start()
	{
	}

	void Stop()
	{
	}

	void OnTick(float delta);

	UniTask OnPointerClick(EDragSourceKind source, IDangoBrawlDraggableView view, FVector pointerPos);

	UniTask OnPointerBeginDrag(EDragSourceKind source, IDangoBrawlDraggableView view, FVector pointerPos);

	void OnPointerDrag(FVector pointerPos);

	UniTask OnPointerEndDrag(FVector pointerPos);
}

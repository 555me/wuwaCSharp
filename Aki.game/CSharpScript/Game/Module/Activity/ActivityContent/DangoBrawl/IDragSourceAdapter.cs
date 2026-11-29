using Aki.Protocol;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public interface IDragSourceAdapter
{
	EDragSourceKind Kind { get; }

	UniTask<BuildResult?> Build(IDangoBrawlDraggableView sourceView);

	void Cancel(IDragVisual visual, ItemSucAnchor? anchor);

	UniTask<bool> Commit(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor, DangoBrawlBagOpInfo[]? extraOps = null);

	OpSnapshot? ApplyLocal(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor);

	DangoBrawlBagOpInfo[] BuildServerOpInfo(IDragVisual visual, DragTarget target);
}

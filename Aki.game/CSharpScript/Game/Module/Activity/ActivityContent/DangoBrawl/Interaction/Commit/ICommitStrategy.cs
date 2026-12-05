using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;

public interface ICommitStrategy
{
	UniTask<EPlaceResult> Commit(IDragSourceAdapter adapter, IDragVisual visual, DragTarget? target, ItemSucAnchor? anchor);
}

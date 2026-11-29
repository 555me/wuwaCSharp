using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Mode;

public interface IInteractionMode
{
	EInteractionModeKind Kind { get; }

	bool IsActive { get; }

	ICommitStrategy CommitStrategy { get; }

	bool AllowInteract(int configId);

	bool AllowBuyShopSlot();

	bool TryEnter();

	UniTask<bool> TryExit();

	void Discard();

	void EnqueueBagToBench(int uid);
}

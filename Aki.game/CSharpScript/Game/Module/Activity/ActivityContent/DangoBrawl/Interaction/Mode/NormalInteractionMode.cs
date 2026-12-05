using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Mode;

public sealed class NormalInteractionMode : IInteractionMode
{
	private readonly ActivityDangoBrawlData Data;

	private readonly ImmediateCommitStrategy Immediate;

	private bool m_IsActive;

	public EInteractionModeKind Kind => EInteractionModeKind.Normal;

	public bool IsActive => m_IsActive;

	public ICommitStrategy CommitStrategy => Immediate;

	public NormalInteractionMode(ActivityDangoBrawlData data)
	{
		Data = data;
		Immediate = new ImmediateCommitStrategy(data);
	}

	public bool AllowInteract(int configId)
	{
		return true;
	}

	public bool AllowBuyShopSlot()
	{
		return true;
	}

	public bool TryEnter()
	{
		m_IsActive = true;
		return true;
	}

	public UniTask<bool> TryExit()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		m_IsActive = false;
		return UniTask.FromResult<bool>(true);
	}

	public void Discard()
	{
	}

	public void EnqueueBagToBench(int uid)
	{
	}
}

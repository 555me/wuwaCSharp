using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;

public sealed class RevertOperation : IInteractionOperation
{
	public EDangoBrawlOptionType Type => EDangoBrawlOptionType.Revoke;

	public bool CanExecute(in OperationContext ctx)
	{
		return true;
	}

	public UniTask<bool> Execute(in OperationContext ctx)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlModel.Instance?.GetTouchController()?.CancelBlockingInAny();
		return UniTask.FromResult<bool>(true);
	}

	bool IInteractionOperation.CanExecute(in OperationContext ctx)
	{
		return CanExecute(in ctx);
	}

	UniTask<bool> IInteractionOperation.Execute(in OperationContext ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Execute(in ctx);
	}
}

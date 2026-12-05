using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;

public interface IInteractionOperation
{
	EDangoBrawlOptionType Type { get; }

	bool CanExecute(in OperationContext ctx);

	UniTask<bool> Execute(in OperationContext ctx);
}

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class AddScoreCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IAddScoreCommandParams addScoreCommandParams = (IAddScoreCommandParams)@params;
		context.GetLogicContext().GetProxy().AddScore(addScoreCommandParams.Score);
	}
}

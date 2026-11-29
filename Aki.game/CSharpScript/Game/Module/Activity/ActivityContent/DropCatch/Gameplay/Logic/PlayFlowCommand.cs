namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class PlayFlowCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IPlayFlowCommandParams playFlowCommandParams = (IPlayFlowCommandParams)@params;
		context.GetLogicContext().GetProxy().PlayFlow(playFlowCommandParams.FlowId.Split(','));
	}
}

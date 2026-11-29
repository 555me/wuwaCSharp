namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class ShowLeftMsgCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IShowLeftMsgCommandParams showLeftMsgCommandParams = (IShowLeftMsgCommandParams)@params;
		context.GetLogicContext().GetProxy().GetGameplayView()?.ShowMsgView(new IDropCatchGameplayLeftMsgParams
		{
			Type = showLeftMsgCommandParams.Type,
			Icon = showLeftMsgCommandParams.Icon,
			TextId = showLeftMsgCommandParams.TextId,
			Duration = showLeftMsgCommandParams.Duration
		});
	}
}

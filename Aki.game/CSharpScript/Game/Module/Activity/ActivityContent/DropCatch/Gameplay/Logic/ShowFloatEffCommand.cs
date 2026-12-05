namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class ShowFloatEffCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		IShowFloatEffCommandParams showFloatEffCommandParams = (IShowFloatEffCommandParams)@params;
		context.GetLogicContext().GetProxy().GetGameplayView()?.CreateFloatEffView(showFloatEffCommandParams.Icon, showFloatEffCommandParams.Score.HasValue ? new float?(showFloatEffCommandParams.Score.Value * context.GetLogicContext().GetAddScoreRateAttr().GetFinalValue()) : ((float?)null));
	}
}

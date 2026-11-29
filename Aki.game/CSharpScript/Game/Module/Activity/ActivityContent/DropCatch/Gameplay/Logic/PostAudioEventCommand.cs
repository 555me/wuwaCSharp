namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class PostAudioEventCommand : IDropCatchCommand
{
	public void Execute(ICommandContext context, object? @params)
	{
		IPostAudioEventCommandParams postAudioEventCommandParams = (IPostAudioEventCommandParams)@params;
		AudioSystem.Instance.PostEvent(postAudioEventCommandParams.Event);
	}
}

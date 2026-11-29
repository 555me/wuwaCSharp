using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Mode;

public class DangoBrawlInteractionModeCtrl
{
	public NormalInteractionMode Normal { get; }

	public LayerInteractionMode Layer { get; }

	public IInteractionMode Current
	{
		get
		{
			if (!Layer.IsActive)
			{
				return Normal;
			}
			return Layer;
		}
	}

	public DangoBrawlInteractionModeCtrl(ActivityDangoBrawlData data, DropResolver resolver, InteractionStateMachine fsm)
	{
		Normal = new NormalInteractionMode(data);
		Layer = new LayerInteractionMode(data, fsm, resolver);
	}
}

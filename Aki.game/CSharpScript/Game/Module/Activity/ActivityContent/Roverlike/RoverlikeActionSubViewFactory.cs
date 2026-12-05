using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeActionSubViewFactory
{
	public static ERoverActionSubViewType ServerTypeToSubViewType(RoverRogueGainOperateType serverType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)serverType switch
		{
			0 => ERoverActionSubViewType.SelectBlessing, 
			1 => ERoverActionSubViewType.SelectReinforcement, 
			2 => ERoverActionSubViewType.BlessingReinforcement, 
			_ => ERoverActionSubViewType.None, 
		};
	}

	public static RoverlikeActionSubViewBase? CreateSubView(ERoverActionSubViewType type)
	{
		return type switch
		{
			ERoverActionSubViewType.BlessingSuitPreview => (RoverlikeActionSubViewBase?)new RoverlikeSubViewBlessingSuitPreview(), 
			ERoverActionSubViewType.BlessingSuitSelect => new RoverlikeSubViewBlessingSuitSelect(), 
			ERoverActionSubViewType.SelectBlessing => new RoverlikeSubViewSelectBlessing(), 
			ERoverActionSubViewType.SelectReinforcement => new RoverlikeSubViewSelectReinforcement(), 
			ERoverActionSubViewType.BlessingReinforcement => new RoverlikeSubViewBlessingReinforcement(), 
			ERoverActionSubViewType.SelectEvent => new RoverlikeSubViewEvent(), 
			_ => null, 
		};
	}
}

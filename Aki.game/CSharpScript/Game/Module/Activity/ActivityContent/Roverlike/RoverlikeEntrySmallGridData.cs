using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeEntrySmallGridData : IRoverlikeEntrySmallGridData
{
	public int ConfigId { get; set; }

	public RoverRogueGainDataType Type
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public RoverlikeEntrySmallGridData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Type = (RoverRogueGainDataType)1;
		base._002Ector();
	}
}

using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGainEntry
{
	public RoverRogueGainDataType Type;

	public int ConfigId;

	public int IncId;

	protected int ItemRemainingRoomsInternal;

	public int ItemRemainingRooms
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)Type == 4)
			{
				return ItemRemainingRoomsInternal;
			}
			return 0;
		}
	}

	public RoverlikeGainEntry()
	{
	}

	public RoverlikeGainEntry(RoverRogueGainEntry proto)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Type = proto.Type;
		ConfigId = proto.ConfigId;
		IncId = proto.IncId;
		ItemRemainingRoomsInternal = proto.ItemRemainingRooms;
	}

	public static RoverlikeGainEntry Create(RoverRogueGainDataType type, int configId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return new RoverlikeGainEntry
		{
			Type = type,
			ConfigId = configId
		};
	}
}

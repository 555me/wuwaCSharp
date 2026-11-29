using UnrealEngine;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class PlayerMarkCreateInfo : MarkCreateInfo
{
	public int PlayerId;

	public int PlayerIndex;

	public FVector Position;

	public int MapId;

	public PlayerMarkCreateInfo(int playerId, int playerIndex, FVector position, int mapId)
		: base(EMarkCreateType.PlayerMark)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		PlayerId = playerId;
		PlayerIndex = playerIndex;
		Position = position;
		MapId = mapId;
	}
}

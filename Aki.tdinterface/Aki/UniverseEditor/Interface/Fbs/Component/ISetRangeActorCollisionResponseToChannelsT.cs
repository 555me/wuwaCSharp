namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISetRangeActorCollisionResponseToChannelsT
{
	public ECollisionChannelType CollisionChannelType { get; set; }

	public ECollisionResponseType CollisionResponseType { get; set; }

	public ISetRangeActorCollisionResponseToChannelsT()
	{
		CollisionChannelType = ECollisionChannelType.WorldStatic;
		CollisionResponseType = ECollisionResponseType.Ignore;
	}
}

using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISetRangeActorCollisionResponseToChannels
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISetRangeActorCollisionResponseToChannels Instance;

	public virtual ECollisionChannelType CollisionChannelType => (ECollisionChannelType)Instance.CollisionChannelType;

	public virtual ECollisionResponseType CollisionResponseType => (ECollisionResponseType)Instance.CollisionResponseType;

	public static ISetRangeActorCollisionResponseToChannels Create(Aki.UniverseEditor.Interface.Fbs.Component.ISetRangeActorCollisionResponseToChannels? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetRangeActorCollisionResponseToChannels
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechaRailParkourRailStuntInteract : IMechaRailParkourInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechaRailParkourRailStuntInteract Instance;

	public override EMechaRailParkourInteractType Type => (EMechaRailParkourInteractType)Instance.Type;

	public virtual int? NewRailEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.NewRailEntityId;
		}
	}

	public static IMechaRailParkourRailStuntInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechaRailParkourRailStuntInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaRailParkourRailStuntInteract
		{
			Instance = instance.Value
		};
	}
}

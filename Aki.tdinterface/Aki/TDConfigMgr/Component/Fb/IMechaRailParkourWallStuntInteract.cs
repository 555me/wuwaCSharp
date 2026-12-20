using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechaRailParkourWallStuntInteract : IMechaRailParkourInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechaRailParkourWallStuntInteract Instance;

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

	public static IMechaRailParkourWallStuntInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechaRailParkourWallStuntInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaRailParkourWallStuntInteract
		{
			Instance = instance.Value
		};
	}
}

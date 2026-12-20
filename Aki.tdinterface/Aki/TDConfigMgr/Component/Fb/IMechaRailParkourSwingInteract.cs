using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechaRailParkourSwingInteract : IMechaRailParkourInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechaRailParkourSwingInteract Instance;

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

	public static IMechaRailParkourSwingInteract Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechaRailParkourSwingInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaRailParkourSwingInteract
		{
			Instance = instance.Value
		};
	}
}

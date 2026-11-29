using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFoxPickUp : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFoxPickUp Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int DataTableIndex => Instance.DataTableIndex;

	public virtual bool? MouthOpen
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MouthOpen;
		}
	}

	public static IFoxPickUp Create(Aki.UniverseEditor.Interface.Fbs.Action.IFoxPickUp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFoxPickUp
		{
			Instance = instance.Value
		};
	}
}

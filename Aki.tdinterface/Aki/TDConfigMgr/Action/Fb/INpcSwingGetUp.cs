using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcSwingGetUp : INpcLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcSwingGetUp Instance;

	public override ENpcLeisureInteract Type => (ENpcLeisureInteract)Instance.Type;

	public override bool? KeepState
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.KeepState;
		}
	}

	public virtual int TargetNpcId => Instance.TargetNpcId;

	public static INpcSwingGetUp Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcSwingGetUp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcSwingGetUp
		{
			Instance = instance.Value
		};
	}
}

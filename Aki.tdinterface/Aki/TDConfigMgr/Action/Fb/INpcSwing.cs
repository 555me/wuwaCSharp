using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcSwing : INpcLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcSwing Instance;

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

	public virtual string SwingDa => Instance.SwingDa;

	public virtual int EntityId => Instance.EntityId;

	public virtual bool? SkipSitDown
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.SkipSitDown;
		}
	}

	public static INpcSwing Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcSwing? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcSwing
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDragInteractPointInteraction : IInteractPointInteraction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDragInteractPointInteraction Instance;

	public override EInteractPointInteractionType Type => (EInteractPointInteractionType)Instance.Type;

	public virtual int DragItemTag => Instance.DragItemTag;

	public virtual float? CheckDistance
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.CheckDistance;
		}
	}

	public static IDragInteractPointInteraction Create(Aki.UniverseEditor.Interface.Fbs.Action.IDragInteractPointInteraction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDragInteractPointInteraction
		{
			Instance = instance.Value
		};
	}
}

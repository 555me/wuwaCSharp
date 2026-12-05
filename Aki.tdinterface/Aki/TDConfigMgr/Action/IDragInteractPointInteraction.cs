using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDragInteractPointInteraction : IInteractPointInteraction
{
	protected new Aki.TDConfigMgr.Action.Fb.IDragInteractPointInteraction? FbInstance;

	protected new IDragInteractPointInteraction_SetValue? PocoInterface;

	public override EInteractPointInteractionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractPointInteractionType.Drag;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int DragItemTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DragItemTag;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DragItemTag;
		}
		set
		{
			GetOrCreatePoco().DragItemTag = value;
		}
	}

	public virtual float? CheckDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CheckDistance;
			}
			return PocoInterface?.CheckDistance;
		}
		set
		{
			GetOrCreatePoco().CheckDistance = value;
		}
	}

	private IDragInteractPointInteraction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDragInteractPointInteraction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDragInteractPointInteraction_SetValue());
	}

	public static IDragInteractPointInteraction Create(Aki.TDConfigMgr.Action.Fb.IDragInteractPointInteraction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDragInteractPointInteraction
		{
			FbInstance = instance
		};
	}

	public static IDragInteractPointInteraction CreateFromSetValue(IDragInteractPointInteraction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDragInteractPointInteraction
		{
			PocoInterface = value
		};
	}

	public new IDragInteractPointInteraction_SetValue ToSetValue()
	{
		return new IDragInteractPointInteraction_SetValue
		{
			Type = Type,
			DragItemTag = DragItemTag,
			CheckDistance = CheckDistance
		};
	}
}

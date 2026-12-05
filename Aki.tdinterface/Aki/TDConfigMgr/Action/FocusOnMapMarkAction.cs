using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FocusOnMapMarkAction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FocusOnMapMarkAction? FbInstance;

	protected FocusOnMapMarkAction_SetValue? PocoInterface;

	public virtual IFocusOnMapMark MapMarkType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MapMarkType;
			}
			return PocoInterface?.MapMarkType;
		}
		set
		{
			GetOrCreatePoco().MapMarkType = value;
		}
	}

	private FocusOnMapMarkAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FocusOnMapMarkAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FocusOnMapMarkAction_SetValue());
	}

	public static FocusOnMapMarkAction Create(Aki.TDConfigMgr.Action.Fb.FocusOnMapMarkAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FocusOnMapMarkAction
		{
			FbInstance = instance
		};
	}

	public static FocusOnMapMarkAction CreateFromSetValue(FocusOnMapMarkAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FocusOnMapMarkAction
		{
			PocoInterface = value
		};
	}

	public FocusOnMapMarkAction_SetValue ToSetValue()
	{
		return new FocusOnMapMarkAction_SetValue
		{
			MapMarkType = MapMarkType
		};
	}
}

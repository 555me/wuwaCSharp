using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFocusOnCustomMapMark : IFocusOnMapMark
{
	protected new Aki.TDConfigMgr.Action.Fb.IFocusOnCustomMapMark? FbInstance;

	protected new IFocusOnCustomMapMark_SetValue? PocoInterface;

	public override EMapMarkType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMapMarkType.Custom;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int MarkId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MarkId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MarkId;
		}
		set
		{
			GetOrCreatePoco().MarkId = value;
		}
	}

	private IFocusOnCustomMapMark_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFocusOnCustomMapMark 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFocusOnCustomMapMark_SetValue());
	}

	public static IFocusOnCustomMapMark Create(Aki.TDConfigMgr.Action.Fb.IFocusOnCustomMapMark? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFocusOnCustomMapMark
		{
			FbInstance = instance
		};
	}

	public static IFocusOnCustomMapMark CreateFromSetValue(IFocusOnCustomMapMark_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFocusOnCustomMapMark
		{
			PocoInterface = value
		};
	}

	public new IFocusOnCustomMapMark_SetValue ToSetValue()
	{
		return new IFocusOnCustomMapMark_SetValue
		{
			Type = Type,
			MarkId = MarkId
		};
	}
}

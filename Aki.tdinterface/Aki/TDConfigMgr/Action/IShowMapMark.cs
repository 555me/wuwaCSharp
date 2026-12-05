using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IShowMapMark : ToggleMapMarkState
{
	protected new Aki.TDConfigMgr.Action.Fb.IShowMapMark? FbInstance;

	protected new IShowMapMark_SetValue? PocoInterface;

	public override EMapMarkState Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMapMarkState.Show;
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

	public virtual bool? IsFocusOnFirstShow
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFocusOnFirstShow;
			}
			return PocoInterface?.IsFocusOnFirstShow;
		}
		set
		{
			GetOrCreatePoco().IsFocusOnFirstShow = value;
		}
	}

	private IShowMapMark_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowMapMark 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowMapMark_SetValue());
	}

	public static IShowMapMark Create(Aki.TDConfigMgr.Action.Fb.IShowMapMark? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowMapMark
		{
			FbInstance = instance
		};
	}

	public static IShowMapMark CreateFromSetValue(IShowMapMark_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowMapMark
		{
			PocoInterface = value
		};
	}

	public new IShowMapMark_SetValue ToSetValue()
	{
		return new IShowMapMark_SetValue
		{
			Type = Type,
			MarkId = MarkId,
			IsFocusOnFirstShow = IsFocusOnFirstShow
		};
	}
}

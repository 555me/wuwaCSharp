using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideMapMark : ToggleMapMarkState
{
	protected new Aki.TDConfigMgr.Action.Fb.IHideMapMark? FbInstance;

	protected new IHideMapMark_SetValue? PocoInterface;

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

	private IHideMapMark_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideMapMark 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideMapMark_SetValue());
	}

	public static IHideMapMark Create(Aki.TDConfigMgr.Action.Fb.IHideMapMark? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideMapMark
		{
			FbInstance = instance
		};
	}

	public static IHideMapMark CreateFromSetValue(IHideMapMark_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideMapMark
		{
			PocoInterface = value
		};
	}

	public new IHideMapMark_SetValue ToSetValue()
	{
		return new IHideMapMark_SetValue
		{
			Type = Type,
			MarkId = MarkId
		};
	}
}

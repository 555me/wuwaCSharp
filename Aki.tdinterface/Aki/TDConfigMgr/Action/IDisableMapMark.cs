using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDisableMapMark : ToggleMapMarkState
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableMapMark? FbInstance;

	protected new IDisableMapMark_SetValue? PocoInterface;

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

	private IDisableMapMark_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableMapMark 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableMapMark_SetValue());
	}

	public static IDisableMapMark Create(Aki.TDConfigMgr.Action.Fb.IDisableMapMark? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableMapMark
		{
			FbInstance = instance
		};
	}

	public static IDisableMapMark CreateFromSetValue(IDisableMapMark_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableMapMark
		{
			PocoInterface = value
		};
	}

	public new IDisableMapMark_SetValue ToSetValue()
	{
		return new IDisableMapMark_SetValue
		{
			Type = Type,
			MarkId = MarkId
		};
	}
}

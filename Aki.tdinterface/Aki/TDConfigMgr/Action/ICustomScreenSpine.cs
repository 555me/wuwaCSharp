using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICustomScreenSpine : ICustomScreenTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ICustomScreenSpine? FbInstance;

	protected new ICustomScreenSpine_SetValue? PocoInterface;

	public override ECustomScreenType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECustomScreenType.Spine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int SpineId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpineId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SpineId;
		}
		set
		{
			GetOrCreatePoco().SpineId = value;
		}
	}

	private ICustomScreenSpine_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomScreenSpine 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomScreenSpine_SetValue());
	}

	public static ICustomScreenSpine Create(Aki.TDConfigMgr.Action.Fb.ICustomScreenSpine? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomScreenSpine
		{
			FbInstance = instance
		};
	}

	public static ICustomScreenSpine CreateFromSetValue(ICustomScreenSpine_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomScreenSpine
		{
			PocoInterface = value
		};
	}

	public new ICustomScreenSpine_SetValue ToSetValue()
	{
		return new ICustomScreenSpine_SetValue
		{
			Type = Type,
			SpineId = SpineId
		};
	}
}

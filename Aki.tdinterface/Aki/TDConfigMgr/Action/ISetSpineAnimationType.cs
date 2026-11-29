using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetSpineAnimationType
{
	protected Aki.TDConfigMgr.Action.Fb.ISetSpineAnimationType? FbInstance;

	protected ISetSpineAnimationType_SetValue? PocoInterface;

	public virtual ESetSpineAnimation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetSpineAnimation.Play;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISetSpineAnimationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetSpineAnimationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetSpineAnimationType_SetValue());
	}

	public static ISetSpineAnimationType Create(Aki.TDConfigMgr.Action.Fb.ISetSpineAnimationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetSpineAnimationType
		{
			FbInstance = instance
		};
	}

	public static ISetSpineAnimationType CreateFromSetValue(ISetSpineAnimationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetSpineAnimationType
		{
			PocoInterface = value
		};
	}

	public ISetSpineAnimationType_SetValue ToSetValue()
	{
		return new ISetSpineAnimationType_SetValue
		{
			Type = Type
		};
	}
}

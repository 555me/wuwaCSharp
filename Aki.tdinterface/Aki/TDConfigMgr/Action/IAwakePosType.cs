using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAwakePosType
{
	protected Aki.TDConfigMgr.Action.Fb.IAwakePosType? FbInstance;

	protected IAwakePosType_SetValue? PocoInterface;

	public virtual EAwakePosType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAwakePosType.TransformVar;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAwakePosType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAwakePosType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAwakePosType_SetValue());
	}

	public static IAwakePosType Create(Aki.TDConfigMgr.Action.Fb.IAwakePosType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAwakePosType
		{
			FbInstance = instance
		};
	}

	public static IAwakePosType CreateFromSetValue(IAwakePosType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAwakePosType
		{
			PocoInterface = value
		};
	}

	public IAwakePosType_SetValue ToSetValue()
	{
		return new IAwakePosType_SetValue
		{
			Type = Type
		};
	}
}

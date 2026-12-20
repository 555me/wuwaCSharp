using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPhoneBoardTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.IPhoneBoardTypeBase? FbInstance;

	protected IPhoneBoardTypeBase_SetValue? PocoInterface;

	public virtual EPhoneBoardType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPhoneBoardType.MessageBoard;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPhoneBoardTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPhoneBoardTypeBase_SetValue());
	}

	public static IPhoneBoardTypeBase Create(Aki.TDConfigMgr.Action.Fb.IPhoneBoardTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhoneBoardTypeBase
		{
			FbInstance = instance
		};
	}

	public static IPhoneBoardTypeBase CreateFromSetValue(IPhoneBoardTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhoneBoardTypeBase
		{
			PocoInterface = value
		};
	}

	public IPhoneBoardTypeBase_SetValue ToSetValue()
	{
		return new IPhoneBoardTypeBase_SetValue
		{
			Type = Type
		};
	}
}

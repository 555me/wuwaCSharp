using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInitStateBirth : IInitState
{
	protected new Aki.TDConfigMgr.Component.Fb.IInitStateBirth? FbInstance;

	protected new IInitStateBirth_SetValue? PocoInterface;

	public override EInitStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInitStateType.Birth;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string BirthTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BirthTag;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.BirthTag;
		}
		set
		{
			GetOrCreatePoco().BirthTag = value;
		}
	}

	private IInitStateBirth_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInitStateBirth 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInitStateBirth_SetValue());
	}

	public static IInitStateBirth Create(Aki.TDConfigMgr.Component.Fb.IInitStateBirth? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInitStateBirth
		{
			FbInstance = instance
		};
	}

	public static IInitStateBirth CreateFromSetValue(IInitStateBirth_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInitStateBirth
		{
			PocoInterface = value
		};
	}

	public new IInitStateBirth_SetValue ToSetValue()
	{
		return new IInitStateBirth_SetValue
		{
			Type = Type,
			BirthTag = BirthTag
		};
	}
}

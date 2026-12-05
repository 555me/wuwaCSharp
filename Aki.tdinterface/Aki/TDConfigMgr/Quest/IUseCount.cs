using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IUseCount : IProgressBarLeftType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IUseCount? FbInstance;

	protected new IUseCount_SetValue? PocoInterface;

	public override EProgressBarLeftType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EProgressBarLeftType.UseCount;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IUseCount_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUseCount 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUseCount_SetValue());
	}

	public static IUseCount Create(Aki.TDConfigMgr.Quest.Fb.IUseCount? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUseCount
		{
			FbInstance = instance
		};
	}

	public static IUseCount CreateFromSetValue(IUseCount_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUseCount
		{
			PocoInterface = value
		};
	}

	public new IUseCount_SetValue ToSetValue()
	{
		return new IUseCount_SetValue
		{
			Type = Type
		};
	}
}

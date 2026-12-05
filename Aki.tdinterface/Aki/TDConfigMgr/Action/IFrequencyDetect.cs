using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFrequencyDetect : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IFrequencyDetect? FbInstance;

	protected new IFrequencyDetect_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private IFrequencyDetect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFrequencyDetect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFrequencyDetect_SetValue());
	}

	public static IFrequencyDetect Create(Aki.TDConfigMgr.Action.Fb.IFrequencyDetect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFrequencyDetect
		{
			FbInstance = instance
		};
	}

	public static IFrequencyDetect CreateFromSetValue(IFrequencyDetect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFrequencyDetect
		{
			PocoInterface = value
		};
	}

	public new IFrequencyDetect_SetValue ToSetValue()
	{
		return new IFrequencyDetect_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}

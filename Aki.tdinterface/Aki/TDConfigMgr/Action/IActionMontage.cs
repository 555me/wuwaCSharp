using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActionMontage
{
	protected Aki.TDConfigMgr.Action.Fb.IActionMontage? FbInstance;

	protected IActionMontage_SetValue? PocoInterface;

	public virtual EActionMontageType MontageType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontageType;
			}
			if (PocoInterface == null)
			{
				return EActionMontageType.Normal;
			}
			return PocoInterface.MontageType;
		}
		set
		{
			GetOrCreatePoco().MontageType = value;
		}
	}

	public virtual string Path
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Path;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Path;
		}
		set
		{
			GetOrCreatePoco().Path = value;
		}
	}

	private IActionMontage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActionMontage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActionMontage_SetValue());
	}

	public static IActionMontage Create(Aki.TDConfigMgr.Action.Fb.IActionMontage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActionMontage
		{
			FbInstance = instance
		};
	}

	public static IActionMontage CreateFromSetValue(IActionMontage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActionMontage
		{
			PocoInterface = value
		};
	}

	public IActionMontage_SetValue ToSetValue()
	{
		return new IActionMontage_SetValue
		{
			MontageType = MontageType,
			Path = Path
		};
	}
}

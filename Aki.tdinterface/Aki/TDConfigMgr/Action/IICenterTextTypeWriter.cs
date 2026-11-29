using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IICenterTextTypeWriter : ICenterTextShowType
{
	protected new Aki.TDConfigMgr.Action.Fb.IICenterTextTypeWriter? FbInstance;

	protected new IICenterTextTypeWriter_SetValue? PocoInterface;

	public override ECenterTextShowAnim Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECenterTextShowAnim.ShowAll;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TextCountPerSecond
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextCountPerSecond;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TextCountPerSecond;
		}
		set
		{
			GetOrCreatePoco().TextCountPerSecond = value;
		}
	}

	private IICenterTextTypeWriter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IICenterTextTypeWriter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IICenterTextTypeWriter_SetValue());
	}

	public static IICenterTextTypeWriter Create(Aki.TDConfigMgr.Action.Fb.IICenterTextTypeWriter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IICenterTextTypeWriter
		{
			FbInstance = instance
		};
	}

	public static IICenterTextTypeWriter CreateFromSetValue(IICenterTextTypeWriter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IICenterTextTypeWriter
		{
			PocoInterface = value
		};
	}

	public new IICenterTextTypeWriter_SetValue ToSetValue()
	{
		return new IICenterTextTypeWriter_SetValue
		{
			Type = Type,
			TextCountPerSecond = TextCountPerSecond
		};
	}
}

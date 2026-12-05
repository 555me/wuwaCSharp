using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IQteType
{
	protected Aki.TDConfigMgr.Component.Fb.IQteType? FbInstance;

	protected IQteType_SetValue? PocoInterface;

	public virtual EQteType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EQteType.SingleBtn;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int QteId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QteId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.QteId;
		}
		set
		{
			GetOrCreatePoco().QteId = value;
		}
	}

	private IQteType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQteType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQteType_SetValue());
	}

	public static IQteType Create(Aki.TDConfigMgr.Component.Fb.IQteType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQteType
		{
			FbInstance = instance
		};
	}

	public static IQteType CreateFromSetValue(IQteType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQteType
		{
			PocoInterface = value
		};
	}

	public IQteType_SetValue ToSetValue()
	{
		return new IQteType_SetValue
		{
			Type = Type,
			QteId = QteId
		};
	}
}

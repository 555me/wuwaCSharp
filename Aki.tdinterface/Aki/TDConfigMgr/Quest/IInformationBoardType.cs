using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IInformationBoardType
{
	protected Aki.TDConfigMgr.Quest.Fb.IInformationBoardType? FbInstance;

	protected IInformationBoardType_SetValue? PocoInterface;

	public virtual EInformationBoardType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInformationBoardType.DangoAbyss;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInformationBoardType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInformationBoardType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInformationBoardType_SetValue());
	}

	public static IInformationBoardType Create(Aki.TDConfigMgr.Quest.Fb.IInformationBoardType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInformationBoardType
		{
			FbInstance = instance
		};
	}

	public static IInformationBoardType CreateFromSetValue(IInformationBoardType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInformationBoardType
		{
			PocoInterface = value
		};
	}

	public IInformationBoardType_SetValue ToSetValue()
	{
		return new IInformationBoardType_SetValue
		{
			Type = Type
		};
	}
}

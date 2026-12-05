using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IInformationViewType
{
	protected Aki.TDConfigMgr.Quest.Fb.IInformationViewType? FbInstance;

	protected IInformationViewType_SetValue? PocoInterface;

	public virtual EInformationViewType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInformationViewType.LevelPlay;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInformationViewType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInformationViewType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInformationViewType_SetValue());
	}

	public static IInformationViewType Create(Aki.TDConfigMgr.Quest.Fb.IInformationViewType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInformationViewType
		{
			FbInstance = instance
		};
	}

	public static IInformationViewType CreateFromSetValue(IInformationViewType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInformationViewType
		{
			PocoInterface = value
		};
	}

	public IInformationViewType_SetValue ToSetValue()
	{
		return new IInformationViewType_SetValue
		{
			Type = Type
		};
	}
}

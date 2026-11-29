using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IInformationSubTitle
{
	protected Aki.TDConfigMgr.Quest.Fb.IInformationSubTitle? FbInstance;

	protected IInformationSubTitle_SetValue? PocoInterface;

	public virtual string TidTitle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidTitle;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidTitle;
		}
		set
		{
			GetOrCreatePoco().TidTitle = value;
		}
	}

	public virtual string TidContent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidContent;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidContent;
		}
		set
		{
			GetOrCreatePoco().TidContent = value;
		}
	}

	public virtual string? EdTidTitle
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidTitle;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidTitle = value;
		}
	}

	public virtual string? EdTidContent
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidContent;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidContent = value;
		}
	}

	private IInformationSubTitle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInformationSubTitle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInformationSubTitle_SetValue());
	}

	public static IInformationSubTitle Create(Aki.TDConfigMgr.Quest.Fb.IInformationSubTitle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInformationSubTitle
		{
			FbInstance = instance
		};
	}

	public static IInformationSubTitle CreateFromSetValue(IInformationSubTitle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInformationSubTitle
		{
			PocoInterface = value
		};
	}

	public IInformationSubTitle_SetValue ToSetValue()
	{
		return new IInformationSubTitle_SetValue
		{
			TidTitle = TidTitle,
			TidContent = TidContent,
			EdTidTitle = EdTidTitle,
			EdTidContent = EdTidContent
		};
	}
}

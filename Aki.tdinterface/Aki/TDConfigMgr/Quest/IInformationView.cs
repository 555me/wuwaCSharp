using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IInformationView : IShowUi
{
	protected new Aki.TDConfigMgr.Quest.Fb.IInformationView? FbInstance;

	protected new IInformationView_SetValue? PocoInterface;

	public override EShowUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EShowUiType.All;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int InformationViewId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InformationViewId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.InformationViewId;
		}
		set
		{
			GetOrCreatePoco().InformationViewId = value;
		}
	}

	private IInformationView_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInformationView 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInformationView_SetValue());
	}

	public static IInformationView Create(Aki.TDConfigMgr.Quest.Fb.IInformationView? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInformationView
		{
			FbInstance = instance
		};
	}

	public static IInformationView CreateFromSetValue(IInformationView_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInformationView
		{
			PocoInterface = value
		};
	}

	public new IInformationView_SetValue ToSetValue()
	{
		return new IInformationView_SetValue
		{
			Type = Type,
			InformationViewId = InformationViewId
		};
	}
}

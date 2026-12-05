using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDangoAbyssInformationView : IInformationViewType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDangoAbyssInformationView? FbInstance;

	protected new IDangoAbyssInformationView_SetValue? PocoInterface;

	public override EInformationViewType Type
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

	private IDangoAbyssInformationView_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDangoAbyssInformationView 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDangoAbyssInformationView_SetValue());
	}

	public static IDangoAbyssInformationView Create(Aki.TDConfigMgr.Quest.Fb.IDangoAbyssInformationView? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDangoAbyssInformationView
		{
			FbInstance = instance
		};
	}

	public static IDangoAbyssInformationView CreateFromSetValue(IDangoAbyssInformationView_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDangoAbyssInformationView
		{
			PocoInterface = value
		};
	}

	public new IDangoAbyssInformationView_SetValue ToSetValue()
	{
		return new IDangoAbyssInformationView_SetValue
		{
			Type = Type
		};
	}
}

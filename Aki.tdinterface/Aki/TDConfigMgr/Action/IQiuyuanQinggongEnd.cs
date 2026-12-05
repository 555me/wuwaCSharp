using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQiuyuanQinggongEnd : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongEnd? FbInstance;

	protected new IQiuyuanQinggongEnd_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IQiuyuanQinggongEnd_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQiuyuanQinggongEnd 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQiuyuanQinggongEnd_SetValue());
	}

	public static IQiuyuanQinggongEnd Create(Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongEnd? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQiuyuanQinggongEnd
		{
			FbInstance = instance
		};
	}

	public static IQiuyuanQinggongEnd CreateFromSetValue(IQiuyuanQinggongEnd_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQiuyuanQinggongEnd
		{
			PocoInterface = value
		};
	}

	public new IQiuyuanQinggongEnd_SetValue ToSetValue()
	{
		return new IQiuyuanQinggongEnd_SetValue
		{
			Type = Type
		};
	}
}

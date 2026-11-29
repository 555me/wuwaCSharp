using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQiuyuanQinggongStraight : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongStraight? FbInstance;

	protected new IQiuyuanQinggongStraight_SetValue? PocoInterface;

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

	private IQiuyuanQinggongStraight_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQiuyuanQinggongStraight 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQiuyuanQinggongStraight_SetValue());
	}

	public static IQiuyuanQinggongStraight Create(Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongStraight? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQiuyuanQinggongStraight
		{
			FbInstance = instance
		};
	}

	public static IQiuyuanQinggongStraight CreateFromSetValue(IQiuyuanQinggongStraight_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQiuyuanQinggongStraight
		{
			PocoInterface = value
		};
	}

	public new IQiuyuanQinggongStraight_SetValue ToSetValue()
	{
		return new IQiuyuanQinggongStraight_SetValue
		{
			Type = Type
		};
	}
}

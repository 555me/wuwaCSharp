using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQiuyuanQinggongHovering : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongHovering? FbInstance;

	protected new IQiuyuanQinggongHovering_SetValue? PocoInterface;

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

	private IQiuyuanQinggongHovering_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQiuyuanQinggongHovering 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQiuyuanQinggongHovering_SetValue());
	}

	public static IQiuyuanQinggongHovering Create(Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongHovering? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQiuyuanQinggongHovering
		{
			FbInstance = instance
		};
	}

	public static IQiuyuanQinggongHovering CreateFromSetValue(IQiuyuanQinggongHovering_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQiuyuanQinggongHovering
		{
			PocoInterface = value
		};
	}

	public new IQiuyuanQinggongHovering_SetValue ToSetValue()
	{
		return new IQiuyuanQinggongHovering_SetValue
		{
			Type = Type
		};
	}
}

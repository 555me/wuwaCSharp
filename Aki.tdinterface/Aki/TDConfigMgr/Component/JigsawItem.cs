using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class JigsawItem : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.JigsawItem? FbInstance;

	protected new JigsawItem_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IFillType? FillCfg
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FillCfg;
			}
			return PocoInterface?.FillCfg;
		}
		set
		{
			GetOrCreatePoco().FillCfg = value;
		}
	}

	private JigsawItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("JigsawItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new JigsawItem_SetValue());
	}

	public static JigsawItem Create(Aki.TDConfigMgr.Component.Fb.JigsawItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new JigsawItem
		{
			FbInstance = instance
		};
	}

	public static JigsawItem CreateFromSetValue(JigsawItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new JigsawItem
		{
			PocoInterface = value
		};
	}

	public new JigsawItem_SetValue ToSetValue()
	{
		return new JigsawItem_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			FillCfg = FillCfg
		};
	}
}

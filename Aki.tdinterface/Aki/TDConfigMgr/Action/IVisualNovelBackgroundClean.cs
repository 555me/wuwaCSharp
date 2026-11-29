using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelBackgroundClean : IVisualNovelBackgroundBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelBackgroundClean? FbInstance;

	protected new IVisualNovelBackgroundClean_SetValue? PocoInterface;

	public override EVisualNovelBackgroundType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelBackgroundType.Load;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVisualNovelBackgroundClean_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelBackgroundClean 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelBackgroundClean_SetValue());
	}

	public static IVisualNovelBackgroundClean Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelBackgroundClean? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelBackgroundClean
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelBackgroundClean CreateFromSetValue(IVisualNovelBackgroundClean_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelBackgroundClean
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelBackgroundClean_SetValue ToSetValue()
	{
		return new IVisualNovelBackgroundClean_SetValue
		{
			Type = Type
		};
	}
}

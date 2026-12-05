using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelCgClean : IVisualNovelCgBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelCgClean? FbInstance;

	protected new IVisualNovelCgClean_SetValue? PocoInterface;

	public override EVisualNovelCgType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelCgType.LoadPrefab;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVisualNovelCgClean_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelCgClean 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelCgClean_SetValue());
	}

	public static IVisualNovelCgClean Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelCgClean? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelCgClean
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelCgClean CreateFromSetValue(IVisualNovelCgClean_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelCgClean
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelCgClean_SetValue ToSetValue()
	{
		return new IVisualNovelCgClean_SetValue
		{
			Type = Type
		};
	}
}

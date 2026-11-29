using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelCgBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelCgBase? FbInstance;

	protected IVisualNovelCgBase_SetValue? PocoInterface;

	public virtual EVisualNovelCgType Type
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

	private IVisualNovelCgBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelCgBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelCgBase_SetValue());
	}

	public static IVisualNovelCgBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelCgBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelCgBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelCgBase CreateFromSetValue(IVisualNovelCgBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelCgBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelCgBase_SetValue ToSetValue()
	{
		return new IVisualNovelCgBase_SetValue
		{
			Type = Type
		};
	}
}

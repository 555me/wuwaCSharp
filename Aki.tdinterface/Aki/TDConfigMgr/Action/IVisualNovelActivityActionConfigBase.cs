using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelActivityActionConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelActivityActionConfigBase? FbInstance;

	protected IVisualNovelActivityActionConfigBase_SetValue? PocoInterface;

	public virtual EVisualNovelSubType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelSubType.SolarSchool;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVisualNovelActivityActionConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelActivityActionConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelActivityActionConfigBase_SetValue());
	}

	public static IVisualNovelActivityActionConfigBase Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelActivityActionConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelActivityActionConfigBase
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelActivityActionConfigBase CreateFromSetValue(IVisualNovelActivityActionConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelActivityActionConfigBase
		{
			PocoInterface = value
		};
	}

	public IVisualNovelActivityActionConfigBase_SetValue ToSetValue()
	{
		return new IVisualNovelActivityActionConfigBase_SetValue
		{
			Type = Type
		};
	}
}

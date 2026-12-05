using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelOptionGroupFullScreen : IVisualNovelOptionGroupConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelOptionGroupFullScreen? FbInstance;

	protected new IVisualNovelOptionGroupFullScreen_SetValue? PocoInterface;

	public override EVisualNovelOptionGroupType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelOptionGroupType.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IVisualNovelOptionGroupFullScreen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelOptionGroupFullScreen 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelOptionGroupFullScreen_SetValue());
	}

	public static IVisualNovelOptionGroupFullScreen Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelOptionGroupFullScreen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelOptionGroupFullScreen
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelOptionGroupFullScreen CreateFromSetValue(IVisualNovelOptionGroupFullScreen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelOptionGroupFullScreen
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelOptionGroupFullScreen_SetValue ToSetValue()
	{
		return new IVisualNovelOptionGroupFullScreen_SetValue
		{
			Type = Type
		};
	}
}

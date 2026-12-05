using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelOptionGroupNormal : IVisualNovelOptionGroupConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelOptionGroupNormal? FbInstance;

	protected new IVisualNovelOptionGroupNormal_SetValue? PocoInterface;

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

	private IVisualNovelOptionGroupNormal_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelOptionGroupNormal 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelOptionGroupNormal_SetValue());
	}

	public static IVisualNovelOptionGroupNormal Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelOptionGroupNormal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelOptionGroupNormal
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelOptionGroupNormal CreateFromSetValue(IVisualNovelOptionGroupNormal_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelOptionGroupNormal
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelOptionGroupNormal_SetValue ToSetValue()
	{
		return new IVisualNovelOptionGroupNormal_SetValue
		{
			Type = Type
		};
	}
}

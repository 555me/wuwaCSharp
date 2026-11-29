using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelPlayScreenEffectCustom : IVisualNovelPlayScreenEffectConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelPlayScreenEffectCustom? FbInstance;

	protected new IVisualNovelPlayScreenEffectCustom_SetValue? PocoInterface;

	public override EVisualNovelScreenEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelScreenEffectType.OneShot;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EVisualNovelScreenEffectCustomType CustomType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CustomType;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelScreenEffectCustomType.BurstEye;
			}
			return PocoInterface.CustomType;
		}
		set
		{
			GetOrCreatePoco().CustomType = value;
		}
	}

	private IVisualNovelPlayScreenEffectCustom_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelPlayScreenEffectCustom 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelPlayScreenEffectCustom_SetValue());
	}

	public static IVisualNovelPlayScreenEffectCustom Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelPlayScreenEffectCustom? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectCustom
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelPlayScreenEffectCustom CreateFromSetValue(IVisualNovelPlayScreenEffectCustom_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelPlayScreenEffectCustom
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelPlayScreenEffectCustom_SetValue ToSetValue()
	{
		return new IVisualNovelPlayScreenEffectCustom_SetValue
		{
			Type = Type,
			CustomType = CustomType
		};
	}
}

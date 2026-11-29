using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMontageAsset : IMontageConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IMontageAsset? FbInstance;

	protected new IMontageAsset_SetValue? PocoInterface;

	public override EMontageConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMontageConfigType.Asset;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Asset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Asset;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Asset;
		}
		set
		{
			GetOrCreatePoco().Asset = value;
		}
	}

	private IMontageAsset_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMontageAsset 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMontageAsset_SetValue());
	}

	public static IMontageAsset Create(Aki.TDConfigMgr.Action.Fb.IMontageAsset? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMontageAsset
		{
			FbInstance = instance
		};
	}

	public static IMontageAsset CreateFromSetValue(IMontageAsset_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMontageAsset
		{
			PocoInterface = value
		};
	}

	public new IMontageAsset_SetValue ToSetValue()
	{
		return new IMontageAsset_SetValue
		{
			Type = Type,
			Asset = Asset
		};
	}
}

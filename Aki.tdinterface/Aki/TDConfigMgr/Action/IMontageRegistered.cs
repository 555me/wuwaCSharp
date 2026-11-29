using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMontageRegistered : IMontageConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IMontageRegistered? FbInstance;

	protected new IMontageRegistered_SetValue? PocoInterface;

	private IMontageId _MontageIdCache;

	private bool _MontageIdInited;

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

	public virtual IMontageId MontageId
	{
		get
		{
			if (_MontageIdInited)
			{
				return _MontageIdCache;
			}
			_MontageIdInited = true;
			if (FbInstance != null)
			{
				_MontageIdCache = IMontageId.Create(FbInstance.MontageId);
			}
			else
			{
				_MontageIdCache = PocoInterface?.MontageId;
			}
			return _MontageIdCache;
		}
		set
		{
			GetOrCreatePoco().MontageId = value;
			_MontageIdInited = false;
		}
	}

	private IMontageRegistered_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMontageRegistered 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMontageRegistered_SetValue());
	}

	public static IMontageRegistered Create(Aki.TDConfigMgr.Action.Fb.IMontageRegistered? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMontageRegistered
		{
			FbInstance = instance
		};
	}

	public static IMontageRegistered CreateFromSetValue(IMontageRegistered_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMontageRegistered
		{
			PocoInterface = value
		};
	}

	public new IMontageRegistered_SetValue ToSetValue()
	{
		return new IMontageRegistered_SetValue
		{
			Type = Type,
			MontageId = MontageId
		};
	}
}

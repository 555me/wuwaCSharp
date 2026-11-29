using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class HideTargetRange : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.HideTargetRange? FbInstance;

	protected HideTargetRange_SetValue? PocoInterface;

	public virtual int RangeEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RangeEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RangeEntity;
		}
		set
		{
			GetOrCreatePoco().RangeEntity = value;
		}
	}

	public virtual IHideRangeType HideConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HideConfig;
			}
			return PocoInterface?.HideConfig;
		}
		set
		{
			GetOrCreatePoco().HideConfig = value;
		}
	}

	public virtual bool? IsHideSimpleNpc
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsHideSimpleNpc;
			}
			return PocoInterface?.IsHideSimpleNpc;
		}
		set
		{
			GetOrCreatePoco().IsHideSimpleNpc = value;
		}
	}

	public virtual bool? IsHidePasserByNpc
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsHidePasserByNpc;
			}
			return PocoInterface?.IsHidePasserByNpc;
		}
		set
		{
			GetOrCreatePoco().IsHidePasserByNpc = value;
		}
	}

	private HideTargetRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("HideTargetRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new HideTargetRange_SetValue());
	}

	public static HideTargetRange Create(Aki.TDConfigMgr.Action.Fb.HideTargetRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new HideTargetRange
		{
			FbInstance = instance
		};
	}

	public static HideTargetRange CreateFromSetValue(HideTargetRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new HideTargetRange
		{
			PocoInterface = value
		};
	}

	public HideTargetRange_SetValue ToSetValue()
	{
		return new HideTargetRange_SetValue
		{
			RangeEntity = RangeEntity,
			HideConfig = HideConfig,
			IsHideSimpleNpc = IsHideSimpleNpc,
			IsHidePasserByNpc = IsHidePasserByNpc
		};
	}
}

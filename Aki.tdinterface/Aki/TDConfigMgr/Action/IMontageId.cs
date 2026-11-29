using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMontageId
{
	protected Aki.TDConfigMgr.Action.Fb.IMontageId? FbInstance;

	protected IMontageId_SetValue? PocoInterface;

	public virtual int MontageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontageId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MontageId;
		}
		set
		{
			GetOrCreatePoco().MontageId = value;
		}
	}

	public virtual bool? IsAbp
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAbp;
			}
			return PocoInterface?.IsAbp;
		}
		set
		{
			GetOrCreatePoco().IsAbp = value;
		}
	}

	private IMontageId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMontageId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMontageId_SetValue());
	}

	public static IMontageId Create(Aki.TDConfigMgr.Action.Fb.IMontageId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMontageId
		{
			FbInstance = instance
		};
	}

	public static IMontageId CreateFromSetValue(IMontageId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMontageId
		{
			PocoInterface = value
		};
	}

	public IMontageId_SetValue ToSetValue()
	{
		return new IMontageId_SetValue
		{
			MontageId = MontageId,
			IsAbp = IsAbp
		};
	}
}

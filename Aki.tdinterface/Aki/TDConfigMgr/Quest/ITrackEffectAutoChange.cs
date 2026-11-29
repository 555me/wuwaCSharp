using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackEffectAutoChange : ITrackEffectType
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITrackEffectAutoChange? FbInstance;

	protected new ITrackEffectAutoChange_SetValue? PocoInterface;

	public override ETrackEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrackEffectType.AutoChange;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EnterRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnterRange;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EnterRange;
		}
		set
		{
			GetOrCreatePoco().EnterRange = value;
		}
	}

	public virtual int LeaveRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LeaveRange;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LeaveRange;
		}
		set
		{
			GetOrCreatePoco().LeaveRange = value;
		}
	}

	private ITrackEffectAutoChange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackEffectAutoChange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackEffectAutoChange_SetValue());
	}

	public static ITrackEffectAutoChange Create(Aki.TDConfigMgr.Quest.Fb.ITrackEffectAutoChange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackEffectAutoChange
		{
			FbInstance = instance
		};
	}

	public static ITrackEffectAutoChange CreateFromSetValue(ITrackEffectAutoChange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackEffectAutoChange
		{
			PocoInterface = value
		};
	}

	public new ITrackEffectAutoChange_SetValue ToSetValue()
	{
		return new ITrackEffectAutoChange_SetValue
		{
			Type = Type,
			EnterRange = EnterRange,
			LeaveRange = LeaveRange
		};
	}
}

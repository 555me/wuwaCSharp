using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISurfingActivityGamePlayConfig : ISpecialGamePlayConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.ISurfingActivityGamePlayConfig? FbInstance;

	protected new ISurfingActivityGamePlayConfig_SetValue? PocoInterface;

	public override ESpecialGamePlayConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialGamePlayConfigType.Stalking;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string SurfingProcessDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SurfingProcessDaPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SurfingProcessDaPath;
		}
		set
		{
			GetOrCreatePoco().SurfingProcessDaPath = value;
		}
	}

	public virtual int SurfingSplineId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SurfingSplineId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SurfingSplineId;
		}
		set
		{
			GetOrCreatePoco().SurfingSplineId = value;
		}
	}

	private ISurfingActivityGamePlayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISurfingActivityGamePlayConfig_SetValue());
	}

	public static ISurfingActivityGamePlayConfig Create(Aki.TDConfigMgr.Quest.Fb.ISurfingActivityGamePlayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISurfingActivityGamePlayConfig
		{
			FbInstance = instance
		};
	}

	public static ISurfingActivityGamePlayConfig CreateFromSetValue(ISurfingActivityGamePlayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISurfingActivityGamePlayConfig
		{
			PocoInterface = value
		};
	}

	public new ISurfingActivityGamePlayConfig_SetValue ToSetValue()
	{
		return new ISurfingActivityGamePlayConfig_SetValue
		{
			Type = Type,
			SurfingProcessDaPath = SurfingProcessDaPath,
			SurfingSplineId = SurfingSplineId
		};
	}
}

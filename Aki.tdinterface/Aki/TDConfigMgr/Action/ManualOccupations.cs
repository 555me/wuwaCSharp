using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ManualOccupations : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ManualOccupations? FbInstance;

	protected ManualOccupations_SetValue? PocoInterface;

	public virtual EOccupationActionType OccupationType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OccupationType;
			}
			if (PocoInterface == null)
			{
				return EOccupationActionType.Request;
			}
			return PocoInterface.OccupationType;
		}
		set
		{
			GetOrCreatePoco().OccupationType = value;
		}
	}

	public virtual List<string> Occupations
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Occupations;
			}
			return PocoInterface?.Occupations;
		}
		set
		{
			GetOrCreatePoco().Occupations = value;
		}
	}

	private ManualOccupations_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ManualOccupations 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ManualOccupations_SetValue());
	}

	public static ManualOccupations Create(Aki.TDConfigMgr.Action.Fb.ManualOccupations? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ManualOccupations
		{
			FbInstance = instance
		};
	}

	public static ManualOccupations CreateFromSetValue(ManualOccupations_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ManualOccupations
		{
			PocoInterface = value
		};
	}

	public ManualOccupations_SetValue ToSetValue()
	{
		return new ManualOccupations_SetValue
		{
			OccupationType = OccupationType,
			Occupations = Occupations
		};
	}
}

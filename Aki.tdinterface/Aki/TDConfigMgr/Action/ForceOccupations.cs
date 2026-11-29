using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ForceOccupations : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ForceOccupations? FbInstance;

	protected ForceOccupations_SetValue? PocoInterface;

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

	private ForceOccupations_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ForceOccupations 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ForceOccupations_SetValue());
	}

	public static ForceOccupations Create(Aki.TDConfigMgr.Action.Fb.ForceOccupations? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ForceOccupations
		{
			FbInstance = instance
		};
	}

	public static ForceOccupations CreateFromSetValue(ForceOccupations_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ForceOccupations
		{
			PocoInterface = value
		};
	}

	public ForceOccupations_SetValue ToSetValue()
	{
		return new ForceOccupations_SetValue
		{
			OccupationType = OccupationType,
			Occupations = Occupations
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPreloadFightDataTable : IPreloadCharacterType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPreloadFightDataTable? FbInstance;

	protected new IPreloadFightDataTable_SetValue? PocoInterface;

	public override EPreloadObjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPreloadObjectType.PreloadTrialCharacterForSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ECharacterDtLoadType LoadType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LoadType;
			}
			if (PocoInterface == null)
			{
				return ECharacterDtLoadType.Common;
			}
			return PocoInterface.LoadType;
		}
		set
		{
			GetOrCreatePoco().LoadType = value;
		}
	}

	private IPreloadFightDataTable_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPreloadFightDataTable_SetValue());
	}

	public static IPreloadFightDataTable Create(Aki.TDConfigMgr.Action.Fb.IPreloadFightDataTable? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPreloadFightDataTable
		{
			FbInstance = instance
		};
	}

	public static IPreloadFightDataTable CreateFromSetValue(IPreloadFightDataTable_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPreloadFightDataTable
		{
			PocoInterface = value
		};
	}

	public new IPreloadFightDataTable_SetValue ToSetValue()
	{
		return new IPreloadFightDataTable_SetValue
		{
			Type = Type,
			LoadType = LoadType
		};
	}
}

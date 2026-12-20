using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRemovePreloadFightDataTable : IRemovePreloadResourceCharacterType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRemovePreloadFightDataTable? FbInstance;

	protected new IRemovePreloadFightDataTable_SetValue? PocoInterface;

	public override ERemovePreloadResourceObjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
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

	private IRemovePreloadFightDataTable_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRemovePreloadFightDataTable_SetValue());
	}

	public static IRemovePreloadFightDataTable Create(Aki.TDConfigMgr.Action.Fb.IRemovePreloadFightDataTable? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRemovePreloadFightDataTable
		{
			FbInstance = instance
		};
	}

	public static IRemovePreloadFightDataTable CreateFromSetValue(IRemovePreloadFightDataTable_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRemovePreloadFightDataTable
		{
			PocoInterface = value
		};
	}

	public new IRemovePreloadFightDataTable_SetValue ToSetValue()
	{
		return new IRemovePreloadFightDataTable_SetValue
		{
			Type = Type,
			LoadType = LoadType
		};
	}
}

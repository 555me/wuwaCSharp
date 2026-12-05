using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideSpecifyDataLayers : IHideGroupType
{
	protected new Aki.TDConfigMgr.Action.Fb.IHideSpecifyDataLayers? FbInstance;

	protected new IHideSpecifyDataLayers_SetValue? PocoInterface;

	public override EHideType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHideType.WorldMonsterAndMonsterTreasure;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> DataLayers
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DataLayers;
			}
			return PocoInterface?.DataLayers;
		}
		set
		{
			GetOrCreatePoco().DataLayers = value;
		}
	}

	private IHideSpecifyDataLayers_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideSpecifyDataLayers 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideSpecifyDataLayers_SetValue());
	}

	public static IHideSpecifyDataLayers Create(Aki.TDConfigMgr.Action.Fb.IHideSpecifyDataLayers? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideSpecifyDataLayers
		{
			FbInstance = instance
		};
	}

	public static IHideSpecifyDataLayers CreateFromSetValue(IHideSpecifyDataLayers_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideSpecifyDataLayers
		{
			PocoInterface = value
		};
	}

	public new IHideSpecifyDataLayers_SetValue ToSetValue()
	{
		return new IHideSpecifyDataLayers_SetValue
		{
			Type = Type,
			DataLayers = DataLayers
		};
	}
}

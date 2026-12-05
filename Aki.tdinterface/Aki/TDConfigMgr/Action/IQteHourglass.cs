using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQteHourglass : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IQteHourglass? FbInstance;

	protected new IQteHourglass_SetValue? PocoInterface;

	private List<IQteHourglassConfig>? _QteConfigsCache;

	private bool _QteConfigsInited;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int>? QteIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QteIds;
			}
			return PocoInterface?.QteIds;
		}
		set
		{
			GetOrCreatePoco().QteIds = value;
		}
	}

	public virtual List<IQteHourglassConfig>? QteConfigs
	{
		get
		{
			if (_QteConfigsInited)
			{
				return _QteConfigsCache;
			}
			_QteConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IQteHourglassConfig> qteConfigs = FbInstance.QteConfigs;
				if (qteConfigs != null)
				{
					_QteConfigsCache = new List<IQteHourglassConfig>(qteConfigs.Count);
					for (int i = 0; i < qteConfigs.Count; i++)
					{
						_QteConfigsCache.Add(IQteHourglassConfig.Create(qteConfigs[i]));
					}
				}
			}
			else
			{
				_QteConfigsCache = PocoInterface?.QteConfigs;
			}
			return _QteConfigsCache;
		}
		set
		{
			GetOrCreatePoco().QteConfigs = value;
			_QteConfigsInited = false;
		}
	}

	private IQteHourglass_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQteHourglass 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQteHourglass_SetValue());
	}

	public static IQteHourglass Create(Aki.TDConfigMgr.Action.Fb.IQteHourglass? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQteHourglass
		{
			FbInstance = instance
		};
	}

	public static IQteHourglass CreateFromSetValue(IQteHourglass_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQteHourglass
		{
			PocoInterface = value
		};
	}

	public new IQteHourglass_SetValue ToSetValue()
	{
		return new IQteHourglass_SetValue
		{
			Type = Type,
			QteIds = QteIds,
			QteConfigs = QteConfigs
		};
	}
}

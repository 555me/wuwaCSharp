using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ILevelPlayInformationView : IInformationViewType
{
	protected new Aki.TDConfigMgr.Quest.Fb.ILevelPlayInformationView? FbInstance;

	protected new ILevelPlayInformationView_SetValue? PocoInterface;

	private List<ILevelPlayInformation> _InformationConfigCache;

	private bool _InformationConfigInited;

	public override EInformationViewType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInformationViewType.LevelPlay;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ILevelPlayInformation> InformationConfig
	{
		get
		{
			if (_InformationConfigInited)
			{
				return _InformationConfigCache;
			}
			_InformationConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.ILevelPlayInformation> informationConfig = FbInstance.InformationConfig;
				if (informationConfig != null)
				{
					_InformationConfigCache = new List<ILevelPlayInformation>(informationConfig.Count);
					for (int i = 0; i < informationConfig.Count; i++)
					{
						_InformationConfigCache.Add(ILevelPlayInformation.Create(informationConfig[i]));
					}
				}
			}
			else
			{
				_InformationConfigCache = PocoInterface?.InformationConfig;
			}
			return _InformationConfigCache;
		}
		set
		{
			GetOrCreatePoco().InformationConfig = value;
			_InformationConfigInited = false;
		}
	}

	private ILevelPlayInformationView_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelPlayInformationView 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelPlayInformationView_SetValue());
	}

	public static ILevelPlayInformationView Create(Aki.TDConfigMgr.Quest.Fb.ILevelPlayInformationView? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelPlayInformationView
		{
			FbInstance = instance
		};
	}

	public static ILevelPlayInformationView CreateFromSetValue(ILevelPlayInformationView_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelPlayInformationView
		{
			PocoInterface = value
		};
	}

	public new ILevelPlayInformationView_SetValue ToSetValue()
	{
		return new ILevelPlayInformationView_SetValue
		{
			Type = Type,
			InformationConfig = InformationConfig
		};
	}
}

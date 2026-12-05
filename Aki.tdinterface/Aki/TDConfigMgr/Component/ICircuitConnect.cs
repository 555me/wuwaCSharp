using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnect : ITurntableConnectorGameplayBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICircuitConnect? FbInstance;

	protected new ICircuitConnect_SetValue? PocoInterface;

	private ICircuitConnectLevelData _LevelDataCache;

	private bool _LevelDataInited;

	public override ETurntableConnectorGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETurntableConnectorGameplayType.CircuitConnect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int AssetConfigId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AssetConfigId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AssetConfigId;
		}
		set
		{
			GetOrCreatePoco().AssetConfigId = value;
		}
	}

	public virtual ICircuitConnectLevelData LevelData
	{
		get
		{
			if (_LevelDataInited)
			{
				return _LevelDataCache;
			}
			_LevelDataInited = true;
			if (FbInstance != null)
			{
				_LevelDataCache = ICircuitConnectLevelData.Create(FbInstance.LevelData);
			}
			else
			{
				_LevelDataCache = PocoInterface?.LevelData;
			}
			return _LevelDataCache;
		}
		set
		{
			GetOrCreatePoco().LevelData = value;
			_LevelDataInited = false;
		}
	}

	private ICircuitConnect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircuitConnect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnect_SetValue());
	}

	public static ICircuitConnect Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnect
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnect CreateFromSetValue(ICircuitConnect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnect
		{
			PocoInterface = value
		};
	}

	public new ICircuitConnect_SetValue ToSetValue()
	{
		return new ICircuitConnect_SetValue
		{
			Type = Type,
			AssetConfigId = AssetConfigId,
			LevelData = LevelData
		};
	}
}

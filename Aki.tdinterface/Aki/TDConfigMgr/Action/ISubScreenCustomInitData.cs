using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubScreenCustomInitData : ISubScreenInitData
{
	protected new Aki.TDConfigMgr.Action.Fb.ISubScreenCustomInitData? FbInstance;

	protected new ISubScreenCustomInitData_SetValue? PocoInterface;

	private ISubScreenConfig _InitConfigCache;

	private bool _InitConfigInited;

	public override ESubScreenInitDataType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESubScreenInitDataType.Preset;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override string SubScreenKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubScreenKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SubScreenKey;
		}
		set
		{
			GetOrCreatePoco().SubScreenKey = value;
		}
	}

	public virtual ISubScreenConfig InitConfig
	{
		get
		{
			if (_InitConfigInited)
			{
				return _InitConfigCache;
			}
			_InitConfigInited = true;
			if (FbInstance != null)
			{
				_InitConfigCache = ISubScreenConfig.Create(FbInstance.InitConfig);
			}
			else
			{
				_InitConfigCache = PocoInterface?.InitConfig;
			}
			return _InitConfigCache;
		}
		set
		{
			GetOrCreatePoco().InitConfig = value;
			_InitConfigInited = false;
		}
	}

	private ISubScreenCustomInitData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubScreenCustomInitData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubScreenCustomInitData_SetValue());
	}

	public static ISubScreenCustomInitData Create(Aki.TDConfigMgr.Action.Fb.ISubScreenCustomInitData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubScreenCustomInitData
		{
			FbInstance = instance
		};
	}

	public static ISubScreenCustomInitData CreateFromSetValue(ISubScreenCustomInitData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubScreenCustomInitData
		{
			PocoInterface = value
		};
	}

	public new ISubScreenCustomInitData_SetValue ToSetValue()
	{
		return new ISubScreenCustomInitData_SetValue
		{
			Type = Type,
			SubScreenKey = SubScreenKey,
			InitConfig = InitConfig
		};
	}
}

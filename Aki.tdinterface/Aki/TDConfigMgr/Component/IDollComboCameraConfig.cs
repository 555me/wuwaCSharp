using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDollComboCameraConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IDollComboCameraConfig? FbInstance;

	protected IDollComboCameraConfig_SetValue? PocoInterface;

	private PosAndRot _PosAndRotCache;

	private bool _PosAndRotInited;

	public virtual int ComboId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ComboId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ComboId;
		}
		set
		{
			GetOrCreatePoco().ComboId = value;
		}
	}

	public virtual PosAndRot PosAndRot
	{
		get
		{
			if (_PosAndRotInited)
			{
				return _PosAndRotCache;
			}
			_PosAndRotInited = true;
			if (FbInstance != null)
			{
				_PosAndRotCache = PosAndRot.Create(FbInstance.PosAndRot);
			}
			else
			{
				_PosAndRotCache = PocoInterface?.PosAndRot;
			}
			return _PosAndRotCache;
		}
		set
		{
			GetOrCreatePoco().PosAndRot = value;
			_PosAndRotInited = false;
		}
	}

	private IDollComboCameraConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDollComboCameraConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDollComboCameraConfig_SetValue());
	}

	public static IDollComboCameraConfig Create(Aki.TDConfigMgr.Component.Fb.IDollComboCameraConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDollComboCameraConfig
		{
			FbInstance = instance
		};
	}

	public static IDollComboCameraConfig CreateFromSetValue(IDollComboCameraConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDollComboCameraConfig
		{
			PocoInterface = value
		};
	}

	public IDollComboCameraConfig_SetValue ToSetValue()
	{
		return new IDollComboCameraConfig_SetValue
		{
			ComboId = ComboId,
			PosAndRot = PosAndRot
		};
	}
}

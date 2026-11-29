using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAutoGenSequenceConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IAutoGenSequenceConfig? FbInstance;

	protected IAutoGenSequenceConfig_SetValue? PocoInterface;

	private PlayLevelSequence _SequenceConfigCache;

	private bool _SequenceConfigInited;

	public virtual string? SequencePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SequencePath;
			}
			return PocoInterface?.SequencePath;
		}
		set
		{
			GetOrCreatePoco().SequencePath = value;
		}
	}

	public virtual PlayLevelSequence SequenceConfig
	{
		get
		{
			if (_SequenceConfigInited)
			{
				return _SequenceConfigCache;
			}
			_SequenceConfigInited = true;
			if (FbInstance != null)
			{
				_SequenceConfigCache = PlayLevelSequence.Create(FbInstance.SequenceConfig);
			}
			else
			{
				_SequenceConfigCache = PocoInterface?.SequenceConfig;
			}
			return _SequenceConfigCache;
		}
		set
		{
			GetOrCreatePoco().SequenceConfig = value;
			_SequenceConfigInited = false;
		}
	}

	public virtual int Count
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Count;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Count;
		}
		set
		{
			GetOrCreatePoco().Count = value;
		}
	}

	private IAutoGenSequenceConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAutoGenSequenceConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAutoGenSequenceConfig_SetValue());
	}

	public static IAutoGenSequenceConfig Create(Aki.TDConfigMgr.Component.Fb.IAutoGenSequenceConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAutoGenSequenceConfig
		{
			FbInstance = instance
		};
	}

	public static IAutoGenSequenceConfig CreateFromSetValue(IAutoGenSequenceConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAutoGenSequenceConfig
		{
			PocoInterface = value
		};
	}

	public IAutoGenSequenceConfig_SetValue ToSetValue()
	{
		return new IAutoGenSequenceConfig_SetValue
		{
			SequencePath = SequencePath,
			SequenceConfig = SequenceConfig,
			Count = Count
		};
	}
}

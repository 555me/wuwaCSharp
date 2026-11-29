using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStateRotationConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStateRotationConfig Instance;

	private IStartRotationConfig? _StartRotationConfigCache;

	private bool _StartRotationConfigInited;

	private List<IRotationConfig>? _RotationConfigCache;

	private bool _RotationConfigInited;

	private List<IKeyRotatorConfig>? _KeyRotatorConfigCache;

	private bool _KeyRotatorConfigInited;

	private List<IAxisAngleMethodConfig>? _AxisAngleMethodConfigCache;

	private bool _AxisAngleMethodConfigInited;

	public virtual string State => Instance.State;

	public virtual bool IsLoop => Instance.IsLoop;

	public virtual IStartRotationConfig? StartRotationConfig
	{
		get
		{
			if (_StartRotationConfigInited)
			{
				return _StartRotationConfigCache;
			}
			_StartRotationConfigInited = true;
			_StartRotationConfigCache = IStartRotationConfig.Create(Instance.StartRotationConfig);
			return _StartRotationConfigCache;
		}
	}

	public virtual string? RotatePoint => Instance.RotatePoint;

	public virtual List<IRotationConfig>? RotationConfig
	{
		get
		{
			if (_RotationConfigInited)
			{
				return _RotationConfigCache;
			}
			_RotationConfigInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int rotationConfigLength = Instance.RotationConfigLength;
			_RotationConfigCache = new List<IRotationConfig>(rotationConfigLength);
			for (int i = 0; i < rotationConfigLength; i++)
			{
				_RotationConfigCache.Add(IRotationConfig.Create(Instance.RotationConfig(i)));
			}
			return _RotationConfigCache;
		}
	}

	public virtual List<IKeyRotatorConfig>? KeyRotatorConfig
	{
		get
		{
			if (_KeyRotatorConfigInited)
			{
				return _KeyRotatorConfigCache;
			}
			_KeyRotatorConfigInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int keyRotatorConfigLength = Instance.KeyRotatorConfigLength;
			_KeyRotatorConfigCache = new List<IKeyRotatorConfig>(keyRotatorConfigLength);
			for (int i = 0; i < keyRotatorConfigLength; i++)
			{
				_KeyRotatorConfigCache.Add(IKeyRotatorConfig.Create(Instance.KeyRotatorConfig(i)));
			}
			return _KeyRotatorConfigCache;
		}
	}

	public virtual List<IAxisAngleMethodConfig>? AxisAngleMethodConfig
	{
		get
		{
			if (_AxisAngleMethodConfigInited)
			{
				return _AxisAngleMethodConfigCache;
			}
			_AxisAngleMethodConfigInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int axisAngleMethodConfigLength = Instance.AxisAngleMethodConfigLength;
			_AxisAngleMethodConfigCache = new List<IAxisAngleMethodConfig>(axisAngleMethodConfigLength);
			for (int i = 0; i < axisAngleMethodConfigLength; i++)
			{
				_AxisAngleMethodConfigCache.Add(IAxisAngleMethodConfig.Create(Instance.AxisAngleMethodConfig(i)));
			}
			return _AxisAngleMethodConfigCache;
		}
	}

	public virtual bool? KeepLastRotation
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.KeepLastRotation;
		}
	}

	public static IStateRotationConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IStateRotationConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateRotationConfig
		{
			Instance = instance.Value
		};
	}
}

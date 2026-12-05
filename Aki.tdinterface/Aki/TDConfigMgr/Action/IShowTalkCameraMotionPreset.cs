using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IShowTalkCameraMotionPreset : IShowTalkCameraMotion
{
	protected new Aki.TDConfigMgr.Action.Fb.IShowTalkCameraMotionPreset? FbInstance;

	protected new IShowTalkCameraMotionPreset_SetValue? PocoInterface;

	private IFlowCameraShake _CamShakeCache;

	private bool _CamShakeInited;

	public override EShowTalkCameraMotionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EShowTalkCameraMotionType.Preset;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Sequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Sequence;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Sequence;
		}
		set
		{
			GetOrCreatePoco().Sequence = value;
		}
	}

	public virtual IFlowCameraShake? CamShake
	{
		get
		{
			if (_CamShakeInited)
			{
				return _CamShakeCache;
			}
			_CamShakeInited = true;
			if (FbInstance != null)
			{
				_CamShakeCache = IFlowCameraShake.Create(FbInstance.CamShake);
			}
			else
			{
				_CamShakeCache = PocoInterface?.CamShake;
			}
			return _CamShakeCache;
		}
		set
		{
			GetOrCreatePoco().CamShake = value;
			_CamShakeInited = false;
		}
	}

	private IShowTalkCameraMotionPreset_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowTalkCameraMotionPreset 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowTalkCameraMotionPreset_SetValue());
	}

	public static IShowTalkCameraMotionPreset Create(Aki.TDConfigMgr.Action.Fb.IShowTalkCameraMotionPreset? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowTalkCameraMotionPreset
		{
			FbInstance = instance
		};
	}

	public static IShowTalkCameraMotionPreset CreateFromSetValue(IShowTalkCameraMotionPreset_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowTalkCameraMotionPreset
		{
			PocoInterface = value
		};
	}

	public new IShowTalkCameraMotionPreset_SetValue ToSetValue()
	{
		return new IShowTalkCameraMotionPreset_SetValue
		{
			Type = Type,
			Sequence = Sequence,
			CamShake = CamShake
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetBlendAnim : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetBlendAnim? FbInstance;

	protected SetBlendAnim_SetValue? PocoInterface;

	private IPlayerBlendAnimTarget _TargetCache;

	private bool _TargetInited;

	public virtual IPlayerBlendAnimTarget Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			if (FbInstance != null)
			{
				_TargetCache = IPlayerBlendAnimTarget.Create(FbInstance.Target);
			}
			else
			{
				_TargetCache = PocoInterface?.Target;
			}
			return _TargetCache;
		}
		set
		{
			GetOrCreatePoco().Target = value;
			_TargetInited = false;
		}
	}

	public virtual IBlendAnimTypeBase BlendType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlendType;
			}
			return PocoInterface?.BlendType;
		}
		set
		{
			GetOrCreatePoco().BlendType = value;
		}
	}

	private SetBlendAnim_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetBlendAnim 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetBlendAnim_SetValue());
	}

	public static SetBlendAnim Create(Aki.TDConfigMgr.Action.Fb.SetBlendAnim? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetBlendAnim
		{
			FbInstance = instance
		};
	}

	public static SetBlendAnim CreateFromSetValue(SetBlendAnim_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetBlendAnim
		{
			PocoInterface = value
		};
	}

	public SetBlendAnim_SetValue ToSetValue()
	{
		return new SetBlendAnim_SetValue
		{
			Target = Target,
			BlendType = BlendType
		};
	}
}

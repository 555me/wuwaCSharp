using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcGroupSequenceBlendAnim
{
	protected Aki.TDConfigMgr.Action.Fb.INpcGroupSequenceBlendAnim? FbInstance;

	protected INpcGroupSequenceBlendAnim_SetValue? PocoInterface;

	private INpcGroupSequenceMontageBlendAnimType _BlendTypeCache;

	private bool _BlendTypeInited;

	public virtual int Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	public virtual INpcGroupSequenceMontageBlendAnimType BlendType
	{
		get
		{
			if (_BlendTypeInited)
			{
				return _BlendTypeCache;
			}
			_BlendTypeInited = true;
			if (FbInstance != null)
			{
				_BlendTypeCache = INpcGroupSequenceMontageBlendAnimType.Create(FbInstance.BlendType);
			}
			else
			{
				_BlendTypeCache = PocoInterface?.BlendType;
			}
			return _BlendTypeCache;
		}
		set
		{
			GetOrCreatePoco().BlendType = value;
			_BlendTypeInited = false;
		}
	}

	private INpcGroupSequenceBlendAnim_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcGroupSequenceBlendAnim 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcGroupSequenceBlendAnim_SetValue());
	}

	public static INpcGroupSequenceBlendAnim Create(Aki.TDConfigMgr.Action.Fb.INpcGroupSequenceBlendAnim? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcGroupSequenceBlendAnim
		{
			FbInstance = instance
		};
	}

	public static INpcGroupSequenceBlendAnim CreateFromSetValue(INpcGroupSequenceBlendAnim_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcGroupSequenceBlendAnim
		{
			PocoInterface = value
		};
	}

	public INpcGroupSequenceBlendAnim_SetValue ToSetValue()
	{
		return new INpcGroupSequenceBlendAnim_SetValue
		{
			Target = Target,
			BlendType = BlendType
		};
	}
}

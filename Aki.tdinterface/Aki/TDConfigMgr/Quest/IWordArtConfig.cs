using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IWordArtConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IWordArtConfig? FbInstance;

	protected IWordArtConfig_SetValue? PocoInterface;

	private INumberWordArtEffectiveTargetType _EffectiveTargetCache;

	private bool _EffectiveTargetInited;

	private IWordArtDefaultResourceType _ResourceCache;

	private bool _ResourceInited;

	public virtual INumberWordArtEffectiveTargetType EffectiveTarget
	{
		get
		{
			if (_EffectiveTargetInited)
			{
				return _EffectiveTargetCache;
			}
			_EffectiveTargetInited = true;
			if (FbInstance != null)
			{
				_EffectiveTargetCache = INumberWordArtEffectiveTargetType.Create(FbInstance.EffectiveTarget);
			}
			else
			{
				_EffectiveTargetCache = PocoInterface?.EffectiveTarget;
			}
			return _EffectiveTargetCache;
		}
		set
		{
			GetOrCreatePoco().EffectiveTarget = value;
			_EffectiveTargetInited = false;
		}
	}

	public virtual IWordArtDefaultResourceType Resource
	{
		get
		{
			if (_ResourceInited)
			{
				return _ResourceCache;
			}
			_ResourceInited = true;
			if (FbInstance != null)
			{
				_ResourceCache = IWordArtDefaultResourceType.Create(FbInstance.Resource);
			}
			else
			{
				_ResourceCache = PocoInterface?.Resource;
			}
			return _ResourceCache;
		}
		set
		{
			GetOrCreatePoco().Resource = value;
			_ResourceInited = false;
		}
	}

	private IWordArtConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWordArtConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWordArtConfig_SetValue());
	}

	public static IWordArtConfig Create(Aki.TDConfigMgr.Quest.Fb.IWordArtConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWordArtConfig
		{
			FbInstance = instance
		};
	}

	public static IWordArtConfig CreateFromSetValue(IWordArtConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWordArtConfig
		{
			PocoInterface = value
		};
	}

	public IWordArtConfig_SetValue ToSetValue()
	{
		return new IWordArtConfig_SetValue
		{
			EffectiveTarget = EffectiveTarget,
			Resource = Resource
		};
	}
}

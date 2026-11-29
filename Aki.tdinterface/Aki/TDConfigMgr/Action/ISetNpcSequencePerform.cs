using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetNpcSequencePerform : ISetNpcGroupPerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetNpcSequencePerform? FbInstance;

	protected new ISetNpcSequencePerform_SetValue? PocoInterface;

	private List<INpcGroupSequencePlaySetting> _PlaySettingsCache;

	private bool _PlaySettingsInited;

	private INpcGroupSequenceStaticEntityBinding _BindingCache;

	private bool _BindingInited;

	private List<INpcGroupSequenceBlendAnim>? _BlendOutAnimCache;

	private bool _BlendOutAnimInited;

	public override ENpcGroupPerformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupPerformType.HandInHand;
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

	public virtual List<INpcGroupSequencePlaySetting> PlaySettings
	{
		get
		{
			if (_PlaySettingsInited)
			{
				return _PlaySettingsCache;
			}
			_PlaySettingsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.INpcGroupSequencePlaySetting> playSettings = FbInstance.PlaySettings;
				if (playSettings != null)
				{
					_PlaySettingsCache = new List<INpcGroupSequencePlaySetting>(playSettings.Count);
					for (int i = 0; i < playSettings.Count; i++)
					{
						_PlaySettingsCache.Add(INpcGroupSequencePlaySetting.Create(playSettings[i]));
					}
				}
			}
			else
			{
				_PlaySettingsCache = PocoInterface?.PlaySettings;
			}
			return _PlaySettingsCache;
		}
		set
		{
			GetOrCreatePoco().PlaySettings = value;
			_PlaySettingsInited = false;
		}
	}

	public virtual INpcGroupSequenceStaticEntityBinding Binding
	{
		get
		{
			if (_BindingInited)
			{
				return _BindingCache;
			}
			_BindingInited = true;
			if (FbInstance != null)
			{
				_BindingCache = INpcGroupSequenceStaticEntityBinding.Create(FbInstance.Binding);
			}
			else
			{
				_BindingCache = PocoInterface?.Binding;
			}
			return _BindingCache;
		}
		set
		{
			GetOrCreatePoco().Binding = value;
			_BindingInited = false;
		}
	}

	public virtual List<INpcGroupSequenceBlendAnim>? BlendOutAnim
	{
		get
		{
			if (_BlendOutAnimInited)
			{
				return _BlendOutAnimCache;
			}
			_BlendOutAnimInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.INpcGroupSequenceBlendAnim> blendOutAnim = FbInstance.BlendOutAnim;
				if (blendOutAnim != null)
				{
					_BlendOutAnimCache = new List<INpcGroupSequenceBlendAnim>(blendOutAnim.Count);
					for (int i = 0; i < blendOutAnim.Count; i++)
					{
						_BlendOutAnimCache.Add(INpcGroupSequenceBlendAnim.Create(blendOutAnim[i]));
					}
				}
			}
			else
			{
				_BlendOutAnimCache = PocoInterface?.BlendOutAnim;
			}
			return _BlendOutAnimCache;
		}
		set
		{
			GetOrCreatePoco().BlendOutAnim = value;
			_BlendOutAnimInited = false;
		}
	}

	private ISetNpcSequencePerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetNpcSequencePerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetNpcSequencePerform_SetValue());
	}

	public static ISetNpcSequencePerform Create(Aki.TDConfigMgr.Action.Fb.ISetNpcSequencePerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetNpcSequencePerform
		{
			FbInstance = instance
		};
	}

	public static ISetNpcSequencePerform CreateFromSetValue(ISetNpcSequencePerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetNpcSequencePerform
		{
			PocoInterface = value
		};
	}

	public new ISetNpcSequencePerform_SetValue ToSetValue()
	{
		return new ISetNpcSequencePerform_SetValue
		{
			Type = Type,
			Sequence = Sequence,
			PlaySettings = PlaySettings,
			Binding = Binding,
			BlendOutAnim = BlendOutAnim
		};
	}
}

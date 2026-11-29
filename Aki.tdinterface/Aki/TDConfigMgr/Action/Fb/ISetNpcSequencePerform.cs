using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetNpcSequencePerform : ISetNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcSequencePerform Instance;

	private List<INpcGroupSequencePlaySetting> _PlaySettingsCache;

	private bool _PlaySettingsInited;

	private INpcGroupSequenceStaticEntityBinding? _BindingCache;

	private bool _BindingInited;

	private List<INpcGroupSequenceBlendAnim>? _BlendOutAnimCache;

	private bool _BlendOutAnimInited;

	public override ENpcGroupPerformType Type => (ENpcGroupPerformType)Instance.Type;

	public virtual string Sequence => Instance.Sequence;

	public virtual List<INpcGroupSequencePlaySetting> PlaySettings
	{
		get
		{
			if (_PlaySettingsInited)
			{
				return _PlaySettingsCache;
			}
			_PlaySettingsInited = true;
			int playSettingsLength = Instance.PlaySettingsLength;
			_PlaySettingsCache = new List<INpcGroupSequencePlaySetting>(playSettingsLength);
			for (int i = 0; i < playSettingsLength; i++)
			{
				_PlaySettingsCache.Add(INpcGroupSequencePlaySetting.Create(Instance.PlaySettings(i)));
			}
			return _PlaySettingsCache;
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
			_BindingCache = INpcGroupSequenceStaticEntityBinding.Create(Instance.Binding);
			return _BindingCache;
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
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int blendOutAnimLength = Instance.BlendOutAnimLength;
			_BlendOutAnimCache = new List<INpcGroupSequenceBlendAnim>(blendOutAnimLength);
			for (int i = 0; i < blendOutAnimLength; i++)
			{
				_BlendOutAnimCache.Add(INpcGroupSequenceBlendAnim.Create(Instance.BlendOutAnim(i)));
			}
			return _BlendOutAnimCache;
		}
	}

	public static ISetNpcSequencePerform Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcSequencePerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetNpcSequencePerform
		{
			Instance = instance.Value
		};
	}
}

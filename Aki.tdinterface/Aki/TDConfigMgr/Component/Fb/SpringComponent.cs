using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SpringComponent : IComponentBase
{
	private ISpringComponent Instance;

	private ISettingSpringDir? _SettingDirCache;

	private bool _SettingDirInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual bool IsNormalSpring => Instance.IsNormalSpring;

	public virtual bool IsHitNormalSpring => Instance.IsHitNormalSpring;

	public virtual ISettingSpringDir SettingDir
	{
		get
		{
			if (_SettingDirInited)
			{
				return _SettingDirCache;
			}
			_SettingDirInited = true;
			_SettingDirCache = ISettingSpringDir.Create(Instance.SettingDir);
			return _SettingDirCache;
		}
	}

	public virtual int SpringPow => Instance.SpringPow;

	public static SpringComponent Create(ISpringComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SpringComponent
		{
			Instance = instance.Value
		};
	}
}

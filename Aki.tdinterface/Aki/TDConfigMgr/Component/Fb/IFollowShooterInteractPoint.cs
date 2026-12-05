using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFollowShooterInteractPoint : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFollowShooterInteractPoint Instance;

	private IThrowFollowShooterInteractConfig? _ThrowInteractConfigCache;

	private bool _ThrowInteractConfigInited;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public virtual IThrowFollowShooterInteractConfig? ThrowInteractConfig
	{
		get
		{
			if (_ThrowInteractConfigInited)
			{
				return _ThrowInteractConfigCache;
			}
			_ThrowInteractConfigInited = true;
			_ThrowInteractConfigCache = IThrowFollowShooterInteractConfig.Create(Instance.ThrowInteractConfig);
			return _ThrowInteractConfigCache;
		}
	}

	public static IFollowShooterInteractPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.IFollowShooterInteractPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFollowShooterInteractPoint
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGroupAiPatrol : IGroupAiMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiPatrol Instance;

	private IGroupAiEcologyGameplayAbp? _EcologyGameplayAbpCache;

	private bool _EcologyGameplayAbpInited;

	public override EGroupAiMode Type => (EGroupAiMode)Instance.Type;

	public virtual int Leader => Instance.Leader;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual int? PlayerPlaceholderEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PlayerPlaceholderEntityId;
		}
	}

	public virtual EGroupAiFormationBasis? FormationBasis
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EGroupAiFormationBasis)Instance.FormationBasis;
		}
	}

	public virtual bool? IsPreciseFormation
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsPreciseFormation;
		}
	}

	public virtual IGroupAiEcologyGameplayAbp? EcologyGameplayAbp
	{
		get
		{
			if (_EcologyGameplayAbpInited)
			{
				return _EcologyGameplayAbpCache;
			}
			_EcologyGameplayAbpInited = true;
			_EcologyGameplayAbpCache = IGroupAiEcologyGameplayAbp.Create(Instance.EcologyGameplayAbp);
			return _EcologyGameplayAbpCache;
		}
	}

	public static IGroupAiPatrol Create(Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiPatrol? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupAiPatrol
		{
			Instance = instance.Value
		};
	}
}

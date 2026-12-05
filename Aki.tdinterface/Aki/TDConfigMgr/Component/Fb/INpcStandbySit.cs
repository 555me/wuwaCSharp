using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcStandbySit : INpcStandbyShowMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcStandbySit Instance;

	private List<INpcLookAtConfig>? _LookAtConfigsCache;

	private bool _LookAtConfigsInited;

	private IMontageId? _RegisteredMontageIdCache;

	private bool _RegisteredMontageIdInited;

	public override ENpcStandbyShowMode Type => (ENpcStandbyShowMode)Instance.Type;

	public override List<INpcLookAtConfig>? LookAtConfigs
	{
		get
		{
			if (_LookAtConfigsInited)
			{
				return _LookAtConfigsCache;
			}
			_LookAtConfigsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int lookAtConfigsLength = Instance.LookAtConfigsLength;
			_LookAtConfigsCache = new List<INpcLookAtConfig>(lookAtConfigsLength);
			for (int i = 0; i < lookAtConfigsLength; i++)
			{
				_LookAtConfigsCache.Add(INpcLookAtConfig.Create(Instance.LookAtConfigs(i)));
			}
			return _LookAtConfigsCache;
		}
	}

	public virtual string? Montage => Instance.Montage;

	public virtual IMontageId? RegisteredMontageId
	{
		get
		{
			if (_RegisteredMontageIdInited)
			{
				return _RegisteredMontageIdCache;
			}
			_RegisteredMontageIdInited = true;
			_RegisteredMontageIdCache = IMontageId.Create(Instance.RegisteredMontageId);
			return _RegisteredMontageIdCache;
		}
	}

	public virtual int? FaceExpressionId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.FaceExpressionId;
		}
	}

	public virtual int PosEntityId => Instance.PosEntityId;

	public static INpcStandbySit Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcStandbySit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcStandbySit
		{
			Instance = instance.Value
		};
	}
}

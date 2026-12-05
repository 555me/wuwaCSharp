using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class GodKingFrequencyControllerComponent : IComponentBase
{
	private IGodKingFrequencyControllerComponent Instance;

	private List<int> _StatueEntityIdListCache;

	private bool _StatueEntityIdListInited;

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

	public virtual List<int> StatueEntityIdList
	{
		get
		{
			if (_StatueEntityIdListInited)
			{
				return _StatueEntityIdListCache;
			}
			_StatueEntityIdListInited = true;
			int statueEntityIdListLength = Instance.StatueEntityIdListLength;
			_StatueEntityIdListCache = new List<int>(statueEntityIdListLength);
			for (int i = 0; i < statueEntityIdListLength; i++)
			{
				_StatueEntityIdListCache.Add(Instance.StatueEntityIdList(i));
			}
			return _StatueEntityIdListCache;
		}
	}

	public virtual int InitialAttachStatue => Instance.InitialAttachStatue;

	public virtual int GodKingFrequencyEntity => Instance.GodKingFrequencyEntity;

	public virtual string AttachSocket => Instance.AttachSocket;

	public virtual float FlySpeed => Instance.FlySpeed;

	public virtual float MaxFlyTime => Instance.MaxFlyTime;

	public static GodKingFrequencyControllerComponent Create(IGodKingFrequencyControllerComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new GodKingFrequencyControllerComponent
		{
			Instance = instance.Value
		};
	}
}

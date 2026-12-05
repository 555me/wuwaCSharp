using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitBulletTypeFixedBulletId : IHitBulletType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypeFixedBulletId Instance;

	private List<long> _BulletIdCache;

	private bool _BulletIdInited;

	public override EHitBulletType Type => (EHitBulletType)Instance.Type;

	public virtual List<long> BulletId
	{
		get
		{
			if (_BulletIdInited)
			{
				return _BulletIdCache;
			}
			_BulletIdInited = true;
			int bulletIdLength = Instance.BulletIdLength;
			_BulletIdCache = new List<long>(bulletIdLength);
			for (int i = 0; i < bulletIdLength; i++)
			{
				_BulletIdCache.Add(Instance.BulletId(i));
			}
			return _BulletIdCache;
		}
	}

	public virtual bool? PlayerAttack
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PlayerAttack;
		}
	}

	public static IHitBulletTypeFixedBulletId Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletTypeFixedBulletId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitBulletTypeFixedBulletId
		{
			Instance = instance.Value
		};
	}
}

using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcStandbyShowFinitelyInfo
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcStandbyShowFinitelyInfo Instance;

	private IMontageId? _RegisteredMontageIdCache;

	private bool _RegisteredMontageIdInited;

	private IIgnoreEntityIdsCollision? _IgnoreEntityCollisionCache;

	private bool _IgnoreEntityCollisionInited;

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
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FaceExpressionId;
		}
	}

	public virtual int Time => Instance.Time;

	public virtual IIgnoreEntityIdsCollision? IgnoreEntityCollision
	{
		get
		{
			if (_IgnoreEntityCollisionInited)
			{
				return _IgnoreEntityCollisionCache;
			}
			_IgnoreEntityCollisionInited = true;
			_IgnoreEntityCollisionCache = IIgnoreEntityIdsCollision.Create(Instance.IgnoreEntityCollision);
			return _IgnoreEntityCollisionCache;
		}
	}

	public static INpcStandbyShowFinitelyInfo Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcStandbyShowFinitelyInfo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcStandbyShowFinitelyInfo
		{
			Instance = instance.Value
		};
	}
}

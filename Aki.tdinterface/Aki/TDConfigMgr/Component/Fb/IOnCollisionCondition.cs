using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IOnCollisionCondition : IBulletCreateCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IOnCollisionCondition Instance;

	private ITriggerCountConfig? _TriggerCountCache;

	private bool _TriggerCountInited;

	public override EBulletCreateCondition Type => (EBulletCreateCondition)Instance.Type;

	public override long BulletId => Instance.BulletId;

	public virtual ITriggerCountConfig? TriggerCount
	{
		get
		{
			if (_TriggerCountInited)
			{
				return _TriggerCountCache;
			}
			_TriggerCountInited = true;
			_TriggerCountCache = ITriggerCountConfig.Create(Instance.TriggerCount);
			return _TriggerCountCache;
		}
	}

	public static IOnCollisionCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IOnCollisionCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOnCollisionCondition
		{
			Instance = instance.Value
		};
	}
}

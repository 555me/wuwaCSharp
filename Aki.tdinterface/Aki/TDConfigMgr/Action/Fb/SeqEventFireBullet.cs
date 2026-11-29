using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SeqEventFireBullet : ActionParams
{
	private ISeqEventFireBullet Instance;

	public virtual long BulletId => Instance.BulletId;

	public static SeqEventFireBullet Create(ISeqEventFireBullet? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SeqEventFireBullet
		{
			Instance = instance.Value
		};
	}
}

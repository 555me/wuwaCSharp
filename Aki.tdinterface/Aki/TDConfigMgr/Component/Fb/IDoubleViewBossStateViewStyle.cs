using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDoubleViewBossStateViewStyle : IBossStateViewStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDoubleViewBossStateViewStyle Instance;

	private IMarkMainStateTextTarget? _MainStateTextTargetCache;

	private bool _MainStateTextTargetInited;

	public override EBossStateViewStyle Type => (EBossStateViewStyle)Instance.Type;

	public virtual EDoubleViewSlot Slot => (EDoubleViewSlot)Instance.Slot;

	public virtual IMarkMainStateTextTarget? MainStateTextTarget
	{
		get
		{
			if (_MainStateTextTargetInited)
			{
				return _MainStateTextTargetCache;
			}
			_MainStateTextTargetInited = true;
			_MainStateTextTargetCache = IMarkMainStateTextTarget.Create(Instance.MainStateTextTarget);
			return _MainStateTextTargetCache;
		}
	}

	public virtual int? BindMonsterEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.BindMonsterEntityId;
		}
	}

	public static IDoubleViewBossStateViewStyle Create(Aki.UniverseEditor.Interface.Fbs.Component.IDoubleViewBossStateViewStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDoubleViewBossStateViewStyle
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractStyleDarkTideDropItem : IInteractStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractStyleDarkTideDropItem Instance;

	private Aki.TDConfigMgr.Component.IDarkTideDropItemBase _DropItemTypeCache;

	private bool _DropItemTypeInited;

	public override EInteractStyleType Type => (EInteractStyleType)Instance.Type;

	public virtual Aki.TDConfigMgr.Component.IDarkTideDropItemBase DropItemType
	{
		get
		{
			if (_DropItemTypeInited)
			{
				return _DropItemTypeCache;
			}
			_DropItemTypeInited = true;
			_DropItemTypeCache = ComponentReadHelper.ReadIInteractStyleDarkTideDropItem_DropItemType(Instance);
			return _DropItemTypeCache;
		}
	}

	public static IInteractStyleDarkTideDropItem Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractStyleDarkTideDropItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractStyleDarkTideDropItem
		{
			Instance = instance.Value
		};
	}
}

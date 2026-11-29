using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class JigsawItem : IComponentBase
{
	private IJigsawItem Instance;

	private Aki.TDConfigMgr.Component.IFillType _FillCfgCache;

	private bool _FillCfgInited;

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

	public virtual Aki.TDConfigMgr.Component.IFillType FillCfg
	{
		get
		{
			if (_FillCfgInited)
			{
				return _FillCfgCache;
			}
			_FillCfgInited = true;
			_FillCfgCache = ComponentReadHelper.ReadJigsawItem_FillCfg(Instance);
			return _FillCfgCache;
		}
	}

	public static JigsawItem Create(IJigsawItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new JigsawItem
		{
			Instance = instance.Value
		};
	}
}

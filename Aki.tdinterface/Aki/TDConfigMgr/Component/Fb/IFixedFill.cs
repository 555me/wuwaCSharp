using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFixedFill : IFillType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFixedFill Instance;

	private IPieceIndex? _CentreCache;

	private bool _CentreInited;

	private IJigsawConfig? _ConfigCache;

	private bool _ConfigInited;

	public override EFillType Type => (EFillType)Instance.Type;

	public virtual int? ModelId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ModelId;
		}
	}

	public virtual IPieceIndex Centre
	{
		get
		{
			if (_CentreInited)
			{
				return _CentreCache;
			}
			_CentreInited = true;
			_CentreCache = IPieceIndex.Create(Instance.Centre);
			return _CentreCache;
		}
	}

	public virtual IJigsawConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = IJigsawConfig.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static IFixedFill Create(Aki.UniverseEditor.Interface.Fbs.Component.IFixedFill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFixedFill
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILoopSeasonChange : IClientSetSeasonStateConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILoopSeasonChange Instance;

	private ISeasonLoopConfig? _SpringConfigCache;

	private bool _SpringConfigInited;

	private ISeasonLoopConfig? _SummerConfigCache;

	private bool _SummerConfigInited;

	private ISeasonLoopConfig? _AutumnConfigCache;

	private bool _AutumnConfigInited;

	private ISeasonLoopConfig? _WinterConfigCache;

	private bool _WinterConfigInited;

	public override EClientSetSeasonStateType Type => (EClientSetSeasonStateType)Instance.Type;

	public virtual bool EnableLoop => Instance.EnableLoop;

	public virtual ISeasonLoopConfig SpringConfig
	{
		get
		{
			if (_SpringConfigInited)
			{
				return _SpringConfigCache;
			}
			_SpringConfigInited = true;
			_SpringConfigCache = ISeasonLoopConfig.Create(Instance.SpringConfig);
			return _SpringConfigCache;
		}
	}

	public virtual ISeasonLoopConfig SummerConfig
	{
		get
		{
			if (_SummerConfigInited)
			{
				return _SummerConfigCache;
			}
			_SummerConfigInited = true;
			_SummerConfigCache = ISeasonLoopConfig.Create(Instance.SummerConfig);
			return _SummerConfigCache;
		}
	}

	public virtual ISeasonLoopConfig AutumnConfig
	{
		get
		{
			if (_AutumnConfigInited)
			{
				return _AutumnConfigCache;
			}
			_AutumnConfigInited = true;
			_AutumnConfigCache = ISeasonLoopConfig.Create(Instance.AutumnConfig);
			return _AutumnConfigCache;
		}
	}

	public virtual ISeasonLoopConfig WinterConfig
	{
		get
		{
			if (_WinterConfigInited)
			{
				return _WinterConfigCache;
			}
			_WinterConfigInited = true;
			_WinterConfigCache = ISeasonLoopConfig.Create(Instance.WinterConfig);
			return _WinterConfigCache;
		}
	}

	public static ILoopSeasonChange Create(Aki.UniverseEditor.Interface.Fbs.Action.ILoopSeasonChange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILoopSeasonChange
		{
			Instance = instance.Value
		};
	}
}

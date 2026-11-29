using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorRadioUiFunction : EnableFunction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorRadioUiFunction Instance;

	private Aki.TDConfigMgr.Action.IMotorRadioOperationRestriction _DisplayModeCache;

	private bool _DisplayModeInited;

	public override EEnableFunctionType Type => (EEnableFunctionType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.IMotorRadioOperationRestriction DisplayMode
	{
		get
		{
			if (_DisplayModeInited)
			{
				return _DisplayModeCache;
			}
			_DisplayModeInited = true;
			_DisplayModeCache = ActionReadHelper.ReadIMotorRadioUiFunction_DisplayMode(Instance);
			return _DisplayModeCache;
		}
	}

	public static IMotorRadioUiFunction Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorRadioUiFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorRadioUiFunction
		{
			Instance = instance.Value
		};
	}
}

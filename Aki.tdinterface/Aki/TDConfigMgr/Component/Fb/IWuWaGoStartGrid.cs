using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoStartGrid : IWuWaGoEntityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoStartGrid Instance;

	private IWuWaGoGridLinkData? _LinkDataCache;

	private bool _LinkDataInited;

	private List<Aki.TDConfigMgr.Component.IWuWaGoHintStepBase>? _HintStepsCache;

	private bool _HintStepsInited;

	public override EWuWaGoEntityType Type => (EWuWaGoEntityType)Instance.Type;

	public virtual IWuWaGoGridLinkData LinkData
	{
		get
		{
			if (_LinkDataInited)
			{
				return _LinkDataCache;
			}
			_LinkDataInited = true;
			_LinkDataCache = IWuWaGoGridLinkData.Create(Instance.LinkData);
			return _LinkDataCache;
		}
	}

	public virtual List<Aki.TDConfigMgr.Component.IWuWaGoHintStepBase>? HintSteps
	{
		get
		{
			if (_HintStepsInited)
			{
				return _HintStepsCache;
			}
			_HintStepsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			_HintStepsCache = ComponentReadHelper.ReadIWuWaGoStartGrid_HintSteps(Instance);
			return _HintStepsCache;
		}
	}

	public static IWuWaGoStartGrid Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoStartGrid? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoStartGrid
		{
			Instance = instance.Value
		};
	}
}

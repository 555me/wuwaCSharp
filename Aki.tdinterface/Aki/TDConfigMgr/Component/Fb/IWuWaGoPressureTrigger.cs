using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoPressureTrigger : IWuWaGoEntityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoPressureTrigger Instance;

	private IWuWaGoGridLinkData? _LinkDataCache;

	private bool _LinkDataInited;

	private List<ActionInfo> _EnterActionListCache;

	private bool _EnterActionListInited;

	private List<ActionInfo> _ExitActionListCache;

	private bool _ExitActionListInited;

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

	public virtual List<ActionInfo> EnterActionList
	{
		get
		{
			if (_EnterActionListInited)
			{
				return _EnterActionListCache;
			}
			_EnterActionListInited = true;
			int enterActionListLength = Instance.EnterActionListLength;
			_EnterActionListCache = new List<ActionInfo>(enterActionListLength);
			for (int i = 0; i < enterActionListLength; i++)
			{
				_EnterActionListCache.Add(ActionInfo.Create(Instance.EnterActionList(i)));
			}
			return _EnterActionListCache;
		}
	}

	public virtual List<ActionInfo> ExitActionList
	{
		get
		{
			if (_ExitActionListInited)
			{
				return _ExitActionListCache;
			}
			_ExitActionListInited = true;
			int exitActionListLength = Instance.ExitActionListLength;
			_ExitActionListCache = new List<ActionInfo>(exitActionListLength);
			for (int i = 0; i < exitActionListLength; i++)
			{
				_ExitActionListCache.Add(ActionInfo.Create(Instance.ExitActionList(i)));
			}
			return _ExitActionListCache;
		}
	}

	public static IWuWaGoPressureTrigger Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoPressureTrigger? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoPressureTrigger
		{
			Instance = instance.Value
		};
	}
}

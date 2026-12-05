using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonBtOverride
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtOverride Instance;

	private List<ICommonBtPlaceholder> _OverridePlaceholdersCache;

	private bool _OverridePlaceholdersInited;

	private List<ICommonBtClientOverrideData> _ClientOverrideDataCache;

	private bool _ClientOverrideDataInited;

	public virtual int CommonBtId => Instance.CommonBtId;

	public virtual List<ICommonBtPlaceholder> OverridePlaceholders
	{
		get
		{
			if (_OverridePlaceholdersInited)
			{
				return _OverridePlaceholdersCache;
			}
			_OverridePlaceholdersInited = true;
			int overridePlaceholdersLength = Instance.OverridePlaceholdersLength;
			_OverridePlaceholdersCache = new List<ICommonBtPlaceholder>(overridePlaceholdersLength);
			for (int i = 0; i < overridePlaceholdersLength; i++)
			{
				_OverridePlaceholdersCache.Add(ICommonBtPlaceholder.Create(Instance.OverridePlaceholders(i)));
			}
			return _OverridePlaceholdersCache;
		}
	}

	public virtual List<ICommonBtClientOverrideData> ClientOverrideData
	{
		get
		{
			if (_ClientOverrideDataInited)
			{
				return _ClientOverrideDataCache;
			}
			_ClientOverrideDataInited = true;
			int clientOverrideDataLength = Instance.ClientOverrideDataLength;
			_ClientOverrideDataCache = new List<ICommonBtClientOverrideData>(clientOverrideDataLength);
			for (int i = 0; i < clientOverrideDataLength; i++)
			{
				_ClientOverrideDataCache.Add(ICommonBtClientOverrideData.Create(Instance.ClientOverrideData(i)));
			}
			return _ClientOverrideDataCache;
		}
	}

	public static ICommonBtOverride Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtOverride? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonBtOverride
		{
			Instance = instance.Value
		};
	}
}

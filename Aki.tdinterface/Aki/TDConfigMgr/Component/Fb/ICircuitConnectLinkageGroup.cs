using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectLinkageGroup
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectLinkageGroup Instance;

	private List<ETurntableConnectorDisk> _LinkedDisksCache;

	private bool _LinkedDisksInited;

	public virtual ETurntableConnectorDisk MainDisk => (ETurntableConnectorDisk)Instance.MainDisk;

	public virtual List<ETurntableConnectorDisk> LinkedDisks
	{
		get
		{
			if (_LinkedDisksInited)
			{
				return _LinkedDisksCache;
			}
			_LinkedDisksInited = true;
			int linkedDisksLength = Instance.LinkedDisksLength;
			_LinkedDisksCache = new List<ETurntableConnectorDisk>(linkedDisksLength);
			for (int i = 0; i < linkedDisksLength; i++)
			{
				_LinkedDisksCache.Add((ETurntableConnectorDisk)Instance.LinkedDisks(i));
			}
			return _LinkedDisksCache;
		}
	}

	public static ICircuitConnectLinkageGroup Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectLinkageGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectLinkageGroup
		{
			Instance = instance.Value
		};
	}
}

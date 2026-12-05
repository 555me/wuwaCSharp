using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWuWaGoMovableFloor : IWuWaGoEntityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoMovableFloor Instance;

	private IWuWaGoGridLinkData? _LinkDataCache;

	private bool _LinkDataInited;

	private IWuWaGoGridLinkData? _GearLinkDataCache;

	private bool _GearLinkDataInited;

	private List<IWuWaGoMovableGridStatePos> _MoveDataCache;

	private bool _MoveDataInited;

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

	public virtual IWuWaGoGridLinkData? GearLinkData
	{
		get
		{
			if (_GearLinkDataInited)
			{
				return _GearLinkDataCache;
			}
			_GearLinkDataInited = true;
			_GearLinkDataCache = IWuWaGoGridLinkData.Create(Instance.GearLinkData);
			return _GearLinkDataCache;
		}
	}

	public virtual List<IWuWaGoMovableGridStatePos> MoveData
	{
		get
		{
			if (_MoveDataInited)
			{
				return _MoveDataCache;
			}
			_MoveDataInited = true;
			int moveDataLength = Instance.MoveDataLength;
			_MoveDataCache = new List<IWuWaGoMovableGridStatePos>(moveDataLength);
			for (int i = 0; i < moveDataLength; i++)
			{
				_MoveDataCache.Add(IWuWaGoMovableGridStatePos.Create(Instance.MoveData(i)));
			}
			return _MoveDataCache;
		}
	}

	public static IWuWaGoMovableFloor Create(Aki.UniverseEditor.Interface.Fbs.Component.IWuWaGoMovableFloor? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWuWaGoMovableFloor
		{
			Instance = instance.Value
		};
	}
}

using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMovablePlatformVehicleFeature : IVehicleFeature
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMovablePlatformVehicleFeature Instance;

	private List<int> _PlayerAttachTagsCache;

	private bool _PlayerAttachTagsInited;

	public override EVehicleFeatureFlag Type => (EVehicleFeatureFlag)Instance.Type;

	public virtual List<int> PlayerAttachTags
	{
		get
		{
			if (_PlayerAttachTagsInited)
			{
				return _PlayerAttachTagsCache;
			}
			_PlayerAttachTagsInited = true;
			int playerAttachTagsLength = Instance.PlayerAttachTagsLength;
			_PlayerAttachTagsCache = new List<int>(playerAttachTagsLength);
			for (int i = 0; i < playerAttachTagsLength; i++)
			{
				_PlayerAttachTagsCache.Add(Instance.PlayerAttachTags(i));
			}
			return _PlayerAttachTagsCache;
		}
	}

	public virtual int SafePointId => Instance.SafePointId;

	public static IMovablePlatformVehicleFeature Create(Aki.UniverseEditor.Interface.Fbs.Component.IMovablePlatformVehicleFeature? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMovablePlatformVehicleFeature
		{
			Instance = instance.Value
		};
	}
}

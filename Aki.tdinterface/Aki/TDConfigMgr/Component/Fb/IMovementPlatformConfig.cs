using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMovementPlatformConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMovementPlatformConfig Instance;

	private List<int>? _PlayerAttachTagsCache;

	private bool _PlayerAttachTagsInited;

	public virtual List<int>? PlayerAttachTags
	{
		get
		{
			if (_PlayerAttachTagsInited)
			{
				return _PlayerAttachTagsCache;
			}
			_PlayerAttachTagsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int playerAttachTagsLength = Instance.PlayerAttachTagsLength;
			_PlayerAttachTagsCache = new List<int>(playerAttachTagsLength);
			for (int i = 0; i < playerAttachTagsLength; i++)
			{
				_PlayerAttachTagsCache.Add(Instance.PlayerAttachTags(i));
			}
			return _PlayerAttachTagsCache;
		}
	}

	public virtual int? SafePointId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.SafePointId;
		}
	}

	public static IMovementPlatformConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMovementPlatformConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMovementPlatformConfig
		{
			Instance = instance.Value
		};
	}
}

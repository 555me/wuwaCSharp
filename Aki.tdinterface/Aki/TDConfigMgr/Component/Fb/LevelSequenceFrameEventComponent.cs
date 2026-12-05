using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class LevelSequenceFrameEventComponent : IComponentBase
{
	private ILevelSequenceFrameEventComponent Instance;

	private List<ILevelSequenceSectionInfo> _ForwardSectionsCache;

	private bool _ForwardSectionsInited;

	private List<ILevelSequenceSectionInfo> _BackWardSectionsCache;

	private bool _BackWardSectionsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<ILevelSequenceSectionInfo> ForwardSections
	{
		get
		{
			if (_ForwardSectionsInited)
			{
				return _ForwardSectionsCache;
			}
			_ForwardSectionsInited = true;
			int forwardSectionsLength = Instance.ForwardSectionsLength;
			_ForwardSectionsCache = new List<ILevelSequenceSectionInfo>(forwardSectionsLength);
			for (int i = 0; i < forwardSectionsLength; i++)
			{
				_ForwardSectionsCache.Add(ILevelSequenceSectionInfo.Create(Instance.ForwardSections(i)));
			}
			return _ForwardSectionsCache;
		}
	}

	public virtual List<ILevelSequenceSectionInfo> BackWardSections
	{
		get
		{
			if (_BackWardSectionsInited)
			{
				return _BackWardSectionsCache;
			}
			_BackWardSectionsInited = true;
			int backWardSectionsLength = Instance.BackWardSectionsLength;
			_BackWardSectionsCache = new List<ILevelSequenceSectionInfo>(backWardSectionsLength);
			for (int i = 0; i < backWardSectionsLength; i++)
			{
				_BackWardSectionsCache.Add(ILevelSequenceSectionInfo.Create(Instance.BackWardSections(i)));
			}
			return _BackWardSectionsCache;
		}
	}

	public static LevelSequenceFrameEventComponent Create(ILevelSequenceFrameEventComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LevelSequenceFrameEventComponent
		{
			Instance = instance.Value
		};
	}
}

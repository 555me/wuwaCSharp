using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class LevelSequenceFrameEventComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.LevelSequenceFrameEventComponent? FbInstance;

	protected new LevelSequenceFrameEventComponent_SetValue? PocoInterface;

	private List<ILevelSequenceSectionInfo> _ForwardSectionsCache;

	private bool _ForwardSectionsInited;

	private List<ILevelSequenceSectionInfo> _BackWardSectionsCache;

	private bool _BackWardSectionsInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual List<ILevelSequenceSectionInfo> ForwardSections
	{
		get
		{
			if (_ForwardSectionsInited)
			{
				return _ForwardSectionsCache;
			}
			_ForwardSectionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ILevelSequenceSectionInfo> forwardSections = FbInstance.ForwardSections;
				if (forwardSections != null)
				{
					_ForwardSectionsCache = new List<ILevelSequenceSectionInfo>(forwardSections.Count);
					for (int i = 0; i < forwardSections.Count; i++)
					{
						_ForwardSectionsCache.Add(ILevelSequenceSectionInfo.Create(forwardSections[i]));
					}
				}
			}
			else
			{
				_ForwardSectionsCache = PocoInterface?.ForwardSections;
			}
			return _ForwardSectionsCache;
		}
		set
		{
			GetOrCreatePoco().ForwardSections = value;
			_ForwardSectionsInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ILevelSequenceSectionInfo> backWardSections = FbInstance.BackWardSections;
				if (backWardSections != null)
				{
					_BackWardSectionsCache = new List<ILevelSequenceSectionInfo>(backWardSections.Count);
					for (int i = 0; i < backWardSections.Count; i++)
					{
						_BackWardSectionsCache.Add(ILevelSequenceSectionInfo.Create(backWardSections[i]));
					}
				}
			}
			else
			{
				_BackWardSectionsCache = PocoInterface?.BackWardSections;
			}
			return _BackWardSectionsCache;
		}
		set
		{
			GetOrCreatePoco().BackWardSections = value;
			_BackWardSectionsInited = false;
		}
	}

	private LevelSequenceFrameEventComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LevelSequenceFrameEventComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LevelSequenceFrameEventComponent_SetValue());
	}

	public static LevelSequenceFrameEventComponent Create(Aki.TDConfigMgr.Component.Fb.LevelSequenceFrameEventComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LevelSequenceFrameEventComponent
		{
			FbInstance = instance
		};
	}

	public static LevelSequenceFrameEventComponent CreateFromSetValue(LevelSequenceFrameEventComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LevelSequenceFrameEventComponent
		{
			PocoInterface = value
		};
	}

	public new LevelSequenceFrameEventComponent_SetValue ToSetValue()
	{
		return new LevelSequenceFrameEventComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			ForwardSections = ForwardSections,
			BackWardSections = BackWardSections
		};
	}
}

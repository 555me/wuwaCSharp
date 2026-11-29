using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableSectionalUi : IUiOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableSectionalUi Instance;

	private List<EUiElement>? _AlwaysShowUiSectionsCache;

	private bool _AlwaysShowUiSectionsInited;

	public override EUiOperationType Type => (EUiOperationType)Instance.Type;

	public virtual bool? ShowMiniMap
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ShowMiniMap;
		}
	}

	public virtual bool? ShowQuestTrack
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ShowQuestTrack;
		}
	}

	public virtual bool? ShowEsc
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.ShowEsc;
		}
	}

	public virtual bool? ShowSystem
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.ShowSystem;
		}
	}

	public virtual bool? ShowScreenEffect
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.ShowScreenEffect;
		}
	}

	public virtual bool? ShowRoleFormation
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.ShowRoleFormation;
		}
	}

	public virtual bool? ShowRoleStatus
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.ShowRoleStatus;
		}
	}

	public virtual bool? ShowBossStatus
	{
		get
		{
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			return Instance.ShowBossStatus;
		}
	}

	public virtual bool? ShowGuideLayer
	{
		get
		{
			if ((Instance.NullMask & 0x100) == 0)
			{
				return null;
			}
			return Instance.ShowGuideLayer;
		}
	}

	public virtual bool? ShowMonsterHpBar
	{
		get
		{
			if ((Instance.NullMask & 0x200) == 0)
			{
				return null;
			}
			return Instance.ShowMonsterHpBar;
		}
	}

	public virtual bool? ShowDamageText
	{
		get
		{
			if ((Instance.NullMask & 0x400) == 0)
			{
				return null;
			}
			return Instance.ShowDamageText;
		}
	}

	public virtual bool? ShowPing
	{
		get
		{
			if ((Instance.NullMask & 0x800) == 0)
			{
				return null;
			}
			return Instance.ShowPing;
		}
	}

	public virtual bool? ShowOther
	{
		get
		{
			if ((Instance.NullMask & 0x1000) == 0)
			{
				return null;
			}
			return Instance.ShowOther;
		}
	}

	public virtual List<EUiElement>? AlwaysShowUiSections
	{
		get
		{
			if (_AlwaysShowUiSectionsInited)
			{
				return _AlwaysShowUiSectionsCache;
			}
			_AlwaysShowUiSectionsInited = true;
			if ((Instance.NullMask & 0x2000) == 0)
			{
				return null;
			}
			int alwaysShowUiSectionsLength = Instance.AlwaysShowUiSectionsLength;
			_AlwaysShowUiSectionsCache = new List<EUiElement>(alwaysShowUiSectionsLength);
			for (int i = 0; i < alwaysShowUiSectionsLength; i++)
			{
				_AlwaysShowUiSectionsCache.Add((EUiElement)Instance.AlwaysShowUiSections(i));
			}
			return _AlwaysShowUiSectionsCache;
		}
	}

	public virtual bool? ShowPositionOfficial
	{
		get
		{
			if ((Instance.NullMask & 0x4000) == 0)
			{
				return null;
			}
			return Instance.ShowPositionOfficial;
		}
	}

	public static IEnableSectionalUi Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableSectionalUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableSectionalUi
		{
			Instance = instance.Value
		};
	}
}

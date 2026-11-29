using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IEnableSectionalUiConverter))]
public class IEnableSectionalUi : IUiOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableSectionalUi? FbInstance;

	protected new IEnableSectionalUi_SetValue? PocoInterface;

	public override EUiOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUiOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool? ShowMiniMap
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowMiniMap;
			}
			return PocoInterface?.ShowMiniMap;
		}
		set
		{
			GetOrCreatePoco().ShowMiniMap = value;
		}
	}

	public virtual bool? ShowQuestTrack
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowQuestTrack;
			}
			return PocoInterface?.ShowQuestTrack;
		}
		set
		{
			GetOrCreatePoco().ShowQuestTrack = value;
		}
	}

	public virtual bool? ShowEsc
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowEsc;
			}
			return PocoInterface?.ShowEsc;
		}
		set
		{
			GetOrCreatePoco().ShowEsc = value;
		}
	}

	public virtual bool? ShowSystem
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowSystem;
			}
			return PocoInterface?.ShowSystem;
		}
		set
		{
			GetOrCreatePoco().ShowSystem = value;
		}
	}

	public virtual bool? ShowScreenEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowScreenEffect;
			}
			return PocoInterface?.ShowScreenEffect;
		}
		set
		{
			GetOrCreatePoco().ShowScreenEffect = value;
		}
	}

	public virtual bool? ShowRoleFormation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowRoleFormation;
			}
			return PocoInterface?.ShowRoleFormation;
		}
		set
		{
			GetOrCreatePoco().ShowRoleFormation = value;
		}
	}

	public virtual bool? ShowRoleStatus
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowRoleStatus;
			}
			return PocoInterface?.ShowRoleStatus;
		}
		set
		{
			GetOrCreatePoco().ShowRoleStatus = value;
		}
	}

	public virtual bool? ShowBossStatus
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowBossStatus;
			}
			return PocoInterface?.ShowBossStatus;
		}
		set
		{
			GetOrCreatePoco().ShowBossStatus = value;
		}
	}

	public virtual bool? ShowGuideLayer
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowGuideLayer;
			}
			return PocoInterface?.ShowGuideLayer;
		}
		set
		{
			GetOrCreatePoco().ShowGuideLayer = value;
		}
	}

	public virtual bool? ShowMonsterHpBar
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowMonsterHpBar;
			}
			return PocoInterface?.ShowMonsterHpBar;
		}
		set
		{
			GetOrCreatePoco().ShowMonsterHpBar = value;
		}
	}

	public virtual bool? ShowDamageText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowDamageText;
			}
			return PocoInterface?.ShowDamageText;
		}
		set
		{
			GetOrCreatePoco().ShowDamageText = value;
		}
	}

	public virtual bool? ShowPing
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowPing;
			}
			return PocoInterface?.ShowPing;
		}
		set
		{
			GetOrCreatePoco().ShowPing = value;
		}
	}

	public virtual bool? ShowOther
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowOther;
			}
			return PocoInterface?.ShowOther;
		}
		set
		{
			GetOrCreatePoco().ShowOther = value;
		}
	}

	public virtual List<EUiElement>? AlwaysShowUiSections
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AlwaysShowUiSections;
			}
			return PocoInterface?.AlwaysShowUiSections;
		}
		set
		{
			GetOrCreatePoco().AlwaysShowUiSections = value;
		}
	}

	public virtual bool? ShowPositionOfficial
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowPositionOfficial;
			}
			return PocoInterface?.ShowPositionOfficial;
		}
		set
		{
			GetOrCreatePoco().ShowPositionOfficial = value;
		}
	}

	private IEnableSectionalUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableSectionalUi 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableSectionalUi_SetValue());
	}

	public static IEnableSectionalUi Create(Aki.TDConfigMgr.Action.Fb.IEnableSectionalUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableSectionalUi
		{
			FbInstance = instance
		};
	}

	public static IEnableSectionalUi CreateFromSetValue(IEnableSectionalUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableSectionalUi
		{
			PocoInterface = value
		};
	}

	public new IEnableSectionalUi_SetValue ToSetValue()
	{
		return new IEnableSectionalUi_SetValue
		{
			Type = Type,
			ShowMiniMap = ShowMiniMap,
			ShowQuestTrack = ShowQuestTrack,
			ShowEsc = ShowEsc,
			ShowSystem = ShowSystem,
			ShowScreenEffect = ShowScreenEffect,
			ShowRoleFormation = ShowRoleFormation,
			ShowRoleStatus = ShowRoleStatus,
			ShowBossStatus = ShowBossStatus,
			ShowGuideLayer = ShowGuideLayer,
			ShowMonsterHpBar = ShowMonsterHpBar,
			ShowDamageText = ShowDamageText,
			ShowPing = ShowPing,
			ShowOther = ShowOther,
			AlwaysShowUiSections = AlwaysShowUiSections,
			ShowPositionOfficial = ShowPositionOfficial
		};
	}
}

using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackReturnDungeon
{
	protected Aki.TDConfigMgr.Quest.Fb.ITrackReturnDungeon? FbInstance;

	protected ITrackReturnDungeon_SetValue? PocoInterface;

	public virtual int DungeonId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DungeonId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DungeonId;
		}
		set
		{
			GetOrCreatePoco().DungeonId = value;
		}
	}

	public virtual bool? IsRegroup
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsRegroup;
			}
			return PocoInterface?.IsRegroup;
		}
		set
		{
			GetOrCreatePoco().IsRegroup = value;
		}
	}

	public virtual ITeleportTransitionType? TransitionOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionOption;
			}
			return PocoInterface?.TransitionOption;
		}
		set
		{
			GetOrCreatePoco().TransitionOption = value;
		}
	}

	public virtual string? TidTip
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidTip;
			}
			return PocoInterface?.TidTip;
		}
		set
		{
			GetOrCreatePoco().TidTip = value;
		}
	}

	public virtual string? EdTidTip
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidTip;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidTip = value;
		}
	}

	private ITrackReturnDungeon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackReturnDungeon 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackReturnDungeon_SetValue());
	}

	public static ITrackReturnDungeon Create(Aki.TDConfigMgr.Quest.Fb.ITrackReturnDungeon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackReturnDungeon
		{
			FbInstance = instance
		};
	}

	public static ITrackReturnDungeon CreateFromSetValue(ITrackReturnDungeon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackReturnDungeon
		{
			PocoInterface = value
		};
	}

	public ITrackReturnDungeon_SetValue ToSetValue()
	{
		return new ITrackReturnDungeon_SetValue
		{
			DungeonId = DungeonId,
			IsRegroup = IsRegroup,
			TransitionOption = TransitionOption,
			TidTip = TidTip,
			EdTidTip = EdTidTip
		};
	}
}

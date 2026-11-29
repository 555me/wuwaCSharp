using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IEavesdropGamePlayConfig : ISpecialGamePlayConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IEavesdropGamePlayConfig? FbInstance;

	protected new IEavesdropGamePlayConfig_SetValue? PocoInterface;

	public override ESpecialGamePlayConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialGamePlayConfigType.Stalking;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EavesdropEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EavesdropEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EavesdropEntityId;
		}
		set
		{
			GetOrCreatePoco().EavesdropEntityId = value;
		}
	}

	public virtual int HintRangeEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HintRangeEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.HintRangeEntityId;
		}
		set
		{
			GetOrCreatePoco().HintRangeEntityId = value;
		}
	}

	public virtual int ListenableRangeEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ListenableRangeEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ListenableRangeEntityId;
		}
		set
		{
			GetOrCreatePoco().ListenableRangeEntityId = value;
		}
	}

	public virtual int TooCloseRangeEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TooCloseRangeEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TooCloseRangeEntityId;
		}
		set
		{
			GetOrCreatePoco().TooCloseRangeEntityId = value;
		}
	}

	public virtual int HintTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HintTag;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.HintTag;
		}
		set
		{
			GetOrCreatePoco().HintTag = value;
		}
	}

	public virtual int ListenableTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ListenableTag;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ListenableTag;
		}
		set
		{
			GetOrCreatePoco().ListenableTag = value;
		}
	}

	public virtual int TooCloseTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TooCloseTag;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TooCloseTag;
		}
		set
		{
			GetOrCreatePoco().TooCloseTag = value;
		}
	}

	public virtual int ListenedTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ListenedTag;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ListenedTag;
		}
		set
		{
			GetOrCreatePoco().ListenedTag = value;
		}
	}

	public virtual int? EavesdroppingTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EavesdroppingTag;
			}
			return PocoInterface?.EavesdroppingTag;
		}
		set
		{
			GetOrCreatePoco().EavesdroppingTag = value;
		}
	}

	public virtual bool? BlockInteractOnListen
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlockInteractOnListen;
			}
			return PocoInterface?.BlockInteractOnListen;
		}
		set
		{
			GetOrCreatePoco().BlockInteractOnListen = value;
		}
	}

	private IEavesdropGamePlayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEavesdropGamePlayConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEavesdropGamePlayConfig_SetValue());
	}

	public static IEavesdropGamePlayConfig Create(Aki.TDConfigMgr.Quest.Fb.IEavesdropGamePlayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEavesdropGamePlayConfig
		{
			FbInstance = instance
		};
	}

	public static IEavesdropGamePlayConfig CreateFromSetValue(IEavesdropGamePlayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEavesdropGamePlayConfig
		{
			PocoInterface = value
		};
	}

	public new IEavesdropGamePlayConfig_SetValue ToSetValue()
	{
		return new IEavesdropGamePlayConfig_SetValue
		{
			Type = Type,
			EavesdropEntityId = EavesdropEntityId,
			HintRangeEntityId = HintRangeEntityId,
			ListenableRangeEntityId = ListenableRangeEntityId,
			TooCloseRangeEntityId = TooCloseRangeEntityId,
			HintTag = HintTag,
			ListenableTag = ListenableTag,
			TooCloseTag = TooCloseTag,
			ListenedTag = ListenedTag,
			EavesdroppingTag = EavesdroppingTag,
			BlockInteractOnListen = BlockInteractOnListen
		};
	}
}

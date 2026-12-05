using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITetrisPlayModeMainLine : ITetrisPlayModeBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITetrisPlayModeMainLine? FbInstance;

	protected new ITetrisPlayModeMainLine_SetValue? PocoInterface;

	public override ETetrisPlayMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETetrisPlayMode.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual string EntityState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EntityState;
		}
		set
		{
			GetOrCreatePoco().EntityState = value;
		}
	}

	public virtual int? FieldHeight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FieldHeight;
			}
			return PocoInterface?.FieldHeight;
		}
		set
		{
			GetOrCreatePoco().FieldHeight = value;
		}
	}

	private ITetrisPlayModeMainLine_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITetrisPlayModeMainLine 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITetrisPlayModeMainLine_SetValue());
	}

	public static ITetrisPlayModeMainLine Create(Aki.TDConfigMgr.Quest.Fb.ITetrisPlayModeMainLine? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITetrisPlayModeMainLine
		{
			FbInstance = instance
		};
	}

	public static ITetrisPlayModeMainLine CreateFromSetValue(ITetrisPlayModeMainLine_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITetrisPlayModeMainLine
		{
			PocoInterface = value
		};
	}

	public new ITetrisPlayModeMainLine_SetValue ToSetValue()
	{
		return new ITetrisPlayModeMainLine_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			EntityState = EntityState,
			FieldHeight = FieldHeight
		};
	}
}

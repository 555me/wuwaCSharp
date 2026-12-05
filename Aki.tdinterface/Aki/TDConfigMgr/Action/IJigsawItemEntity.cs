using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IJigsawItemEntity : IResetEntityConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IJigsawItemEntity? FbInstance;

	protected new IJigsawItemEntity_SetValue? PocoInterface;

	public override EResetEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EResetEntityType.TeleControl;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	private IJigsawItemEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IJigsawItemEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IJigsawItemEntity_SetValue());
	}

	public static IJigsawItemEntity Create(Aki.TDConfigMgr.Action.Fb.IJigsawItemEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IJigsawItemEntity
		{
			FbInstance = instance
		};
	}

	public static IJigsawItemEntity CreateFromSetValue(IJigsawItemEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IJigsawItemEntity
		{
			PocoInterface = value
		};
	}

	public new IJigsawItemEntity_SetValue ToSetValue()
	{
		return new IJigsawItemEntity_SetValue
		{
			Type = Type,
			EntityIds = EntityIds
		};
	}
}

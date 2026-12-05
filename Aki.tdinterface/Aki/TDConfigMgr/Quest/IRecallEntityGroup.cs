using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRecallEntityGroup
{
	protected Aki.TDConfigMgr.Quest.Fb.IRecallEntityGroup? FbInstance;

	protected IRecallEntityGroup_SetValue? PocoInterface;

	public virtual int Index
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Index;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Index;
		}
		set
		{
			GetOrCreatePoco().Index = value;
		}
	}

	public virtual string Source
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Source;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Source;
		}
		set
		{
			GetOrCreatePoco().Source = value;
		}
	}

	public virtual int LevelId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LevelId;
		}
		set
		{
			GetOrCreatePoco().LevelId = value;
		}
	}

	public virtual List<int> Entities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Entities;
			}
			return PocoInterface?.Entities;
		}
		set
		{
			GetOrCreatePoco().Entities = value;
		}
	}

	private IRecallEntityGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRecallEntityGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRecallEntityGroup_SetValue());
	}

	public static IRecallEntityGroup Create(Aki.TDConfigMgr.Quest.Fb.IRecallEntityGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRecallEntityGroup
		{
			FbInstance = instance
		};
	}

	public static IRecallEntityGroup CreateFromSetValue(IRecallEntityGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRecallEntityGroup
		{
			PocoInterface = value
		};
	}

	public IRecallEntityGroup_SetValue ToSetValue()
	{
		return new IRecallEntityGroup_SetValue
		{
			Index = Index,
			Source = Source,
			LevelId = LevelId,
			Entities = Entities
		};
	}
}

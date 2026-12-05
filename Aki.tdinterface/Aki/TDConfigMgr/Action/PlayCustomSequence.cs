using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayCustomSequence : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayCustomSequence? FbInstance;

	protected PlayCustomSequence_SetValue? PocoInterface;

	public virtual int CustomSeqId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CustomSeqId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CustomSeqId;
		}
		set
		{
			GetOrCreatePoco().CustomSeqId = value;
		}
	}

	public virtual List<int> WhoIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WhoIds;
			}
			return PocoInterface?.WhoIds;
		}
		set
		{
			GetOrCreatePoco().WhoIds = value;
		}
	}

	public virtual bool? ResetCamera
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResetCamera;
			}
			return PocoInterface?.ResetCamera;
		}
		set
		{
			GetOrCreatePoco().ResetCamera = value;
		}
	}

	private PlayCustomSequence_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayCustomSequence 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayCustomSequence_SetValue());
	}

	public static PlayCustomSequence Create(Aki.TDConfigMgr.Action.Fb.PlayCustomSequence? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayCustomSequence
		{
			FbInstance = instance
		};
	}

	public static PlayCustomSequence CreateFromSetValue(PlayCustomSequence_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayCustomSequence
		{
			PocoInterface = value
		};
	}

	public PlayCustomSequence_SetValue ToSetValue()
	{
		return new PlayCustomSequence_SetValue
		{
			CustomSeqId = CustomSeqId,
			WhoIds = WhoIds,
			ResetCamera = ResetCamera
		};
	}
}

using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2SuccessCameraRestriction
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2SuccessCameraRestriction? FbInstance;

	protected ITakePhoto2SuccessCameraRestriction_SetValue? PocoInterface;

	public virtual int RevealEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RevealEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RevealEntityId;
		}
		set
		{
			GetOrCreatePoco().RevealEntityId = value;
		}
	}

	public virtual string RevealTriggerState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RevealTriggerState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.RevealTriggerState;
		}
		set
		{
			GetOrCreatePoco().RevealTriggerState = value;
		}
	}

	public virtual float DurationAfterRevealStart
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DurationAfterRevealStart;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DurationAfterRevealStart;
		}
		set
		{
			GetOrCreatePoco().DurationAfterRevealStart = value;
		}
	}

	private ITakePhoto2SuccessCameraRestriction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2SuccessCameraRestriction_SetValue());
	}

	public static ITakePhoto2SuccessCameraRestriction Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2SuccessCameraRestriction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2SuccessCameraRestriction
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2SuccessCameraRestriction CreateFromSetValue(ITakePhoto2SuccessCameraRestriction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2SuccessCameraRestriction
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2SuccessCameraRestriction_SetValue ToSetValue()
	{
		return new ITakePhoto2SuccessCameraRestriction_SetValue
		{
			RevealEntityId = RevealEntityId,
			RevealTriggerState = RevealTriggerState,
			DurationAfterRevealStart = DurationAfterRevealStart
		};
	}
}

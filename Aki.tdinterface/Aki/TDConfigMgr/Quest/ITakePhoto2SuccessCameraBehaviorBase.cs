using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2SuccessCameraBehaviorBase
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2SuccessCameraBehaviorBase? FbInstance;

	protected ITakePhoto2SuccessCameraBehaviorBase_SetValue? PocoInterface;

	public virtual ETakePhoto2SuccessCameraBehavior Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETakePhoto2SuccessCameraBehavior.KeepOpen;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITakePhoto2SuccessCameraBehaviorBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2SuccessCameraBehaviorBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2SuccessCameraBehaviorBase_SetValue());
	}

	public static ITakePhoto2SuccessCameraBehaviorBase Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2SuccessCameraBehaviorBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2SuccessCameraBehaviorBase
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2SuccessCameraBehaviorBase CreateFromSetValue(ITakePhoto2SuccessCameraBehaviorBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2SuccessCameraBehaviorBase
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2SuccessCameraBehaviorBase_SetValue ToSetValue()
	{
		return new ITakePhoto2SuccessCameraBehaviorBase_SetValue
		{
			Type = Type
		};
	}
}

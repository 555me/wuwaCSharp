using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITakePhoto2ModeBase
{
	protected Aki.TDConfigMgr.Quest.Fb.ITakePhoto2ModeBase? FbInstance;

	protected ITakePhoto2ModeBase_SetValue? PocoInterface;

	public virtual ETakePhoto2Mode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETakePhoto2Mode.BeforeYourEyes;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITakePhoto2ModeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITakePhoto2ModeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITakePhoto2ModeBase_SetValue());
	}

	public static ITakePhoto2ModeBase Create(Aki.TDConfigMgr.Quest.Fb.ITakePhoto2ModeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITakePhoto2ModeBase
		{
			FbInstance = instance
		};
	}

	public static ITakePhoto2ModeBase CreateFromSetValue(ITakePhoto2ModeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITakePhoto2ModeBase
		{
			PocoInterface = value
		};
	}

	public ITakePhoto2ModeBase_SetValue ToSetValue()
	{
		return new ITakePhoto2ModeBase_SetValue
		{
			Type = Type
		};
	}
}

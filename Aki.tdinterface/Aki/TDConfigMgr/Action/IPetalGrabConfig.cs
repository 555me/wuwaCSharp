using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPetalGrabConfig : ISportConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IPetalGrabConfig? FbInstance;

	protected new IPetalGrabConfig_SetValue? PocoInterface;

	public override ESportStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESportStateType.Slide;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int FirstGrabEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FirstGrabEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FirstGrabEntityId;
		}
		set
		{
			GetOrCreatePoco().FirstGrabEntityId = value;
		}
	}

	private IPetalGrabConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPetalGrabConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPetalGrabConfig_SetValue());
	}

	public static IPetalGrabConfig Create(Aki.TDConfigMgr.Action.Fb.IPetalGrabConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPetalGrabConfig
		{
			FbInstance = instance
		};
	}

	public static IPetalGrabConfig CreateFromSetValue(IPetalGrabConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPetalGrabConfig
		{
			PocoInterface = value
		};
	}

	public new IPetalGrabConfig_SetValue ToSetValue()
	{
		return new IPetalGrabConfig_SetValue
		{
			Type = Type,
			FirstGrabEntityId = FirstGrabEntityId
		};
	}
}

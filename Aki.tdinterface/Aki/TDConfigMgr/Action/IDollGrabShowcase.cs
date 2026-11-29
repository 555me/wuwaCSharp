using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDollGrabShowcase : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IDollGrabShowcase? FbInstance;

	protected new IDollGrabShowcase_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int ShowcaseEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowcaseEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ShowcaseEntityId;
		}
		set
		{
			GetOrCreatePoco().ShowcaseEntityId = value;
		}
	}

	private IDollGrabShowcase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDollGrabShowcase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDollGrabShowcase_SetValue());
	}

	public static IDollGrabShowcase Create(Aki.TDConfigMgr.Action.Fb.IDollGrabShowcase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDollGrabShowcase
		{
			FbInstance = instance
		};
	}

	public static IDollGrabShowcase CreateFromSetValue(IDollGrabShowcase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDollGrabShowcase
		{
			PocoInterface = value
		};
	}

	public new IDollGrabShowcase_SetValue ToSetValue()
	{
		return new IDollGrabShowcase_SetValue
		{
			Type = Type,
			ShowcaseEntityId = ShowcaseEntityId
		};
	}
}

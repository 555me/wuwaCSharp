using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonConfirmBox : IInteractionConfirmBoxType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonConfirmBox? FbInstance;

	protected new ICommonConfirmBox_SetValue? PocoInterface;

	public override EInteractionConfirmBoxType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractionConfirmBoxType.Common;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private ICommonConfirmBox_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonConfirmBox 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonConfirmBox_SetValue());
	}

	public static ICommonConfirmBox Create(Aki.TDConfigMgr.Action.Fb.ICommonConfirmBox? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonConfirmBox
		{
			FbInstance = instance
		};
	}

	public static ICommonConfirmBox CreateFromSetValue(ICommonConfirmBox_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonConfirmBox
		{
			PocoInterface = value
		};
	}

	public new ICommonConfirmBox_SetValue ToSetValue()
	{
		return new ICommonConfirmBox_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}

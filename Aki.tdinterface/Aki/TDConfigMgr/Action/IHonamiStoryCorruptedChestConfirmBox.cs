using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHonamiStoryCorruptedChestConfirmBox : IInteractionConfirmBoxType
{
	protected new Aki.TDConfigMgr.Action.Fb.IHonamiStoryCorruptedChestConfirmBox? FbInstance;

	protected new IHonamiStoryCorruptedChestConfirmBox_SetValue? PocoInterface;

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

	private IHonamiStoryCorruptedChestConfirmBox_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHonamiStoryCorruptedChestConfirmBox 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHonamiStoryCorruptedChestConfirmBox_SetValue());
	}

	public static IHonamiStoryCorruptedChestConfirmBox Create(Aki.TDConfigMgr.Action.Fb.IHonamiStoryCorruptedChestConfirmBox? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHonamiStoryCorruptedChestConfirmBox
		{
			FbInstance = instance
		};
	}

	public static IHonamiStoryCorruptedChestConfirmBox CreateFromSetValue(IHonamiStoryCorruptedChestConfirmBox_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHonamiStoryCorruptedChestConfirmBox
		{
			PocoInterface = value
		};
	}

	public new IHonamiStoryCorruptedChestConfirmBox_SetValue ToSetValue()
	{
		return new IHonamiStoryCorruptedChestConfirmBox_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}

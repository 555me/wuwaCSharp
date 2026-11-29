using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHonamiStoryEvacuateConfirmBox : IInteractionConfirmBoxType
{
	protected new Aki.TDConfigMgr.Action.Fb.IHonamiStoryEvacuateConfirmBox? FbInstance;

	protected new IHonamiStoryEvacuateConfirmBox_SetValue? PocoInterface;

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

	private IHonamiStoryEvacuateConfirmBox_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHonamiStoryEvacuateConfirmBox 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHonamiStoryEvacuateConfirmBox_SetValue());
	}

	public static IHonamiStoryEvacuateConfirmBox Create(Aki.TDConfigMgr.Action.Fb.IHonamiStoryEvacuateConfirmBox? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHonamiStoryEvacuateConfirmBox
		{
			FbInstance = instance
		};
	}

	public static IHonamiStoryEvacuateConfirmBox CreateFromSetValue(IHonamiStoryEvacuateConfirmBox_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHonamiStoryEvacuateConfirmBox
		{
			PocoInterface = value
		};
	}

	public new IHonamiStoryEvacuateConfirmBox_SetValue ToSetValue()
	{
		return new IHonamiStoryEvacuateConfirmBox_SetValue
		{
			Type = Type
		};
	}
}

using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICheckPlayerPressButton : ICheckPlayerInputBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ICheckPlayerPressButton? FbInstance;

	protected new ICheckPlayerPressButton_SetValue? PocoInterface;

	public override ECheckPlayerInputType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECheckPlayerInputType.PressButton;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EPlayerButtonType ButtonType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ButtonType;
			}
			if (PocoInterface == null)
			{
				return EPlayerButtonType.ChallengeAgain;
			}
			return PocoInterface.ButtonType;
		}
		set
		{
			GetOrCreatePoco().ButtonType = value;
		}
	}

	private ICheckPlayerPressButton_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckPlayerPressButton 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckPlayerPressButton_SetValue());
	}

	public static ICheckPlayerPressButton Create(Aki.TDConfigMgr.Quest.Fb.ICheckPlayerPressButton? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckPlayerPressButton
		{
			FbInstance = instance
		};
	}

	public static ICheckPlayerPressButton CreateFromSetValue(ICheckPlayerPressButton_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckPlayerPressButton
		{
			PocoInterface = value
		};
	}

	public new ICheckPlayerPressButton_SetValue ToSetValue()
	{
		return new ICheckPlayerPressButton_SetValue
		{
			Type = Type,
			ButtonType = ButtonType
		};
	}
}

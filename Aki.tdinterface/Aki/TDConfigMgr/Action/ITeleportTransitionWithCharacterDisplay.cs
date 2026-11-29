using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithCharacterDisplay : ITeleportTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithCharacterDisplay? FbInstance;

	protected new ITeleportTransitionWithCharacterDisplay_SetValue? PocoInterface;

	public override ETeleportTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int StyleId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StyleId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.StyleId;
		}
		set
		{
			GetOrCreatePoco().StyleId = value;
		}
	}

	private ITeleportTransitionWithCharacterDisplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportTransitionWithCharacterDisplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionWithCharacterDisplay_SetValue());
	}

	public static ITeleportTransitionWithCharacterDisplay Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithCharacterDisplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionWithCharacterDisplay
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionWithCharacterDisplay CreateFromSetValue(ITeleportTransitionWithCharacterDisplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionWithCharacterDisplay
		{
			PocoInterface = value
		};
	}

	public new ITeleportTransitionWithCharacterDisplay_SetValue ToSetValue()
	{
		return new ITeleportTransitionWithCharacterDisplay_SetValue
		{
			Type = Type,
			StyleId = StyleId
		};
	}
}

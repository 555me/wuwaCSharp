using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetPlayerMoveControl : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetPlayerMoveControl? FbInstance;

	protected SetPlayerMoveControl_SetValue? PocoInterface;

	public virtual int Left
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Left;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Left;
		}
		set
		{
			GetOrCreatePoco().Left = value;
		}
	}

	public virtual int Right
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Right;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Right;
		}
		set
		{
			GetOrCreatePoco().Right = value;
		}
	}

	public virtual int Forward
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Forward;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Forward;
		}
		set
		{
			GetOrCreatePoco().Forward = value;
		}
	}

	public virtual int Back
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Back;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Back;
		}
		set
		{
			GetOrCreatePoco().Back = value;
		}
	}

	private SetPlayerMoveControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetPlayerMoveControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetPlayerMoveControl_SetValue());
	}

	public static SetPlayerMoveControl Create(Aki.TDConfigMgr.Action.Fb.SetPlayerMoveControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetPlayerMoveControl
		{
			FbInstance = instance
		};
	}

	public static SetPlayerMoveControl CreateFromSetValue(SetPlayerMoveControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetPlayerMoveControl
		{
			PocoInterface = value
		};
	}

	public SetPlayerMoveControl_SetValue ToSetValue()
	{
		return new SetPlayerMoveControl_SetValue
		{
			Left = Left,
			Right = Right,
			Forward = Forward,
			Back = Back
		};
	}
}

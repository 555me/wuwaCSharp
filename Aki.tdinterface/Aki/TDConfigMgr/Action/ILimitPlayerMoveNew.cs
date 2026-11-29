using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILimitPlayerMoveNew : ILimitPlayerOption
{
	protected new Aki.TDConfigMgr.Action.Fb.ILimitPlayerMoveNew? FbInstance;

	protected new ILimitPlayerMoveNew_SetValue? PocoInterface;

	public override ELimitPlayOperation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELimitPlayOperation.AllowCamera;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool Forward
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Forward;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Forward;
		}
		set
		{
			GetOrCreatePoco().Forward = value;
		}
	}

	public virtual bool Back
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Back;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Back;
		}
		set
		{
			GetOrCreatePoco().Back = value;
		}
	}

	public virtual bool Left
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Left;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Left;
		}
		set
		{
			GetOrCreatePoco().Left = value;
		}
	}

	public virtual bool Right
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Right;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Right;
		}
		set
		{
			GetOrCreatePoco().Right = value;
		}
	}

	private ILimitPlayerMoveNew_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILimitPlayerMoveNew 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILimitPlayerMoveNew_SetValue());
	}

	public static ILimitPlayerMoveNew Create(Aki.TDConfigMgr.Action.Fb.ILimitPlayerMoveNew? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILimitPlayerMoveNew
		{
			FbInstance = instance
		};
	}

	public static ILimitPlayerMoveNew CreateFromSetValue(ILimitPlayerMoveNew_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILimitPlayerMoveNew
		{
			PocoInterface = value
		};
	}

	public new ILimitPlayerMoveNew_SetValue ToSetValue()
	{
		return new ILimitPlayerMoveNew_SetValue
		{
			Type = Type,
			Forward = Forward,
			Back = Back,
			Left = Left,
			Right = Right
		};
	}
}

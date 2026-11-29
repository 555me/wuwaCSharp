using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRenjuChess : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IRenjuChess? FbInstance;

	protected new IRenjuChess_SetValue? PocoInterface;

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

	public virtual int Chessboard
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Chessboard;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Chessboard;
		}
		set
		{
			GetOrCreatePoco().Chessboard = value;
		}
	}

	public virtual IAdjustPlayerCameraType? CameraConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraConfig;
			}
			return PocoInterface?.CameraConfig;
		}
		set
		{
			GetOrCreatePoco().CameraConfig = value;
		}
	}

	private IRenjuChess_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRenjuChess 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRenjuChess_SetValue());
	}

	public static IRenjuChess Create(Aki.TDConfigMgr.Action.Fb.IRenjuChess? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRenjuChess
		{
			FbInstance = instance
		};
	}

	public static IRenjuChess CreateFromSetValue(IRenjuChess_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRenjuChess
		{
			PocoInterface = value
		};
	}

	public new IRenjuChess_SetValue ToSetValue()
	{
		return new IRenjuChess_SetValue
		{
			Type = Type,
			Chessboard = Chessboard,
			CameraConfig = CameraConfig
		};
	}
}

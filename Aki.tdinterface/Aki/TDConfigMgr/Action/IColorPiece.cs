using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IColorPiece
{
	protected Aki.TDConfigMgr.Action.Fb.IColorPiece? FbInstance;

	protected IColorPiece_SetValue? PocoInterface;

	public virtual EPieceColorType Color
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Color;
			}
			if (PocoInterface == null)
			{
				return EPieceColorType.White;
			}
			return PocoInterface.Color;
		}
		set
		{
			GetOrCreatePoco().Color = value;
		}
	}

	private IColorPiece_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IColorPiece 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IColorPiece_SetValue());
	}

	public static IColorPiece Create(Aki.TDConfigMgr.Action.Fb.IColorPiece? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IColorPiece
		{
			FbInstance = instance
		};
	}

	public static IColorPiece CreateFromSetValue(IColorPiece_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IColorPiece
		{
			PocoInterface = value
		};
	}

	public IColorPiece_SetValue ToSetValue()
	{
		return new IColorPiece_SetValue
		{
			Color = Color
		};
	}
}

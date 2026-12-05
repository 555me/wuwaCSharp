using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IActivateAllCorrectPiece : IJigsawCompleteCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IActivateAllCorrectPiece? FbInstance;

	protected new IActivateAllCorrectPiece_SetValue? PocoInterface;

	public override EJigsawCompleteCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EJigsawCompleteCondition.ActivateAllCorrectPiece;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IActivateAllCorrectPiece_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActivateAllCorrectPiece 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActivateAllCorrectPiece_SetValue());
	}

	public static IActivateAllCorrectPiece Create(Aki.TDConfigMgr.Component.Fb.IActivateAllCorrectPiece? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActivateAllCorrectPiece
		{
			FbInstance = instance
		};
	}

	public static IActivateAllCorrectPiece CreateFromSetValue(IActivateAllCorrectPiece_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActivateAllCorrectPiece
		{
			PocoInterface = value
		};
	}

	public new IActivateAllCorrectPiece_SetValue ToSetValue()
	{
		return new IActivateAllCorrectPiece_SetValue
		{
			Type = Type
		};
	}
}

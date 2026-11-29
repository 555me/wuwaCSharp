using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IProjectorPuzzle : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IProjectorPuzzle? FbInstance;

	protected new IProjectorPuzzle_SetValue? PocoInterface;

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

	private IProjectorPuzzle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IProjectorPuzzle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IProjectorPuzzle_SetValue());
	}

	public static IProjectorPuzzle Create(Aki.TDConfigMgr.Action.Fb.IProjectorPuzzle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IProjectorPuzzle
		{
			FbInstance = instance
		};
	}

	public static IProjectorPuzzle CreateFromSetValue(IProjectorPuzzle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IProjectorPuzzle
		{
			PocoInterface = value
		};
	}

	public new IProjectorPuzzle_SetValue ToSetValue()
	{
		return new IProjectorPuzzle_SetValue
		{
			Type = Type
		};
	}
}

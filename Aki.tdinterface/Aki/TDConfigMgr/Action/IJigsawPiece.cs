using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IJigsawPiece : IPieceBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IJigsawPiece? FbInstance;

	protected new IJigsawPiece_SetValue? PocoInterface;

	private IPieceIndex _IndexCache;

	private bool _IndexInited;

	public override IPieceIndex Index
	{
		get
		{
			if (_IndexInited)
			{
				return _IndexCache;
			}
			_IndexInited = true;
			if (FbInstance != null)
			{
				_IndexCache = IPieceIndex.Create(FbInstance.Index);
			}
			else
			{
				_IndexCache = PocoInterface?.Index;
			}
			return _IndexCache;
		}
		set
		{
			GetOrCreatePoco().Index = value;
			_IndexInited = false;
		}
	}

	public override bool Active
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Active;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Active;
		}
		set
		{
			GetOrCreatePoco().Active = value;
		}
	}

	public virtual bool IsCorrect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsCorrect;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsCorrect;
		}
		set
		{
			GetOrCreatePoco().IsCorrect = value;
		}
	}

	public virtual EJigsawPieceState InitState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitState;
			}
			if (PocoInterface == null)
			{
				return EJigsawPieceState.Disable;
			}
			return PocoInterface.InitState;
		}
		set
		{
			GetOrCreatePoco().InitState = value;
		}
	}

	private IJigsawPiece_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IJigsawPiece 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IJigsawPiece_SetValue());
	}

	public static IJigsawPiece Create(Aki.TDConfigMgr.Action.Fb.IJigsawPiece? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IJigsawPiece
		{
			FbInstance = instance
		};
	}

	public static IJigsawPiece CreateFromSetValue(IJigsawPiece_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IJigsawPiece
		{
			PocoInterface = value
		};
	}

	public new IJigsawPiece_SetValue ToSetValue()
	{
		return new IJigsawPiece_SetValue
		{
			Index = Index,
			Active = Active,
			IsCorrect = IsCorrect,
			InitState = InitState
		};
	}
}

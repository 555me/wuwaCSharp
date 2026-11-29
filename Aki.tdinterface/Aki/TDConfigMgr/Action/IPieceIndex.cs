using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPieceIndex
{
	protected Aki.TDConfigMgr.Action.Fb.IPieceIndex? FbInstance;

	protected IPieceIndex_SetValue? PocoInterface;

	public virtual int RowIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RowIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RowIndex;
		}
		set
		{
			GetOrCreatePoco().RowIndex = value;
		}
	}

	public virtual int ColumnIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ColumnIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ColumnIndex;
		}
		set
		{
			GetOrCreatePoco().ColumnIndex = value;
		}
	}

	private IPieceIndex_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPieceIndex 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPieceIndex_SetValue());
	}

	public static IPieceIndex Create(Aki.TDConfigMgr.Action.Fb.IPieceIndex? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPieceIndex
		{
			FbInstance = instance
		};
	}

	public static IPieceIndex CreateFromSetValue(IPieceIndex_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPieceIndex
		{
			PocoInterface = value
		};
	}

	public IPieceIndex_SetValue ToSetValue()
	{
		return new IPieceIndex_SetValue
		{
			RowIndex = RowIndex,
			ColumnIndex = ColumnIndex
		};
	}
}

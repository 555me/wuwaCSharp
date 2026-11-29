using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInstrumentBoardSize
{
	protected Aki.TDConfigMgr.Action.Fb.IInstrumentBoardSize? FbInstance;

	protected IInstrumentBoardSize_SetValue? PocoInterface;

	public virtual int X
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.X;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.X;
		}
		set
		{
			GetOrCreatePoco().X = value;
		}
	}

	public virtual int Y
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Y;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Y;
		}
		set
		{
			GetOrCreatePoco().Y = value;
		}
	}

	private IInstrumentBoardSize_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInstrumentBoardSize 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInstrumentBoardSize_SetValue());
	}

	public static IInstrumentBoardSize Create(Aki.TDConfigMgr.Action.Fb.IInstrumentBoardSize? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInstrumentBoardSize
		{
			FbInstance = instance
		};
	}

	public static IInstrumentBoardSize CreateFromSetValue(IInstrumentBoardSize_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInstrumentBoardSize
		{
			PocoInterface = value
		};
	}

	public IInstrumentBoardSize_SetValue ToSetValue()
	{
		return new IInstrumentBoardSize_SetValue
		{
			X = X,
			Y = Y
		};
	}
}

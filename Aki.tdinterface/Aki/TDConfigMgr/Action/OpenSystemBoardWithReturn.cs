using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class OpenSystemBoardWithReturn : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.OpenSystemBoardWithReturn? FbInstance;

	protected OpenSystemBoardWithReturn_SetValue? PocoInterface;

	public virtual IOpenSystemBoardWithReturnType SystemType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SystemType;
			}
			return PocoInterface?.SystemType;
		}
		set
		{
			GetOrCreatePoco().SystemType = value;
		}
	}

	private OpenSystemBoardWithReturn_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new OpenSystemBoardWithReturn_SetValue());
	}

	public static OpenSystemBoardWithReturn Create(Aki.TDConfigMgr.Action.Fb.OpenSystemBoardWithReturn? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new OpenSystemBoardWithReturn
		{
			FbInstance = instance
		};
	}

	public static OpenSystemBoardWithReturn CreateFromSetValue(OpenSystemBoardWithReturn_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new OpenSystemBoardWithReturn
		{
			PocoInterface = value
		};
	}

	public OpenSystemBoardWithReturn_SetValue ToSetValue()
	{
		return new OpenSystemBoardWithReturn_SetValue
		{
			SystemType = SystemType
		};
	}
}

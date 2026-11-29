using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IJigsawCompleteCondition
{
	protected Aki.TDConfigMgr.Component.Fb.IJigsawCompleteCondition? FbInstance;

	protected IJigsawCompleteCondition_SetValue? PocoInterface;

	public virtual EJigsawCompleteCondition Type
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

	private IJigsawCompleteCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IJigsawCompleteCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IJigsawCompleteCondition_SetValue());
	}

	public static IJigsawCompleteCondition Create(Aki.TDConfigMgr.Component.Fb.IJigsawCompleteCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IJigsawCompleteCondition
		{
			FbInstance = instance
		};
	}

	public static IJigsawCompleteCondition CreateFromSetValue(IJigsawCompleteCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IJigsawCompleteCondition
		{
			PocoInterface = value
		};
	}

	public IJigsawCompleteCondition_SetValue ToSetValue()
	{
		return new IJigsawCompleteCondition_SetValue
		{
			Type = Type
		};
	}
}

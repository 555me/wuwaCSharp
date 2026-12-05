using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAssistCharacterSplineMove : IAssistCharacterMoveType
{
	protected new Aki.TDConfigMgr.Action.Fb.IAssistCharacterSplineMove? FbInstance;

	protected new IAssistCharacterSplineMove_SetValue? PocoInterface;

	public override EAssistCharacterMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAssistCharacterMoveType.Navigation;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int SplineId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineId;
		}
		set
		{
			GetOrCreatePoco().SplineId = value;
		}
	}

	private IAssistCharacterSplineMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAssistCharacterSplineMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAssistCharacterSplineMove_SetValue());
	}

	public static IAssistCharacterSplineMove Create(Aki.TDConfigMgr.Action.Fb.IAssistCharacterSplineMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAssistCharacterSplineMove
		{
			FbInstance = instance
		};
	}

	public static IAssistCharacterSplineMove CreateFromSetValue(IAssistCharacterSplineMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAssistCharacterSplineMove
		{
			PocoInterface = value
		};
	}

	public new IAssistCharacterSplineMove_SetValue ToSetValue()
	{
		return new IAssistCharacterSplineMove_SetValue
		{
			Type = Type,
			SplineId = SplineId
		};
	}
}

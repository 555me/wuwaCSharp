using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAssistCharacterSplineMoveTarget : ISplineMoveTargetType
{
	protected new Aki.TDConfigMgr.Action.Fb.IAssistCharacterSplineMoveTarget? FbInstance;

	protected new IAssistCharacterSplineMoveTarget_SetValue? PocoInterface;

	public override ESplineMoveTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMoveTargetType.Entity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TrailRoleId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrailRoleId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TrailRoleId;
		}
		set
		{
			GetOrCreatePoco().TrailRoleId = value;
		}
	}

	private IAssistCharacterSplineMoveTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAssistCharacterSplineMoveTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAssistCharacterSplineMoveTarget_SetValue());
	}

	public static IAssistCharacterSplineMoveTarget Create(Aki.TDConfigMgr.Action.Fb.IAssistCharacterSplineMoveTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAssistCharacterSplineMoveTarget
		{
			FbInstance = instance
		};
	}

	public static IAssistCharacterSplineMoveTarget CreateFromSetValue(IAssistCharacterSplineMoveTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAssistCharacterSplineMoveTarget
		{
			PocoInterface = value
		};
	}

	public new IAssistCharacterSplineMoveTarget_SetValue ToSetValue()
	{
		return new IAssistCharacterSplineMoveTarget_SetValue
		{
			Type = Type,
			TrailRoleId = TrailRoleId
		};
	}
}

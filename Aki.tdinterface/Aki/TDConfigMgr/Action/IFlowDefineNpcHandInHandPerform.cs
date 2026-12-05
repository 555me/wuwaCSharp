using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowDefineNpcHandInHandPerform : IFlowDefineNpcGroupPerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcHandInHandPerform? FbInstance;

	protected new IFlowDefineNpcHandInHandPerform_SetValue? PocoInterface;

	public override ENpcGroupPerformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Key
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Key;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Key;
		}
		set
		{
			GetOrCreatePoco().Key = value;
		}
	}

	private IFlowDefineNpcHandInHandPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowDefineNpcHandInHandPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowDefineNpcHandInHandPerform_SetValue());
	}

	public static IFlowDefineNpcHandInHandPerform Create(Aki.TDConfigMgr.Action.Fb.IFlowDefineNpcHandInHandPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowDefineNpcHandInHandPerform
		{
			FbInstance = instance
		};
	}

	public static IFlowDefineNpcHandInHandPerform CreateFromSetValue(IFlowDefineNpcHandInHandPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowDefineNpcHandInHandPerform
		{
			PocoInterface = value
		};
	}

	public new IFlowDefineNpcHandInHandPerform_SetValue ToSetValue()
	{
		return new IFlowDefineNpcHandInHandPerform_SetValue
		{
			Type = Type,
			Key = Key
		};
	}
}

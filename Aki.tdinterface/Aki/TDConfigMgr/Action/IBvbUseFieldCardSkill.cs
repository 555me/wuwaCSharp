using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBvbUseFieldCardSkill : IBvbPlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBvbUseFieldCardSkill? FbInstance;

	protected new IBvbUseFieldCardSkill_SetValue? PocoInterface;

	public override EBvbPlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBvbPlayerOperationType.BvbDeploy;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBvbUseFieldCardSkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBvbUseFieldCardSkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBvbUseFieldCardSkill_SetValue());
	}

	public static IBvbUseFieldCardSkill Create(Aki.TDConfigMgr.Action.Fb.IBvbUseFieldCardSkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBvbUseFieldCardSkill
		{
			FbInstance = instance
		};
	}

	public static IBvbUseFieldCardSkill CreateFromSetValue(IBvbUseFieldCardSkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBvbUseFieldCardSkill
		{
			PocoInterface = value
		};
	}

	public new IBvbUseFieldCardSkill_SetValue ToSetValue()
	{
		return new IBvbUseFieldCardSkill_SetValue
		{
			Type = Type
		};
	}
}

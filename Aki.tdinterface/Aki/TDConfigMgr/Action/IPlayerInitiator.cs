using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerInitiator : INpcGroupPerformInitiatorType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerInitiator? FbInstance;

	protected new IPlayerInitiator_SetValue? PocoInterface;

	public override ENpcGroupPerformInitiatorType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupPerformInitiatorType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPlayerInitiator_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayerInitiator 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerInitiator_SetValue());
	}

	public static IPlayerInitiator Create(Aki.TDConfigMgr.Action.Fb.IPlayerInitiator? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerInitiator
		{
			FbInstance = instance
		};
	}

	public static IPlayerInitiator CreateFromSetValue(IPlayerInitiator_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerInitiator
		{
			PocoInterface = value
		};
	}

	public new IPlayerInitiator_SetValue ToSetValue()
	{
		return new IPlayerInitiator_SetValue
		{
			Type = Type
		};
	}
}

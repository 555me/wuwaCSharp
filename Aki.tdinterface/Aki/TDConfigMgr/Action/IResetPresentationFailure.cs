using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IResetPresentationFailureConverter))]
public class IResetPresentationFailure : IPresentationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IResetPresentationFailure? FbInstance;

	protected new IResetPresentationFailure_SetValue? PocoInterface;

	public override EResetPresentationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EResetPresentationType.Failure;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual List<int> GamePlayCues
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GamePlayCues;
			}
			return PocoInterface?.GamePlayCues;
		}
		set
		{
			GetOrCreatePoco().GamePlayCues = value;
		}
	}

	private IResetPresentationFailure_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IResetPresentationFailure 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IResetPresentationFailure_SetValue());
	}

	public static IResetPresentationFailure Create(Aki.TDConfigMgr.Action.Fb.IResetPresentationFailure? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IResetPresentationFailure
		{
			FbInstance = instance
		};
	}

	public static IResetPresentationFailure CreateFromSetValue(IResetPresentationFailure_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IResetPresentationFailure
		{
			PocoInterface = value
		};
	}

	public new IResetPresentationFailure_SetValue ToSetValue()
	{
		return new IResetPresentationFailure_SetValue
		{
			Type = Type,
			Duration = Duration,
			GamePlayCues = GamePlayCues
		};
	}
}

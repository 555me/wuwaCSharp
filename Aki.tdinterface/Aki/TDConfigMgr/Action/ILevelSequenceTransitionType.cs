using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILevelSequenceTransitionType
{
	protected Aki.TDConfigMgr.Action.Fb.ILevelSequenceTransitionType? FbInstance;

	protected ILevelSequenceTransitionType_SetValue? PocoInterface;

	public virtual ELevelSequenceTransition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELevelSequenceTransition.Camera;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float? Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			return PocoInterface?.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private ILevelSequenceTransitionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelSequenceTransitionType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelSequenceTransitionType_SetValue());
	}

	public static ILevelSequenceTransitionType Create(Aki.TDConfigMgr.Action.Fb.ILevelSequenceTransitionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelSequenceTransitionType
		{
			FbInstance = instance
		};
	}

	public static ILevelSequenceTransitionType CreateFromSetValue(ILevelSequenceTransitionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelSequenceTransitionType
		{
			PocoInterface = value
		};
	}

	public ILevelSequenceTransitionType_SetValue ToSetValue()
	{
		return new ILevelSequenceTransitionType_SetValue
		{
			Type = Type,
			Duration = Duration
		};
	}
}

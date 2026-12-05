using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayPianoGameplay : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayPianoGameplay? FbInstance;

	protected new IPlayPianoGameplay_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual int RangeEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RangeEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RangeEntityId;
		}
		set
		{
			GetOrCreatePoco().RangeEntityId = value;
		}
	}

	private IPlayPianoGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayPianoGameplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayPianoGameplay_SetValue());
	}

	public static IPlayPianoGameplay Create(Aki.TDConfigMgr.Action.Fb.IPlayPianoGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayPianoGameplay
		{
			FbInstance = instance
		};
	}

	public static IPlayPianoGameplay CreateFromSetValue(IPlayPianoGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayPianoGameplay
		{
			PocoInterface = value
		};
	}

	public new IPlayPianoGameplay_SetValue ToSetValue()
	{
		return new IPlayPianoGameplay_SetValue
		{
			Type = Type,
			SplineEntityId = SplineEntityId,
			RangeEntityId = RangeEntityId
		};
	}
}

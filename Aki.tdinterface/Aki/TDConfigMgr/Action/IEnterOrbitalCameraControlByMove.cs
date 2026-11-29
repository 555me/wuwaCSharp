using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnterOrbitalCameraControlByMove : IEnterOrbitalCameraType
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnterOrbitalCameraControlByMove? FbInstance;

	protected new IEnterOrbitalCameraControlByMove_SetValue? PocoInterface;

	public override EEnterOrbitalCameraType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnterOrbitalCameraType.ControlByMove;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string LevelSequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelSequence;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.LevelSequence;
		}
		set
		{
			GetOrCreatePoco().LevelSequence = value;
		}
	}

	public virtual float BlendInTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlendInTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.BlendInTime;
		}
		set
		{
			GetOrCreatePoco().BlendInTime = value;
		}
	}

	public virtual float BlendOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlendOutTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.BlendOutTime;
		}
		set
		{
			GetOrCreatePoco().BlendOutTime = value;
		}
	}

	public virtual int BegEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BegEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BegEntity;
		}
		set
		{
			GetOrCreatePoco().BegEntity = value;
		}
	}

	public virtual int EndEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EndEntity;
		}
		set
		{
			GetOrCreatePoco().EndEntity = value;
		}
	}

	private IEnterOrbitalCameraControlByMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnterOrbitalCameraControlByMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnterOrbitalCameraControlByMove_SetValue());
	}

	public static IEnterOrbitalCameraControlByMove Create(Aki.TDConfigMgr.Action.Fb.IEnterOrbitalCameraControlByMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnterOrbitalCameraControlByMove
		{
			FbInstance = instance
		};
	}

	public static IEnterOrbitalCameraControlByMove CreateFromSetValue(IEnterOrbitalCameraControlByMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnterOrbitalCameraControlByMove
		{
			PocoInterface = value
		};
	}

	public new IEnterOrbitalCameraControlByMove_SetValue ToSetValue()
	{
		return new IEnterOrbitalCameraControlByMove_SetValue
		{
			Type = Type,
			LevelSequence = LevelSequence,
			BlendInTime = BlendInTime,
			BlendOutTime = BlendOutTime,
			BegEntity = BegEntity,
			EndEntity = EndEntity
		};
	}
}

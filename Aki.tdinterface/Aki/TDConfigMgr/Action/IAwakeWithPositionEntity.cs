using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAwakeWithPositionEntity : IAwakePosType
{
	protected new Aki.TDConfigMgr.Action.Fb.IAwakeWithPositionEntity? FbInstance;

	protected new IAwakeWithPositionEntity_SetValue? PocoInterface;

	public override EAwakePosType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAwakePosType.TransformVar;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int PositionEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PositionEntityId;
		}
		set
		{
			GetOrCreatePoco().PositionEntityId = value;
		}
	}

	private IAwakeWithPositionEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IAwakeWithPositionEntity_SetValue());
	}

	public static IAwakeWithPositionEntity Create(Aki.TDConfigMgr.Action.Fb.IAwakeWithPositionEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAwakeWithPositionEntity
		{
			FbInstance = instance
		};
	}

	public static IAwakeWithPositionEntity CreateFromSetValue(IAwakeWithPositionEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAwakeWithPositionEntity
		{
			PocoInterface = value
		};
	}

	public new IAwakeWithPositionEntity_SetValue ToSetValue()
	{
		return new IAwakeWithPositionEntity_SetValue
		{
			Type = Type,
			PositionEntityId = PositionEntityId
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitlePositionEntity : ISceneUiSubtitlePositionBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitlePositionEntity? FbInstance;

	protected new ISceneUiSubtitlePositionEntity_SetValue? PocoInterface;

	public override ESceneUiSubtitlePositionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneUiSubtitlePositionType.Position;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	private ISceneUiSubtitlePositionEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneUiSubtitlePositionEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitlePositionEntity_SetValue());
	}

	public static ISceneUiSubtitlePositionEntity Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitlePositionEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitlePositionEntity
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitlePositionEntity CreateFromSetValue(ISceneUiSubtitlePositionEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitlePositionEntity
		{
			PocoInterface = value
		};
	}

	public new ISceneUiSubtitlePositionEntity_SetValue ToSetValue()
	{
		return new ISceneUiSubtitlePositionEntity_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}

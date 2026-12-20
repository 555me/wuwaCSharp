using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGridPaintingGameplay : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IGridPaintingGameplay? FbInstance;

	protected new IGridPaintingGameplay_SetValue? PocoInterface;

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

	public virtual int GroupId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GroupId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GroupId;
		}
		set
		{
			GetOrCreatePoco().GroupId = value;
		}
	}

	private IGridPaintingGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IGridPaintingGameplay_SetValue());
	}

	public static IGridPaintingGameplay Create(Aki.TDConfigMgr.Action.Fb.IGridPaintingGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGridPaintingGameplay
		{
			FbInstance = instance
		};
	}

	public static IGridPaintingGameplay CreateFromSetValue(IGridPaintingGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGridPaintingGameplay
		{
			PocoInterface = value
		};
	}

	public new IGridPaintingGameplay_SetValue ToSetValue()
	{
		return new IGridPaintingGameplay_SetValue
		{
			Type = Type,
			GroupId = GroupId
		};
	}
}

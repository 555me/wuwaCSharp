using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMoveJigsawItem : ISetJigsawItemType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMoveJigsawItem? FbInstance;

	protected new IMoveJigsawItem_SetValue? PocoInterface;

	private IPieceIndex _DestinationCache;

	private bool _DestinationInited;

	public override ESetJigsawItemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetJigsawItemType.MoveJigsawItem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int ItemEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ItemEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ItemEntityId;
		}
		set
		{
			GetOrCreatePoco().ItemEntityId = value;
		}
	}

	public virtual int FoundationEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FoundationEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FoundationEntityId;
		}
		set
		{
			GetOrCreatePoco().FoundationEntityId = value;
		}
	}

	public virtual IPieceIndex Destination
	{
		get
		{
			if (_DestinationInited)
			{
				return _DestinationCache;
			}
			_DestinationInited = true;
			if (FbInstance != null)
			{
				_DestinationCache = IPieceIndex.Create(FbInstance.Destination);
			}
			else
			{
				_DestinationCache = PocoInterface?.Destination;
			}
			return _DestinationCache;
		}
		set
		{
			GetOrCreatePoco().Destination = value;
			_DestinationInited = false;
		}
	}

	private IMoveJigsawItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMoveJigsawItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMoveJigsawItem_SetValue());
	}

	public static IMoveJigsawItem Create(Aki.TDConfigMgr.Action.Fb.IMoveJigsawItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMoveJigsawItem
		{
			FbInstance = instance
		};
	}

	public static IMoveJigsawItem CreateFromSetValue(IMoveJigsawItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMoveJigsawItem
		{
			PocoInterface = value
		};
	}

	public new IMoveJigsawItem_SetValue ToSetValue()
	{
		return new IMoveJigsawItem_SetValue
		{
			Type = Type,
			ItemEntityId = ItemEntityId,
			FoundationEntityId = FoundationEntityId,
			Destination = Destination
		};
	}
}

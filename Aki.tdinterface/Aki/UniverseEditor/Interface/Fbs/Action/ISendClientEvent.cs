using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISendClientEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EventName
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TClientEvent TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TClientEvent.NONE;
			}
			return (TClientEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISendClientEvent GetRootAsISendClientEvent(ByteBuffer _bb)
	{
		return GetRootAsISendClientEvent(_bb, default);
	}

	public static ISendClientEvent GetRootAsISendClientEvent(ByteBuffer _bb, ISendClientEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISendClientEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IClientUiEvent TargetAsIClientUiEvent()
	{
		return this.Target<IClientUiEvent>().Value;
	}

	public ISelfClientEvent TargetAsISelfClientEvent()
	{
		return this.Target<ISelfClientEvent>().Value;
	}
}

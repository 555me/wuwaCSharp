using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorFxEmote : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorIndex
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TActorFxEmote FxEmoteType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TActorFxEmote.NONE;
			}
			return (TActorFxEmote)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IActorFxEmote GetRootAsIActorFxEmote(ByteBuffer _bb)
	{
		return GetRootAsIActorFxEmote(_bb, default);
	}

	public static IActorFxEmote GetRootAsIActorFxEmote(ByteBuffer _bb, IActorFxEmote obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorFxEmote __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FxEmote<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorFxEmotePlay FxEmoteAsIActorFxEmotePlay()
	{
		return this.FxEmote<IActorFxEmotePlay>().Value;
	}

	public IActorFxEmoteStop FxEmoteAsIActorFxEmoteStop()
	{
		return this.FxEmote<IActorFxEmoteStop>().Value;
	}
}

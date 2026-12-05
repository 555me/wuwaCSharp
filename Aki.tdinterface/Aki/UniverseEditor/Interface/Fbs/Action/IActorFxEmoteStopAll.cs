using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorFxEmoteStopAll : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EActorFxEmoteStopSubType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EActorFxEmoteStopSubType.StopAll;
			}
			return (EActorFxEmoteStopSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActorFxEmoteStopAll GetRootAsIActorFxEmoteStopAll(ByteBuffer _bb)
	{
		return GetRootAsIActorFxEmoteStopAll(_bb, default);
	}

	public static IActorFxEmoteStopAll GetRootAsIActorFxEmoteStopAll(ByteBuffer _bb, IActorFxEmoteStopAll obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorFxEmoteStopAll __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorFxEmoteStopAll> CreateIActorFxEmoteStopAll(FlatBufferBuilder builder, EActorFxEmoteStopSubType Type = EActorFxEmoteStopSubType.StopAll)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIActorFxEmoteStopAll(builder);
	}

	public static void StartIActorFxEmoteStopAll(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EActorFxEmoteStopSubType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IActorFxEmoteStopAll> EndIActorFxEmoteStopAll(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorFxEmoteStopAll>(builder.EndTable());
	}

	public IActorFxEmoteStopAllT UnPack()
	{
		IActorFxEmoteStopAllT actorFxEmoteStopAllT = new IActorFxEmoteStopAllT();
		UnPackTo(actorFxEmoteStopAllT);
		return actorFxEmoteStopAllT;
	}

	public void UnPackTo(IActorFxEmoteStopAllT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IActorFxEmoteStopAll> Pack(FlatBufferBuilder builder, IActorFxEmoteStopAllT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActorFxEmoteStopAll(builder, _o.Type);
	}
}

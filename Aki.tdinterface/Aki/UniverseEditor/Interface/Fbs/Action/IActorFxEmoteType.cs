using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorFxEmoteType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EActorFxEmoteType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EActorFxEmoteType.Play;
			}
			return (EActorFxEmoteType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActorFxEmoteType GetRootAsIActorFxEmoteType(ByteBuffer _bb)
	{
		return GetRootAsIActorFxEmoteType(_bb, default);
	}

	public static IActorFxEmoteType GetRootAsIActorFxEmoteType(ByteBuffer _bb, IActorFxEmoteType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorFxEmoteType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorFxEmoteType> CreateIActorFxEmoteType(FlatBufferBuilder builder, EActorFxEmoteType Type = EActorFxEmoteType.Play)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIActorFxEmoteType(builder);
	}

	public static void StartIActorFxEmoteType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EActorFxEmoteType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IActorFxEmoteType> EndIActorFxEmoteType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorFxEmoteType>(builder.EndTable());
	}

	public IActorFxEmoteTypeT UnPack()
	{
		IActorFxEmoteTypeT actorFxEmoteTypeT = new IActorFxEmoteTypeT();
		UnPackTo(actorFxEmoteTypeT);
		return actorFxEmoteTypeT;
	}

	public void UnPackTo(IActorFxEmoteTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IActorFxEmoteType> Pack(FlatBufferBuilder builder, IActorFxEmoteTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActorFxEmoteType(builder, _o.Type);
	}
}

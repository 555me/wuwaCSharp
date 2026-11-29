using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICharacterLookAtEmptyData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECharacterLookAt Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECharacterLookAt.Empty;
			}
			return (ECharacterLookAt)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICharacterLookAtEmptyData GetRootAsICharacterLookAtEmptyData(ByteBuffer _bb)
	{
		return GetRootAsICharacterLookAtEmptyData(_bb, default);
	}

	public static ICharacterLookAtEmptyData GetRootAsICharacterLookAtEmptyData(ByteBuffer _bb, ICharacterLookAtEmptyData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICharacterLookAtEmptyData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICharacterLookAtEmptyData> CreateICharacterLookAtEmptyData(FlatBufferBuilder builder, ECharacterLookAt Type = ECharacterLookAt.Empty)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICharacterLookAtEmptyData(builder);
	}

	public static void StartICharacterLookAtEmptyData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECharacterLookAt type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICharacterLookAtEmptyData> EndICharacterLookAtEmptyData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICharacterLookAtEmptyData>(builder.EndTable());
	}

	public ICharacterLookAtEmptyDataT UnPack()
	{
		ICharacterLookAtEmptyDataT characterLookAtEmptyDataT = new ICharacterLookAtEmptyDataT();
		UnPackTo(characterLookAtEmptyDataT);
		return characterLookAtEmptyDataT;
	}

	public void UnPackTo(ICharacterLookAtEmptyDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICharacterLookAtEmptyData> Pack(FlatBufferBuilder builder, ICharacterLookAtEmptyDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICharacterLookAtEmptyData(builder, _o.Type);
	}
}

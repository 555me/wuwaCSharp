using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICharacterLookAtUnlockData : IFlatbufferObject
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

	public static ICharacterLookAtUnlockData GetRootAsICharacterLookAtUnlockData(ByteBuffer _bb)
	{
		return GetRootAsICharacterLookAtUnlockData(_bb, default);
	}

	public static ICharacterLookAtUnlockData GetRootAsICharacterLookAtUnlockData(ByteBuffer _bb, ICharacterLookAtUnlockData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICharacterLookAtUnlockData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICharacterLookAtUnlockData> CreateICharacterLookAtUnlockData(FlatBufferBuilder builder, ECharacterLookAt Type = ECharacterLookAt.Empty)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICharacterLookAtUnlockData(builder);
	}

	public static void StartICharacterLookAtUnlockData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECharacterLookAt type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICharacterLookAtUnlockData> EndICharacterLookAtUnlockData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICharacterLookAtUnlockData>(builder.EndTable());
	}

	public ICharacterLookAtUnlockDataT UnPack()
	{
		ICharacterLookAtUnlockDataT characterLookAtUnlockDataT = new ICharacterLookAtUnlockDataT();
		UnPackTo(characterLookAtUnlockDataT);
		return characterLookAtUnlockDataT;
	}

	public void UnPackTo(ICharacterLookAtUnlockDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICharacterLookAtUnlockData> Pack(FlatBufferBuilder builder, ICharacterLookAtUnlockDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICharacterLookAtUnlockData(builder, _o.Type);
	}
}

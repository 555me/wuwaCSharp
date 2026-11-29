using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayInteractResetOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Count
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

	public ELevelPlayInteractResetTime Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ELevelPlayInteractResetTime.Weekly;
			}
			return (ELevelPlayInteractResetTime)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelPlayInteractResetOption GetRootAsILevelPlayInteractResetOption(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayInteractResetOption(_bb, default);
	}

	public static ILevelPlayInteractResetOption GetRootAsILevelPlayInteractResetOption(ByteBuffer _bb, ILevelPlayInteractResetOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayInteractResetOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayInteractResetOption> CreateILevelPlayInteractResetOption(FlatBufferBuilder builder, int Count = 0, ELevelPlayInteractResetTime Type = ELevelPlayInteractResetTime.Weekly)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCount(builder, Count);
		AddType(builder, Type);
		return EndILevelPlayInteractResetOption(builder);
	}

	public static void StartILevelPlayInteractResetOption(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(0, count, 0);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayInteractResetTime type)
	{
		builder.AddByte(1, (byte)type, (byte)0);
	}

	public static Offset<ILevelPlayInteractResetOption> EndILevelPlayInteractResetOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayInteractResetOption>(builder.EndTable());
	}

	public ILevelPlayInteractResetOptionT UnPack()
	{
		ILevelPlayInteractResetOptionT levelPlayInteractResetOptionT = new ILevelPlayInteractResetOptionT();
		UnPackTo(levelPlayInteractResetOptionT);
		return levelPlayInteractResetOptionT;
	}

	public void UnPackTo(ILevelPlayInteractResetOptionT _o)
	{
		_o.Count = Count;
		_o.Type = Type;
	}

	public static Offset<ILevelPlayInteractResetOption> Pack(FlatBufferBuilder builder, ILevelPlayInteractResetOptionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelPlayInteractResetOption(builder, _o.Count, _o.Type);
	}
}

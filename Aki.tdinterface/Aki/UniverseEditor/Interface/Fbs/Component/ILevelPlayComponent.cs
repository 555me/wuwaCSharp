using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelPlayComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int LevelPlayId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelPlayComponent GetRootAsILevelPlayComponent(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayComponent(_bb, default);
	}

	public static ILevelPlayComponent GetRootAsILevelPlayComponent(ByteBuffer _bb, ILevelPlayComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayComponent> CreateILevelPlayComponent(FlatBufferBuilder builder, bool Disabled = false, int LevelPlayId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLevelPlayId(builder, LevelPlayId);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndILevelPlayComponent(builder);
	}

	public static void StartILevelPlayComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddLevelPlayId(FlatBufferBuilder builder, int levelPlayId)
	{
		builder.AddInt(1, levelPlayId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ILevelPlayComponent> EndILevelPlayComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayComponent>(builder.EndTable());
	}

	public ILevelPlayComponentT UnPack()
	{
		ILevelPlayComponentT levelPlayComponentT = new ILevelPlayComponentT();
		UnPackTo(levelPlayComponentT);
		return levelPlayComponentT;
	}

	public void UnPackTo(ILevelPlayComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.LevelPlayId = LevelPlayId;
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelPlayComponent> Pack(FlatBufferBuilder builder, ILevelPlayComponentT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelPlayComponent(builder, _o.Disabled, _o.LevelPlayId, _o.NullMask);
	}
}

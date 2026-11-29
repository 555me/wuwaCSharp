using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISimpleCombatComponent : IFlatbufferObject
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

	public int Id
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

	public static ISimpleCombatComponent GetRootAsISimpleCombatComponent(ByteBuffer _bb)
	{
		return GetRootAsISimpleCombatComponent(_bb, default);
	}

	public static ISimpleCombatComponent GetRootAsISimpleCombatComponent(ByteBuffer _bb, ISimpleCombatComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISimpleCombatComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISimpleCombatComponent> CreateISimpleCombatComponent(FlatBufferBuilder builder, bool Disabled = false, int Id = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndISimpleCombatComponent(builder);
	}

	public static void StartISimpleCombatComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISimpleCombatComponent> EndISimpleCombatComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISimpleCombatComponent>(builder.EndTable());
	}

	public ISimpleCombatComponentT UnPack()
	{
		ISimpleCombatComponentT simpleCombatComponentT = new ISimpleCombatComponentT();
		UnPackTo(simpleCombatComponentT);
		return simpleCombatComponentT;
	}

	public void UnPackTo(ISimpleCombatComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Id = Id;
		_o.NullMask = NullMask;
	}

	public static Offset<ISimpleCombatComponent> Pack(FlatBufferBuilder builder, ISimpleCombatComponentT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISimpleCombatComponent(builder, _o.Disabled, _o.Id, _o.NullMask);
	}
}

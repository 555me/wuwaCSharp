using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicTeleportComponent : IFlatbufferObject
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

	public IPosA? Offset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int PhantomSkillId
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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

	public static IDynamicTeleportComponent GetRootAsIDynamicTeleportComponent(ByteBuffer _bb)
	{
		return GetRootAsIDynamicTeleportComponent(_bb, default);
	}

	public static IDynamicTeleportComponent GetRootAsIDynamicTeleportComponent(ByteBuffer _bb, IDynamicTeleportComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicTeleportComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicTeleportComponent> CreateIDynamicTeleportComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IPosA> OffsetOffset = default(Offset<IPosA>), int PhantomSkillId = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPhantomSkillId(builder, PhantomSkillId);
		AddOffset(builder, OffsetOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIDynamicTeleportComponent(builder);
	}

	public static void StartIDynamicTeleportComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IPosA> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, offsetOffset.Value, 0);
	}

	public static void AddPhantomSkillId(FlatBufferBuilder builder, int phantomSkillId)
	{
		builder.AddInt(2, phantomSkillId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDynamicTeleportComponent> EndIDynamicTeleportComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicTeleportComponent>(builder.EndTable());
	}

	public IDynamicTeleportComponentT UnPack()
	{
		IDynamicTeleportComponentT dynamicTeleportComponentT = new IDynamicTeleportComponentT();
		UnPackTo(dynamicTeleportComponentT);
		return dynamicTeleportComponentT;
	}

	public void UnPackTo(IDynamicTeleportComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.PhantomSkillId = PhantomSkillId;
		_o.NullMask = NullMask;
	}

	public static Offset<IDynamicTeleportComponent> Pack(FlatBufferBuilder builder, IDynamicTeleportComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosA> offsetOffset = ((_o.Offset == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.Offset));
		return CreateIDynamicTeleportComponent(builder, _o.Disabled, offsetOffset, _o.PhantomSkillId, _o.NullMask);
	}
}

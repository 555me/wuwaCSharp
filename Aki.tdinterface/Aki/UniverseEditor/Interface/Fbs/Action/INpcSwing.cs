using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcSwing : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcLeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcLeisureInteract.SitDown;
			}
			return (ENpcLeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool KeepState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int TargetNpcId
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

	public string SwingDa
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool SkipSitDown
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static INpcSwing GetRootAsINpcSwing(ByteBuffer _bb)
	{
		return GetRootAsINpcSwing(_bb, default);
	}

	public static INpcSwing GetRootAsINpcSwing(ByteBuffer _bb, INpcSwing obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcSwing __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSwingDaBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSwingDaArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<INpcSwing> CreateINpcSwing(FlatBufferBuilder builder, ENpcLeisureInteract Type = ENpcLeisureInteract.SitDown, bool KeepState = false, int TargetNpcId = 0, StringOffset SwingDaOffset = default(StringOffset), int EntityId = 0, bool SkipSitDown = false, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddEntityId(builder, EntityId);
		AddSwingDa(builder, SwingDaOffset);
		AddTargetNpcId(builder, TargetNpcId);
		AddNullMask(builder, NullMask);
		AddSkipSitDown(builder, SkipSitDown);
		AddKeepState(builder, KeepState);
		AddType(builder, Type);
		return EndINpcSwing(builder);
	}

	public static void StartINpcSwing(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcLeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddKeepState(FlatBufferBuilder builder, bool keepState)
	{
		builder.AddBool(1, keepState, false);
	}

	public static void AddTargetNpcId(FlatBufferBuilder builder, int targetNpcId)
	{
		builder.AddInt(2, targetNpcId, 0);
	}

	public static void AddSwingDa(FlatBufferBuilder builder, StringOffset swingDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, swingDaOffset.Value, 0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(4, entityId, 0);
	}

	public static void AddSkipSitDown(FlatBufferBuilder builder, bool skipSitDown)
	{
		builder.AddBool(5, skipSitDown, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<INpcSwing> EndINpcSwing(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcSwing>(builder.EndTable());
	}

	public INpcSwingT UnPack()
	{
		INpcSwingT npcSwingT = new INpcSwingT();
		UnPackTo(npcSwingT);
		return npcSwingT;
	}

	public void UnPackTo(INpcSwingT _o)
	{
		_o.Type = Type;
		_o.KeepState = KeepState;
		_o.TargetNpcId = TargetNpcId;
		_o.SwingDa = SwingDa;
		_o.EntityId = EntityId;
		_o.SkipSitDown = SkipSitDown;
		_o.NullMask = NullMask;
	}

	public static Offset<INpcSwing> Pack(FlatBufferBuilder builder, INpcSwingT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset swingDaOffset = ((_o.SwingDa == null) ? default(StringOffset) : builder.CreateString(_o.SwingDa));
		return CreateINpcSwing(builder, _o.Type, _o.KeepState, _o.TargetNpcId, swingDaOffset, _o.EntityId, _o.SkipSitDown, _o.NullMask);
	}
}

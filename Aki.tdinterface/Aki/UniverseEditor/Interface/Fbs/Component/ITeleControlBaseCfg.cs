using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITeleControlBaseCfg : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string CommonConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool CanRotate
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

	public bool InitialGravity
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ITeleControlBaseCfg GetRootAsITeleControlBaseCfg(ByteBuffer _bb)
	{
		return GetRootAsITeleControlBaseCfg(_bb, default);
	}

	public static ITeleControlBaseCfg GetRootAsITeleControlBaseCfg(ByteBuffer _bb, ITeleControlBaseCfg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleControlBaseCfg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCommonConfigBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCommonConfigArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ITeleControlBaseCfg> CreateITeleControlBaseCfg(FlatBufferBuilder builder, StringOffset CommonConfigOffset = default(StringOffset), bool CanRotate = false, bool InitialGravity = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCommonConfig(builder, CommonConfigOffset);
		AddNullMask(builder, NullMask);
		AddInitialGravity(builder, InitialGravity);
		AddCanRotate(builder, CanRotate);
		return EndITeleControlBaseCfg(builder);
	}

	public static void StartITeleControlBaseCfg(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddCommonConfig(FlatBufferBuilder builder, StringOffset commonConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, commonConfigOffset.Value, 0);
	}

	public static void AddCanRotate(FlatBufferBuilder builder, bool canRotate)
	{
		builder.AddBool(1, canRotate, false);
	}

	public static void AddInitialGravity(FlatBufferBuilder builder, bool initialGravity)
	{
		builder.AddBool(2, initialGravity, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITeleControlBaseCfg> EndITeleControlBaseCfg(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleControlBaseCfg>(builder.EndTable());
	}

	public ITeleControlBaseCfgT UnPack()
	{
		ITeleControlBaseCfgT teleControlBaseCfgT = new ITeleControlBaseCfgT();
		UnPackTo(teleControlBaseCfgT);
		return teleControlBaseCfgT;
	}

	public void UnPackTo(ITeleControlBaseCfgT _o)
	{
		_o.CommonConfig = CommonConfig;
		_o.CanRotate = CanRotate;
		_o.InitialGravity = InitialGravity;
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleControlBaseCfg> Pack(FlatBufferBuilder builder, ITeleControlBaseCfgT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset commonConfigOffset = ((_o.CommonConfig == null) ? default(StringOffset) : builder.CreateString(_o.CommonConfig));
		return CreateITeleControlBaseCfg(builder, commonConfigOffset, _o.CanRotate, _o.InitialGravity, _o.NullMask);
	}
}

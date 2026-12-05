using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFixedFill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFillType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFillType.Fixed;
			}
			return (EFillType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ModelId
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

	public IPieceIndex? Centre
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPieceIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IJigsawConfig? Config
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IJigsawConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IFixedFill GetRootAsIFixedFill(ByteBuffer _bb)
	{
		return GetRootAsIFixedFill(_bb, default);
	}

	public static IFixedFill GetRootAsIFixedFill(ByteBuffer _bb, IFixedFill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixedFill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFixedFill> CreateIFixedFill(FlatBufferBuilder builder, EFillType Type = EFillType.Fixed, int ModelId = 0, Offset<IPieceIndex> CentreOffset = default(Offset<IPieceIndex>), Offset<IJigsawConfig> ConfigOffset = default(Offset<IJigsawConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddConfig(builder, ConfigOffset);
		AddCentre(builder, CentreOffset);
		AddModelId(builder, ModelId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIFixedFill(builder);
	}

	public static void StartIFixedFill(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EFillType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddModelId(FlatBufferBuilder builder, int modelId)
	{
		builder.AddInt(1, modelId, 0);
	}

	public static void AddCentre(FlatBufferBuilder builder, Offset<IPieceIndex> centreOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, centreOffset.Value, 0);
	}

	public static void AddConfig(FlatBufferBuilder builder, Offset<IJigsawConfig> configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, configOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IFixedFill> EndIFixedFill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixedFill>(builder.EndTable());
	}

	public IFixedFillT UnPack()
	{
		IFixedFillT fixedFillT = new IFixedFillT();
		UnPackTo(fixedFillT);
		return fixedFillT;
	}

	public void UnPackTo(IFixedFillT _o)
	{
		_o.Type = Type;
		_o.ModelId = ModelId;
		_o.Centre = (Centre.HasValue ? Centre.Value.UnPack() : null);
		_o.Config = (Config.HasValue ? Config.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IFixedFill> Pack(FlatBufferBuilder builder, IFixedFillT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPieceIndex> centreOffset = ((_o.Centre == null) ? default(Offset<IPieceIndex>) : IPieceIndex.Pack(builder, _o.Centre));
		Offset<IJigsawConfig> configOffset = ((_o.Config == null) ? default(Offset<IJigsawConfig>) : IJigsawConfig.Pack(builder, _o.Config));
		return CreateIFixedFill(builder, _o.Type, _o.ModelId, centreOffset, configOffset, _o.NullMask);
	}
}

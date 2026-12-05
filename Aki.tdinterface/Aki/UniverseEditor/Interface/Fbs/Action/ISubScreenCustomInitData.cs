using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubScreenCustomInitData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESubScreenInitDataType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESubScreenInitDataType.Preset;
			}
			return (ESubScreenInitDataType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string SubScreenKey
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ISubScreenConfig? InitConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISubScreenConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISubScreenCustomInitData GetRootAsISubScreenCustomInitData(ByteBuffer _bb)
	{
		return GetRootAsISubScreenCustomInitData(_bb, default);
	}

	public static ISubScreenCustomInitData GetRootAsISubScreenCustomInitData(ByteBuffer _bb, ISubScreenCustomInitData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubScreenCustomInitData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSubScreenKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSubScreenKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISubScreenCustomInitData> CreateISubScreenCustomInitData(FlatBufferBuilder builder, ESubScreenInitDataType Type = ESubScreenInitDataType.Preset, StringOffset SubScreenKeyOffset = default(StringOffset), Offset<ISubScreenConfig> InitConfigOffset = default(Offset<ISubScreenConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInitConfig(builder, InitConfigOffset);
		AddSubScreenKey(builder, SubScreenKeyOffset);
		AddType(builder, Type);
		return EndISubScreenCustomInitData(builder);
	}

	public static void StartISubScreenCustomInitData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESubScreenInitDataType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSubScreenKey(FlatBufferBuilder builder, StringOffset subScreenKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, subScreenKeyOffset.Value, 0);
	}

	public static void AddInitConfig(FlatBufferBuilder builder, Offset<ISubScreenConfig> initConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, initConfigOffset.Value, 0);
	}

	public static Offset<ISubScreenCustomInitData> EndISubScreenCustomInitData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubScreenCustomInitData>(builder.EndTable());
	}

	public ISubScreenCustomInitDataT UnPack()
	{
		ISubScreenCustomInitDataT subScreenCustomInitDataT = new ISubScreenCustomInitDataT();
		UnPackTo(subScreenCustomInitDataT);
		return subScreenCustomInitDataT;
	}

	public void UnPackTo(ISubScreenCustomInitDataT _o)
	{
		_o.Type = Type;
		_o.SubScreenKey = SubScreenKey;
		_o.InitConfig = (InitConfig.HasValue ? InitConfig.Value.UnPack() : null);
	}

	public static Offset<ISubScreenCustomInitData> Pack(FlatBufferBuilder builder, ISubScreenCustomInitDataT _o)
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
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset subScreenKeyOffset = ((_o.SubScreenKey == null) ? default(StringOffset) : builder.CreateString(_o.SubScreenKey));
		Offset<ISubScreenConfig> initConfigOffset = ((_o.InitConfig == null) ? default(Offset<ISubScreenConfig>) : ISubScreenConfig.Pack(builder, _o.InitConfig));
		return CreateISubScreenCustomInitData(builder, _o.Type, subScreenKeyOffset, initConfigOffset);
	}
}

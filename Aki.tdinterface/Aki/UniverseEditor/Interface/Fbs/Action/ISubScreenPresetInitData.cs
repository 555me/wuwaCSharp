using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubScreenPresetInitData : IFlatbufferObject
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

	public ESubScreenInitPreset AnchorType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ESubScreenInitPreset.Left;
			}
			return (ESubScreenInitPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISubScreenPresetInitData GetRootAsISubScreenPresetInitData(ByteBuffer _bb)
	{
		return GetRootAsISubScreenPresetInitData(_bb, default);
	}

	public static ISubScreenPresetInitData GetRootAsISubScreenPresetInitData(ByteBuffer _bb, ISubScreenPresetInitData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubScreenPresetInitData __assign(int _i, ByteBuffer _bb)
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

	public static Offset<ISubScreenPresetInitData> CreateISubScreenPresetInitData(FlatBufferBuilder builder, ESubScreenInitDataType Type = ESubScreenInitDataType.Preset, StringOffset SubScreenKeyOffset = default(StringOffset), ESubScreenInitPreset AnchorType = ESubScreenInitPreset.Left)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSubScreenKey(builder, SubScreenKeyOffset);
		AddAnchorType(builder, AnchorType);
		AddType(builder, Type);
		return EndISubScreenPresetInitData(builder);
	}

	public static void StartISubScreenPresetInitData(FlatBufferBuilder builder)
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

	public static void AddAnchorType(FlatBufferBuilder builder, ESubScreenInitPreset anchorType)
	{
		builder.AddByte(2, (byte)anchorType, (byte)0);
	}

	public static Offset<ISubScreenPresetInitData> EndISubScreenPresetInitData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubScreenPresetInitData>(builder.EndTable());
	}

	public ISubScreenPresetInitDataT UnPack()
	{
		ISubScreenPresetInitDataT subScreenPresetInitDataT = new ISubScreenPresetInitDataT();
		UnPackTo(subScreenPresetInitDataT);
		return subScreenPresetInitDataT;
	}

	public void UnPackTo(ISubScreenPresetInitDataT _o)
	{
		_o.Type = Type;
		_o.SubScreenKey = SubScreenKey;
		_o.AnchorType = AnchorType;
	}

	public static Offset<ISubScreenPresetInitData> Pack(FlatBufferBuilder builder, ISubScreenPresetInitDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset subScreenKeyOffset = ((_o.SubScreenKey == null) ? default(StringOffset) : builder.CreateString(_o.SubScreenKey));
		return CreateISubScreenPresetInitData(builder, _o.Type, subScreenKeyOffset, _o.AnchorType);
	}
}

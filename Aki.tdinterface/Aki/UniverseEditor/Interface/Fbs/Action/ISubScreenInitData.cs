using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubScreenInitData : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISubScreenInitData GetRootAsISubScreenInitData(ByteBuffer _bb)
	{
		return GetRootAsISubScreenInitData(_bb, default);
	}

	public static ISubScreenInitData GetRootAsISubScreenInitData(ByteBuffer _bb, ISubScreenInitData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubScreenInitData __assign(int _i, ByteBuffer _bb)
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

	public static Offset<ISubScreenInitData> CreateISubScreenInitData(FlatBufferBuilder builder, ESubScreenInitDataType Type = ESubScreenInitDataType.Preset, StringOffset SubScreenKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSubScreenKey(builder, SubScreenKeyOffset);
		AddType(builder, Type);
		return EndISubScreenInitData(builder);
	}

	public static void StartISubScreenInitData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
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

	public static Offset<ISubScreenInitData> EndISubScreenInitData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubScreenInitData>(builder.EndTable());
	}

	public ISubScreenInitDataT UnPack()
	{
		ISubScreenInitDataT subScreenInitDataT = new ISubScreenInitDataT();
		UnPackTo(subScreenInitDataT);
		return subScreenInitDataT;
	}

	public void UnPackTo(ISubScreenInitDataT _o)
	{
		_o.Type = Type;
		_o.SubScreenKey = SubScreenKey;
	}

	public static Offset<ISubScreenInitData> Pack(FlatBufferBuilder builder, ISubScreenInitDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset subScreenKeyOffset = ((_o.SubScreenKey == null) ? default(StringOffset) : builder.CreateString(_o.SubScreenKey));
		return CreateISubScreenInitData(builder, _o.Type, subScreenKeyOffset);
	}
}

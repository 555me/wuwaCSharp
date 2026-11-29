using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStateRepPerfMontagePath : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStateRepPerfType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStateRepPerfType.SkillId;
			}
			return (EStateRepPerfType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string MontagePath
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

	public string MontageName
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IStateRepPerfMontagePath GetRootAsIStateRepPerfMontagePath(ByteBuffer _bb)
	{
		return GetRootAsIStateRepPerfMontagePath(_bb, default);
	}

	public static IStateRepPerfMontagePath GetRootAsIStateRepPerfMontagePath(ByteBuffer _bb, IStateRepPerfMontagePath obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateRepPerfMontagePath __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMontagePathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMontagePathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetMontageNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMontageNameArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IStateRepPerfMontagePath> CreateIStateRepPerfMontagePath(FlatBufferBuilder builder, EStateRepPerfType Type = EStateRepPerfType.SkillId, StringOffset MontagePathOffset = default(StringOffset), StringOffset MontageNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMontageName(builder, MontageNameOffset);
		AddMontagePath(builder, MontagePathOffset);
		AddType(builder, Type);
		return EndIStateRepPerfMontagePath(builder);
	}

	public static void StartIStateRepPerfMontagePath(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EStateRepPerfType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMontagePath(FlatBufferBuilder builder, StringOffset montagePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, montagePathOffset.Value, 0);
	}

	public static void AddMontageName(FlatBufferBuilder builder, StringOffset montageNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, montageNameOffset.Value, 0);
	}

	public static Offset<IStateRepPerfMontagePath> EndIStateRepPerfMontagePath(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStateRepPerfMontagePath>(builder.EndTable());
	}

	public IStateRepPerfMontagePathT UnPack()
	{
		IStateRepPerfMontagePathT stateRepPerfMontagePathT = new IStateRepPerfMontagePathT();
		UnPackTo(stateRepPerfMontagePathT);
		return stateRepPerfMontagePathT;
	}

	public void UnPackTo(IStateRepPerfMontagePathT _o)
	{
		_o.Type = Type;
		_o.MontagePath = MontagePath;
		_o.MontageName = MontageName;
	}

	public static Offset<IStateRepPerfMontagePath> Pack(FlatBufferBuilder builder, IStateRepPerfMontagePathT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset montagePathOffset = ((_o.MontagePath == null) ? default(StringOffset) : builder.CreateString(_o.MontagePath));
		StringOffset montageNameOffset = ((_o.MontageName == null) ? default(StringOffset) : builder.CreateString(_o.MontageName));
		return CreateIStateRepPerfMontagePath(builder, _o.Type, montagePathOffset, montageNameOffset);
	}
}

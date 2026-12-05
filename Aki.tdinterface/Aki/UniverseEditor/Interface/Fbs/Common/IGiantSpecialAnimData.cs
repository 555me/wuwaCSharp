using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantSpecialAnimData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantAnimationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantAnimationType.Idle;
			}
			return (EGiantAnimationType)__p.bb.Get(num + __p.bb_pos);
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

	public bool IsCanBeInterrupt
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

	public static IGiantSpecialAnimData GetRootAsIGiantSpecialAnimData(ByteBuffer _bb)
	{
		return GetRootAsIGiantSpecialAnimData(_bb, default);
	}

	public static IGiantSpecialAnimData GetRootAsIGiantSpecialAnimData(ByteBuffer _bb, IGiantSpecialAnimData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantSpecialAnimData __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IGiantSpecialAnimData> CreateIGiantSpecialAnimData(FlatBufferBuilder builder, EGiantAnimationType Type = EGiantAnimationType.Idle, StringOffset MontagePathOffset = default(StringOffset), bool IsCanBeInterrupt = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMontagePath(builder, MontagePathOffset);
		AddNullMask(builder, NullMask);
		AddIsCanBeInterrupt(builder, IsCanBeInterrupt);
		AddType(builder, Type);
		return EndIGiantSpecialAnimData(builder);
	}

	public static void StartIGiantSpecialAnimData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EGiantAnimationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMontagePath(FlatBufferBuilder builder, StringOffset montagePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, montagePathOffset.Value, 0);
	}

	public static void AddIsCanBeInterrupt(FlatBufferBuilder builder, bool isCanBeInterrupt)
	{
		builder.AddBool(2, isCanBeInterrupt, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IGiantSpecialAnimData> EndIGiantSpecialAnimData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantSpecialAnimData>(builder.EndTable());
	}

	public IGiantSpecialAnimDataT UnPack()
	{
		IGiantSpecialAnimDataT giantSpecialAnimDataT = new IGiantSpecialAnimDataT();
		UnPackTo(giantSpecialAnimDataT);
		return giantSpecialAnimDataT;
	}

	public void UnPackTo(IGiantSpecialAnimDataT _o)
	{
		_o.Type = Type;
		_o.MontagePath = MontagePath;
		_o.IsCanBeInterrupt = IsCanBeInterrupt;
		_o.NullMask = NullMask;
	}

	public static Offset<IGiantSpecialAnimData> Pack(FlatBufferBuilder builder, IGiantSpecialAnimDataT _o)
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
		StringOffset montagePathOffset = ((_o.MontagePath == null) ? default(StringOffset) : builder.CreateString(_o.MontagePath));
		return CreateIGiantSpecialAnimData(builder, _o.Type, montagePathOffset, _o.IsCanBeInterrupt, _o.NullMask);
	}
}

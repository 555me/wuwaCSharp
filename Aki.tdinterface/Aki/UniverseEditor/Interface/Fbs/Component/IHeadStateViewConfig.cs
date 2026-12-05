using System;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHeadStateViewConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHeadStateViewType HeadStateViewType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHeadStateViewType.None;
			}
			return (EHeadStateViewType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ZOffset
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

	public int ForwardOffset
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

	public string HeadStateSocketName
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHeadStateViewConfig GetRootAsIHeadStateViewConfig(ByteBuffer _bb)
	{
		return GetRootAsIHeadStateViewConfig(_bb, default);
	}

	public static IHeadStateViewConfig GetRootAsIHeadStateViewConfig(ByteBuffer _bb, IHeadStateViewConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHeadStateViewConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetHeadStateSocketNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetHeadStateSocketNameArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IHeadStateViewConfig> CreateIHeadStateViewConfig(FlatBufferBuilder builder, EHeadStateViewType HeadStateViewType = EHeadStateViewType.None, int ZOffset = 0, int ForwardOffset = 0, StringOffset HeadStateSocketNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddHeadStateSocketName(builder, HeadStateSocketNameOffset);
		AddForwardOffset(builder, ForwardOffset);
		AddZOffset(builder, ZOffset);
		AddHeadStateViewType(builder, HeadStateViewType);
		return EndIHeadStateViewConfig(builder);
	}

	public static void StartIHeadStateViewConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddHeadStateViewType(FlatBufferBuilder builder, EHeadStateViewType headStateViewType)
	{
		builder.AddByte(0, (byte)headStateViewType, (byte)0);
	}

	public static void AddZOffset(FlatBufferBuilder builder, int zOffset)
	{
		builder.AddInt(1, zOffset, 0);
	}

	public static void AddForwardOffset(FlatBufferBuilder builder, int forwardOffset)
	{
		builder.AddInt(2, forwardOffset, 0);
	}

	public static void AddHeadStateSocketName(FlatBufferBuilder builder, StringOffset headStateSocketNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, headStateSocketNameOffset.Value, 0);
	}

	public static Offset<IHeadStateViewConfig> EndIHeadStateViewConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHeadStateViewConfig>(builder.EndTable());
	}

	public IHeadStateViewConfigT UnPack()
	{
		IHeadStateViewConfigT headStateViewConfigT = new IHeadStateViewConfigT();
		UnPackTo(headStateViewConfigT);
		return headStateViewConfigT;
	}

	public void UnPackTo(IHeadStateViewConfigT _o)
	{
		_o.HeadStateViewType = HeadStateViewType;
		_o.ZOffset = ZOffset;
		_o.ForwardOffset = ForwardOffset;
		_o.HeadStateSocketName = HeadStateSocketName;
	}

	public static Offset<IHeadStateViewConfig> Pack(FlatBufferBuilder builder, IHeadStateViewConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset headStateSocketNameOffset = ((_o.HeadStateSocketName == null) ? default(StringOffset) : builder.CreateString(_o.HeadStateSocketName));
		return CreateIHeadStateViewConfig(builder, _o.HeadStateViewType, _o.ZOffset, _o.ForwardOffset, headStateSocketNameOffset);
	}
}

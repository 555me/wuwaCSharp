using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterCommonMovieCamera : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMovieCameraType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMovieCameraType.Common;
			}
			return (EMovieCameraType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string RowName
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

	public int SpecElementIndex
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

	public static IEnterCommonMovieCamera GetRootAsIEnterCommonMovieCamera(ByteBuffer _bb)
	{
		return GetRootAsIEnterCommonMovieCamera(_bb, default);
	}

	public static IEnterCommonMovieCamera GetRootAsIEnterCommonMovieCamera(ByteBuffer _bb, IEnterCommonMovieCamera obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterCommonMovieCamera __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRowNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetRowNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IEnterCommonMovieCamera> CreateIEnterCommonMovieCamera(FlatBufferBuilder builder, EMovieCameraType Type = EMovieCameraType.Common, StringOffset RowNameOffset = default(StringOffset), int SpecElementIndex = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSpecElementIndex(builder, SpecElementIndex);
		AddRowName(builder, RowNameOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIEnterCommonMovieCamera(builder);
	}

	public static void StartIEnterCommonMovieCamera(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EMovieCameraType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRowName(FlatBufferBuilder builder, StringOffset rowNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rowNameOffset.Value, 0);
	}

	public static void AddSpecElementIndex(FlatBufferBuilder builder, int specElementIndex)
	{
		builder.AddInt(2, specElementIndex, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IEnterCommonMovieCamera> EndIEnterCommonMovieCamera(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterCommonMovieCamera>(builder.EndTable());
	}

	public IEnterCommonMovieCameraT UnPack()
	{
		IEnterCommonMovieCameraT enterCommonMovieCameraT = new IEnterCommonMovieCameraT();
		UnPackTo(enterCommonMovieCameraT);
		return enterCommonMovieCameraT;
	}

	public void UnPackTo(IEnterCommonMovieCameraT _o)
	{
		_o.Type = Type;
		_o.RowName = RowName;
		_o.SpecElementIndex = SpecElementIndex;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnterCommonMovieCamera> Pack(FlatBufferBuilder builder, IEnterCommonMovieCameraT _o)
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
		StringOffset rowNameOffset = ((_o.RowName == null) ? default(StringOffset) : builder.CreateString(_o.RowName));
		return CreateIEnterCommonMovieCamera(builder, _o.Type, rowNameOffset, _o.SpecElementIndex, _o.NullMask);
	}
}

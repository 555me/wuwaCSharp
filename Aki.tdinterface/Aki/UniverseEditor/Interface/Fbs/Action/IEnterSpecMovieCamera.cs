using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterSpecMovieCamera : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnterSpecMovieCamera GetRootAsIEnterSpecMovieCamera(ByteBuffer _bb)
	{
		return GetRootAsIEnterSpecMovieCamera(_bb, default);
	}

	public static IEnterSpecMovieCamera GetRootAsIEnterSpecMovieCamera(ByteBuffer _bb, IEnterSpecMovieCamera obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterSpecMovieCamera __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IEnterSpecMovieCamera> CreateIEnterSpecMovieCamera(FlatBufferBuilder builder, EMovieCameraType Type = EMovieCameraType.Common, StringOffset RowNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRowName(builder, RowNameOffset);
		AddType(builder, Type);
		return EndIEnterSpecMovieCamera(builder);
	}

	public static void StartIEnterSpecMovieCamera(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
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

	public static Offset<IEnterSpecMovieCamera> EndIEnterSpecMovieCamera(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterSpecMovieCamera>(builder.EndTable());
	}

	public IEnterSpecMovieCameraT UnPack()
	{
		IEnterSpecMovieCameraT enterSpecMovieCameraT = new IEnterSpecMovieCameraT();
		UnPackTo(enterSpecMovieCameraT);
		return enterSpecMovieCameraT;
	}

	public void UnPackTo(IEnterSpecMovieCameraT _o)
	{
		_o.Type = Type;
		_o.RowName = RowName;
	}

	public static Offset<IEnterSpecMovieCamera> Pack(FlatBufferBuilder builder, IEnterSpecMovieCameraT _o)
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
		StringOffset rowNameOffset = ((_o.RowName == null) ? default(StringOffset) : builder.CreateString(_o.RowName));
		return CreateIEnterSpecMovieCamera(builder, _o.Type, rowNameOffset);
	}
}

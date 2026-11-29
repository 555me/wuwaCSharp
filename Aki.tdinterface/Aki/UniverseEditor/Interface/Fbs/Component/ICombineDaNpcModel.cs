using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICombineDaNpcModel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcModelType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcModelType.Mesh;
			}
			return (ENpcModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Da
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

	public int InitialHiddenAttachTypesLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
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

	public static ICombineDaNpcModel GetRootAsICombineDaNpcModel(ByteBuffer _bb)
	{
		return GetRootAsICombineDaNpcModel(_bb, default);
	}

	public static ICombineDaNpcModel GetRootAsICombineDaNpcModel(ByteBuffer _bb, ICombineDaNpcModel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICombineDaNpcModel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDaBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDaArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public string InitialHiddenAttachTypes(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<ICombineDaNpcModel> CreateICombineDaNpcModel(FlatBufferBuilder builder, ENpcModelType Type = ENpcModelType.Mesh, StringOffset DaOffset = default(StringOffset), VectorOffset InitialHiddenAttachTypesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddInitialHiddenAttachTypes(builder, InitialHiddenAttachTypesOffset);
		AddDa(builder, DaOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICombineDaNpcModel(builder);
	}

	public static void StartICombineDaNpcModel(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcModelType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDa(FlatBufferBuilder builder, StringOffset daOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, daOffset.Value, 0);
	}

	public static void AddInitialHiddenAttachTypes(FlatBufferBuilder builder, VectorOffset initialHiddenAttachTypesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, initialHiddenAttachTypesOffset.Value, 0);
	}

	public static VectorOffset CreateInitialHiddenAttachTypesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialHiddenAttachTypesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialHiddenAttachTypesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialHiddenAttachTypesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitialHiddenAttachTypesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ICombineDaNpcModel> EndICombineDaNpcModel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICombineDaNpcModel>(builder.EndTable());
	}

	public ICombineDaNpcModelT UnPack()
	{
		ICombineDaNpcModelT combineDaNpcModelT = new ICombineDaNpcModelT();
		UnPackTo(combineDaNpcModelT);
		return combineDaNpcModelT;
	}

	public void UnPackTo(ICombineDaNpcModelT _o)
	{
		_o.Type = Type;
		_o.Da = Da;
		_o.InitialHiddenAttachTypes = new List<string>();
		for (int i = 0; i < InitialHiddenAttachTypesLength; i++)
		{
			_o.InitialHiddenAttachTypes.Add(InitialHiddenAttachTypes(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ICombineDaNpcModel> Pack(FlatBufferBuilder builder, ICombineDaNpcModelT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset daOffset = ((_o.Da == null) ? default(StringOffset) : builder.CreateString(_o.Da));
		VectorOffset initialHiddenAttachTypesOffset = default;
		if (_o.InitialHiddenAttachTypes != null)
		{
			StringOffset[] array = new StringOffset[_o.InitialHiddenAttachTypes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.InitialHiddenAttachTypes[i]);
			}
			initialHiddenAttachTypesOffset = CreateInitialHiddenAttachTypesVector(builder, array);
		}
		return CreateICombineDaNpcModel(builder, _o.Type, daOffset, initialHiddenAttachTypesOffset, _o.NullMask);
	}
}

using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityModel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string BluePrintId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BluePrintClass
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

	public string MeshPath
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

	public string AnimPath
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

	public int MaterialsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityModel GetRootAsIEntityModel(ByteBuffer _bb)
	{
		return GetRootAsIEntityModel(_bb, default);
	}

	public static IEntityModel GetRootAsIEntityModel(ByteBuffer _bb, IEntityModel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityModel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBluePrintIdBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetBluePrintIdArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetBluePrintClassBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBluePrintClassArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetMeshPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMeshPathArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetAnimPathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetAnimPathArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public string Materials(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IEntityModel> CreateIEntityModel(FlatBufferBuilder builder, StringOffset BluePrintIdOffset = default(StringOffset), StringOffset BluePrintClassOffset = default(StringOffset), StringOffset MeshPathOffset = default(StringOffset), StringOffset AnimPathOffset = default(StringOffset), VectorOffset MaterialsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMaterials(builder, MaterialsOffset);
		AddAnimPath(builder, AnimPathOffset);
		AddMeshPath(builder, MeshPathOffset);
		AddBluePrintClass(builder, BluePrintClassOffset);
		AddBluePrintId(builder, BluePrintIdOffset);
		return EndIEntityModel(builder);
	}

	public static void StartIEntityModel(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddBluePrintId(FlatBufferBuilder builder, StringOffset bluePrintIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, bluePrintIdOffset.Value, 0);
	}

	public static void AddBluePrintClass(FlatBufferBuilder builder, StringOffset bluePrintClassOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, bluePrintClassOffset.Value, 0);
	}

	public static void AddMeshPath(FlatBufferBuilder builder, StringOffset meshPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, meshPathOffset.Value, 0);
	}

	public static void AddAnimPath(FlatBufferBuilder builder, StringOffset animPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, animPathOffset.Value, 0);
	}

	public static void AddMaterials(FlatBufferBuilder builder, VectorOffset materialsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, materialsOffset.Value, 0);
	}

	public static VectorOffset CreateMaterialsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMaterialsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMaterialsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMaterialsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMaterialsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEntityModel> EndIEntityModel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityModel>(builder.EndTable());
	}

	public IEntityModelT UnPack()
	{
		IEntityModelT entityModelT = new IEntityModelT();
		UnPackTo(entityModelT);
		return entityModelT;
	}

	public void UnPackTo(IEntityModelT _o)
	{
		_o.BluePrintId = BluePrintId;
		_o.BluePrintClass = BluePrintClass;
		_o.MeshPath = MeshPath;
		_o.AnimPath = AnimPath;
		_o.Materials = new List<string>();
		for (int i = 0; i < MaterialsLength; i++)
		{
			_o.Materials.Add(Materials(i));
		}
	}

	public static Offset<IEntityModel> Pack(FlatBufferBuilder builder, IEntityModelT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset bluePrintIdOffset = ((_o.BluePrintId == null) ? default(StringOffset) : builder.CreateString(_o.BluePrintId));
		StringOffset bluePrintClassOffset = ((_o.BluePrintClass == null) ? default(StringOffset) : builder.CreateString(_o.BluePrintClass));
		StringOffset meshPathOffset = ((_o.MeshPath == null) ? default(StringOffset) : builder.CreateString(_o.MeshPath));
		StringOffset animPathOffset = ((_o.AnimPath == null) ? default(StringOffset) : builder.CreateString(_o.AnimPath));
		VectorOffset materialsOffset = default;
		if (_o.Materials != null)
		{
			StringOffset[] array = new StringOffset[_o.Materials.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Materials[i]);
			}
			materialsOffset = CreateMaterialsVector(builder, array);
		}
		return CreateIEntityModel(builder, bluePrintIdOffset, bluePrintClassOffset, meshPathOffset, animPathOffset, materialsOffset);
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMeshAnimalModel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAnimalModelType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAnimalModelType.Mesh;
			}
			return (EAnimalModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Mesh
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

	public static IMeshAnimalModel GetRootAsIMeshAnimalModel(ByteBuffer _bb)
	{
		return GetRootAsIMeshAnimalModel(_bb, default);
	}

	public static IMeshAnimalModel GetRootAsIMeshAnimalModel(ByteBuffer _bb, IMeshAnimalModel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMeshAnimalModel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMeshBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMeshArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IMeshAnimalModel> CreateIMeshAnimalModel(FlatBufferBuilder builder, EAnimalModelType Type = EAnimalModelType.Mesh, StringOffset MeshOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMesh(builder, MeshOffset);
		AddType(builder, Type);
		return EndIMeshAnimalModel(builder);
	}

	public static void StartIMeshAnimalModel(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAnimalModelType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMesh(FlatBufferBuilder builder, StringOffset meshOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, meshOffset.Value, 0);
	}

	public static Offset<IMeshAnimalModel> EndIMeshAnimalModel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMeshAnimalModel>(builder.EndTable());
	}

	public IMeshAnimalModelT UnPack()
	{
		IMeshAnimalModelT meshAnimalModelT = new IMeshAnimalModelT();
		UnPackTo(meshAnimalModelT);
		return meshAnimalModelT;
	}

	public void UnPackTo(IMeshAnimalModelT _o)
	{
		_o.Type = Type;
		_o.Mesh = Mesh;
	}

	public static Offset<IMeshAnimalModel> Pack(FlatBufferBuilder builder, IMeshAnimalModelT _o)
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
		StringOffset meshOffset = ((_o.Mesh == null) ? default(StringOffset) : builder.CreateString(_o.Mesh));
		return CreateIMeshAnimalModel(builder, _o.Type, meshOffset);
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDaNpcModel : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDaNpcModel GetRootAsIDaNpcModel(ByteBuffer _bb)
	{
		return GetRootAsIDaNpcModel(_bb, default);
	}

	public static IDaNpcModel GetRootAsIDaNpcModel(ByteBuffer _bb, IDaNpcModel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDaNpcModel __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IDaNpcModel> CreateIDaNpcModel(FlatBufferBuilder builder, ENpcModelType Type = ENpcModelType.Mesh, StringOffset DaOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDa(builder, DaOffset);
		AddType(builder, Type);
		return EndIDaNpcModel(builder);
	}

	public static void StartIDaNpcModel(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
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

	public static Offset<IDaNpcModel> EndIDaNpcModel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDaNpcModel>(builder.EndTable());
	}

	public IDaNpcModelT UnPack()
	{
		IDaNpcModelT daNpcModelT = new IDaNpcModelT();
		UnPackTo(daNpcModelT);
		return daNpcModelT;
	}

	public void UnPackTo(IDaNpcModelT _o)
	{
		_o.Type = Type;
		_o.Da = Da;
	}

	public static Offset<IDaNpcModel> Pack(FlatBufferBuilder builder, IDaNpcModelT _o)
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
		StringOffset daOffset = ((_o.Da == null) ? default(StringOffset) : builder.CreateString(_o.Da));
		return CreateIDaNpcModel(builder, _o.Type, daOffset);
	}
}

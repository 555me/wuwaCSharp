using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeActorMPC : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EModifyActorMaterialType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EModifyActorMaterialType.ChangeMaterialData;
			}
			return (EModifyActorMaterialType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string MpcData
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

	public static IChangeActorMPC GetRootAsIChangeActorMPC(ByteBuffer _bb)
	{
		return GetRootAsIChangeActorMPC(_bb, default);
	}

	public static IChangeActorMPC GetRootAsIChangeActorMPC(ByteBuffer _bb, IChangeActorMPC obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeActorMPC __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMpcDataBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMpcDataArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IChangeActorMPC> CreateIChangeActorMPC(FlatBufferBuilder builder, EModifyActorMaterialType Type = EModifyActorMaterialType.ChangeMaterialData, StringOffset MpcDataOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMpcData(builder, MpcDataOffset);
		AddType(builder, Type);
		return EndIChangeActorMPC(builder);
	}

	public static void StartIChangeActorMPC(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EModifyActorMaterialType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMpcData(FlatBufferBuilder builder, StringOffset mpcDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, mpcDataOffset.Value, 0);
	}

	public static Offset<IChangeActorMPC> EndIChangeActorMPC(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeActorMPC>(builder.EndTable());
	}

	public IChangeActorMPCT UnPack()
	{
		IChangeActorMPCT changeActorMPCT = new IChangeActorMPCT();
		UnPackTo(changeActorMPCT);
		return changeActorMPCT;
	}

	public void UnPackTo(IChangeActorMPCT _o)
	{
		_o.Type = Type;
		_o.MpcData = MpcData;
	}

	public static Offset<IChangeActorMPC> Pack(FlatBufferBuilder builder, IChangeActorMPCT _o)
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
		StringOffset mpcDataOffset = ((_o.MpcData == null) ? default(StringOffset) : builder.CreateString(_o.MpcData));
		return CreateIChangeActorMPC(builder, _o.Type, mpcDataOffset);
	}
}

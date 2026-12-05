using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcStandbySit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcStandbyShowMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcStandbyShowMode.Finite;
			}
			return (ENpcStandbyShowMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LookAtConfigsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string Montage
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

	public IMontageId? RegisteredMontageId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FaceExpressionId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PosEntityId
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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

	public static INpcStandbySit GetRootAsINpcStandbySit(ByteBuffer _bb)
	{
		return GetRootAsINpcStandbySit(_bb, default);
	}

	public static INpcStandbySit GetRootAsINpcStandbySit(ByteBuffer _bb, INpcStandbySit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcStandbySit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INpcLookAtConfig? LookAtConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INpcLookAtConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetMontageBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMontageArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<INpcStandbySit> CreateINpcStandbySit(FlatBufferBuilder builder, ENpcStandbyShowMode Type = ENpcStandbyShowMode.Finite, VectorOffset LookAtConfigsOffset = default(VectorOffset), StringOffset MontageOffset = default(StringOffset), Offset<IMontageId> RegisteredMontageIdOffset = default(Offset<IMontageId>), int FaceExpressionId = 0, int PosEntityId = 0, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddPosEntityId(builder, PosEntityId);
		AddFaceExpressionId(builder, FaceExpressionId);
		AddRegisteredMontageId(builder, RegisteredMontageIdOffset);
		AddMontage(builder, MontageOffset);
		AddLookAtConfigs(builder, LookAtConfigsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndINpcStandbySit(builder);
	}

	public static void StartINpcStandbySit(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcStandbyShowMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLookAtConfigs(FlatBufferBuilder builder, VectorOffset lookAtConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, lookAtConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateLookAtConfigsVector(FlatBufferBuilder builder, Offset<INpcLookAtConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLookAtConfigsVectorBlock(FlatBufferBuilder builder, Offset<INpcLookAtConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INpcLookAtConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLookAtConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INpcLookAtConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INpcLookAtConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLookAtConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INpcLookAtConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLookAtConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMontage(FlatBufferBuilder builder, StringOffset montageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, montageOffset.Value, 0);
	}

	public static void AddRegisteredMontageId(FlatBufferBuilder builder, Offset<IMontageId> registeredMontageIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, registeredMontageIdOffset.Value, 0);
	}

	public static void AddFaceExpressionId(FlatBufferBuilder builder, int faceExpressionId)
	{
		builder.AddInt(4, faceExpressionId, 0);
	}

	public static void AddPosEntityId(FlatBufferBuilder builder, int posEntityId)
	{
		builder.AddInt(5, posEntityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<INpcStandbySit> EndINpcStandbySit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcStandbySit>(builder.EndTable());
	}

	public INpcStandbySitT UnPack()
	{
		INpcStandbySitT npcStandbySitT = new INpcStandbySitT();
		UnPackTo(npcStandbySitT);
		return npcStandbySitT;
	}

	public void UnPackTo(INpcStandbySitT _o)
	{
		_o.Type = Type;
		_o.LookAtConfigs = new List<INpcLookAtConfigT>();
		for (int i = 0; i < LookAtConfigsLength; i++)
		{
			_o.LookAtConfigs.Add(LookAtConfigs(i).HasValue ? LookAtConfigs(i).Value.UnPack() : null);
		}
		_o.Montage = Montage;
		_o.RegisteredMontageId = (RegisteredMontageId.HasValue ? RegisteredMontageId.Value.UnPack() : null);
		_o.FaceExpressionId = FaceExpressionId;
		_o.PosEntityId = PosEntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<INpcStandbySit> Pack(FlatBufferBuilder builder, INpcStandbySitT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset lookAtConfigsOffset = default;
		if (_o.LookAtConfigs != null)
		{
			Offset<INpcLookAtConfig>[] array = new Offset<INpcLookAtConfig>[_o.LookAtConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = INpcLookAtConfig.Pack(builder, _o.LookAtConfigs[i]);
			}
			lookAtConfigsOffset = CreateLookAtConfigsVector(builder, array);
		}
		StringOffset montageOffset = ((_o.Montage == null) ? default(StringOffset) : builder.CreateString(_o.Montage));
		Offset<IMontageId> registeredMontageIdOffset = ((_o.RegisteredMontageId == null) ? default(Offset<IMontageId>) : IMontageId.Pack(builder, _o.RegisteredMontageId));
		return CreateINpcStandbySit(builder, _o.Type, lookAtConfigsOffset, montageOffset, registeredMontageIdOffset, _o.FaceExpressionId, _o.PosEntityId, _o.NullMask);
	}
}

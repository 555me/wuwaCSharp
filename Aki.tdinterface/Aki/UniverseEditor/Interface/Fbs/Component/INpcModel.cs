using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcModel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EModelType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EModelType.LevelPrefab;
			}
			return (EModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string BlueprintPath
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

	public TNpcModelType NpcModelType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TNpcModelType.NONE;
			}
			return (TNpcModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Abp
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int BattleSocketsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NormalSocketsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float LookingUpAngle
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public EBodyType BodyType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return EBodyType.None;
			}
			return (EBodyType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float NameZaxisOffset
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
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

	public static INpcModel GetRootAsINpcModel(ByteBuffer _bb)
	{
		return GetRootAsINpcModel(_bb, default);
	}

	public static INpcModel GetRootAsINpcModel(ByteBuffer _bb, INpcModel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcModel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBlueprintPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBlueprintPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? NpcModel<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICombineDaNpcModel NpcModelAsICombineDaNpcModel()
	{
		return this.NpcModel<ICombineDaNpcModel>().Value;
	}

	public IDaNpcModel NpcModelAsIDaNpcModel()
	{
		return this.NpcModel<IDaNpcModel>().Value;
	}

	public IMeshNpcModel NpcModelAsIMeshNpcModel()
	{
		return this.NpcModel<IMeshNpcModel>().Value;
	}

	public Span<byte> GetAbpBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetAbpArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public string BattleSockets(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string NormalSockets(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<INpcModel> CreateINpcModel(FlatBufferBuilder builder, EModelType Type = EModelType.LevelPrefab, StringOffset BlueprintPathOffset = default(StringOffset), TNpcModelType NpcModel_type = TNpcModelType.NONE, int NpcModelOffset = 0, StringOffset AbpOffset = default(StringOffset), VectorOffset BattleSocketsOffset = default(VectorOffset), VectorOffset NormalSocketsOffset = default(VectorOffset), float LookingUpAngle = 0f, EBodyType BodyType = EBodyType.None, float NameZaxisOffset = 0f, byte NullMask = 0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddNameZaxisOffset(builder, NameZaxisOffset);
		AddLookingUpAngle(builder, LookingUpAngle);
		AddNormalSockets(builder, NormalSocketsOffset);
		AddBattleSockets(builder, BattleSocketsOffset);
		AddAbp(builder, AbpOffset);
		AddNpcModel(builder, NpcModelOffset);
		AddBlueprintPath(builder, BlueprintPathOffset);
		AddNullMask(builder, NullMask);
		AddBodyType(builder, BodyType);
		AddNpcModelType(builder, NpcModel_type);
		AddType(builder, Type);
		return EndINpcModel(builder);
	}

	public static void StartINpcModel(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddType(FlatBufferBuilder builder, EModelType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBlueprintPath(FlatBufferBuilder builder, StringOffset blueprintPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, blueprintPathOffset.Value, 0);
	}

	public static void AddNpcModelType(FlatBufferBuilder builder, TNpcModelType npcModelType)
	{
		builder.AddByte(2, (byte)npcModelType, (byte)0);
	}

	public static void AddNpcModel(FlatBufferBuilder builder, int npcModelOffset)
	{
		builder.AddOffset(3, npcModelOffset, 0);
	}

	public static void AddAbp(FlatBufferBuilder builder, StringOffset abpOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, abpOffset.Value, 0);
	}

	public static void AddBattleSockets(FlatBufferBuilder builder, VectorOffset battleSocketsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, battleSocketsOffset.Value, 0);
	}

	public static VectorOffset CreateBattleSocketsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBattleSocketsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBattleSocketsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBattleSocketsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBattleSocketsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNormalSockets(FlatBufferBuilder builder, VectorOffset normalSocketsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, normalSocketsOffset.Value, 0);
	}

	public static VectorOffset CreateNormalSocketsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNormalSocketsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNormalSocketsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNormalSocketsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNormalSocketsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLookingUpAngle(FlatBufferBuilder builder, float lookingUpAngle)
	{
		builder.AddFloat(7, lookingUpAngle, 0.0);
	}

	public static void AddBodyType(FlatBufferBuilder builder, EBodyType bodyType)
	{
		builder.AddByte(8, (byte)bodyType, (byte)0);
	}

	public static void AddNameZaxisOffset(FlatBufferBuilder builder, float nameZaxisOffset)
	{
		builder.AddFloat(9, nameZaxisOffset, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<INpcModel> EndINpcModel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcModel>(builder.EndTable());
	}

	public INpcModelT UnPack()
	{
		INpcModelT npcModelT = new INpcModelT();
		UnPackTo(npcModelT);
		return npcModelT;
	}

	public void UnPackTo(INpcModelT _o)
	{
		_o.Type = Type;
		_o.BlueprintPath = BlueprintPath;
		_o.NpcModel = new TNpcModelTypeUnion();
		_o.NpcModel.Type = NpcModelType;
		switch (NpcModelType)
		{
		case TNpcModelType.ICombineDaNpcModel:
			_o.NpcModel.Value = (this.NpcModel<ICombineDaNpcModel>().HasValue ? this.NpcModel<ICombineDaNpcModel>().Value.UnPack() : null);
			break;
		case TNpcModelType.IDaNpcModel:
			_o.NpcModel.Value = (this.NpcModel<IDaNpcModel>().HasValue ? this.NpcModel<IDaNpcModel>().Value.UnPack() : null);
			break;
		case TNpcModelType.IMeshNpcModel:
			_o.NpcModel.Value = (this.NpcModel<IMeshNpcModel>().HasValue ? this.NpcModel<IMeshNpcModel>().Value.UnPack() : null);
			break;
		}
		_o.Abp = Abp;
		_o.BattleSockets = new List<string>();
		for (int i = 0; i < BattleSocketsLength; i++)
		{
			_o.BattleSockets.Add(BattleSockets(i));
		}
		_o.NormalSockets = new List<string>();
		for (int j = 0; j < NormalSocketsLength; j++)
		{
			_o.NormalSockets.Add(NormalSockets(j));
		}
		_o.LookingUpAngle = LookingUpAngle;
		_o.BodyType = BodyType;
		_o.NameZaxisOffset = NameZaxisOffset;
		_o.NullMask = NullMask;
	}

	public static Offset<INpcModel> Pack(FlatBufferBuilder builder, INpcModelT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset blueprintPathOffset = ((_o.BlueprintPath == null) ? default(StringOffset) : builder.CreateString(_o.BlueprintPath));
		TNpcModelType npcModel_type = ((_o.NpcModel != null) ? _o.NpcModel.Type : TNpcModelType.NONE);
		int npcModelOffset = ((_o.NpcModel != null) ? TNpcModelTypeUnion.Pack(builder, _o.NpcModel) : 0);
		StringOffset abpOffset = ((_o.Abp == null) ? default(StringOffset) : builder.CreateString(_o.Abp));
		VectorOffset battleSocketsOffset = default;
		if (_o.BattleSockets != null)
		{
			StringOffset[] array = new StringOffset[_o.BattleSockets.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.BattleSockets[i]);
			}
			battleSocketsOffset = CreateBattleSocketsVector(builder, array);
		}
		VectorOffset normalSocketsOffset = default;
		if (_o.NormalSockets != null)
		{
			StringOffset[] array2 = new StringOffset[_o.NormalSockets.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = builder.CreateString(_o.NormalSockets[j]);
			}
			normalSocketsOffset = CreateNormalSocketsVector(builder, array2);
		}
		return CreateINpcModel(builder, _o.Type, blueprintPathOffset, npcModel_type, npcModelOffset, abpOffset, battleSocketsOffset, normalSocketsOffset, _o.LookingUpAngle, _o.BodyType, _o.NameZaxisOffset, _o.NullMask);
	}
}

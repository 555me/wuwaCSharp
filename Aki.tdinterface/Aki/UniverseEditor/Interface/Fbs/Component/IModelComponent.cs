using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IModelComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TModelType ModelTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TModelType.NONE;
			}
			return (TModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int HalfHeight
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TrackHeight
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

	public int PerformanceTagsLength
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

	public bool AoiFadeOut
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string PerformanceFaceSkeletalMeshPath
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsUseSeqFace
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EAbpAnimScheme AbpAnimScheme
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return EAbpAnimScheme.Default;
			}
			return (EAbpAnimScheme)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICollisionChannelConfig? CollisionChannelConfig
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(ICollisionChannelConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int DefaultDecorationIdsLength
	{
		get
		{
			int num = __p.__offset(26);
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
			int num = __p.__offset(28);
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

	public static IModelComponent GetRootAsIModelComponent(ByteBuffer _bb)
	{
		return GetRootAsIModelComponent(_bb, default);
	}

	public static IModelComponent GetRootAsIModelComponent(ByteBuffer _bb, IModelComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModelComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ModelType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAnimalModel ModelTypeAsIAnimalModel()
	{
		return this.ModelType<IAnimalModel>().Value;
	}

	public ILevelPrefab ModelTypeAsILevelPrefab()
	{
		return this.ModelType<ILevelPrefab>().Value;
	}

	public IModelId ModelTypeAsIModelId()
	{
		return this.ModelType<IModelId>().Value;
	}

	public INpcModel ModelTypeAsINpcModel()
	{
		return this.ModelType<INpcModel>().Value;
	}

	public int PerformanceTags(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPerformanceTagsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetPerformanceTagsArray()
	{
		return __p.__vector_as_array<int>(14);
	}

	public Span<byte> GetPerformanceFaceSkeletalMeshPathBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetPerformanceFaceSkeletalMeshPathArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public string DefaultDecorationIds(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IModelComponent> CreateIModelComponent(FlatBufferBuilder builder, bool Disabled = false, TModelType ModelType_type = TModelType.NONE, int ModelTypeOffset = 0, int HalfHeight = 0, int TrackHeight = 0, VectorOffset PerformanceTagsOffset = default(VectorOffset), bool AoiFadeOut = false, StringOffset PerformanceFaceSkeletalMeshPathOffset = default(StringOffset), bool IsUseSeqFace = false, EAbpAnimScheme AbpAnimScheme = EAbpAnimScheme.Default, Offset<ICollisionChannelConfig> CollisionChannelConfigOffset = default(Offset<ICollisionChannelConfig>), VectorOffset DefaultDecorationIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddDefaultDecorationIds(builder, DefaultDecorationIdsOffset);
		AddCollisionChannelConfig(builder, CollisionChannelConfigOffset);
		AddPerformanceFaceSkeletalMeshPath(builder, PerformanceFaceSkeletalMeshPathOffset);
		AddPerformanceTags(builder, PerformanceTagsOffset);
		AddTrackHeight(builder, TrackHeight);
		AddHalfHeight(builder, HalfHeight);
		AddModelType(builder, ModelTypeOffset);
		AddNullMask(builder, NullMask);
		AddAbpAnimScheme(builder, AbpAnimScheme);
		AddIsUseSeqFace(builder, IsUseSeqFace);
		AddAoiFadeOut(builder, AoiFadeOut);
		AddModelTypeType(builder, ModelType_type);
		AddDisabled(builder, Disabled);
		return EndIModelComponent(builder);
	}

	public static void StartIModelComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddModelTypeType(FlatBufferBuilder builder, TModelType modelTypeType)
	{
		builder.AddByte(1, (byte)modelTypeType, (byte)0);
	}

	public static void AddModelType(FlatBufferBuilder builder, int modelTypeOffset)
	{
		builder.AddOffset(2, modelTypeOffset, 0);
	}

	public static void AddHalfHeight(FlatBufferBuilder builder, int halfHeight)
	{
		builder.AddInt(3, halfHeight, 0);
	}

	public static void AddTrackHeight(FlatBufferBuilder builder, int trackHeight)
	{
		builder.AddInt(4, trackHeight, 0);
	}

	public static void AddPerformanceTags(FlatBufferBuilder builder, VectorOffset performanceTagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, performanceTagsOffset.Value, 0);
	}

	public static VectorOffset CreatePerformanceTagsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceTagsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPerformanceTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAoiFadeOut(FlatBufferBuilder builder, bool aoiFadeOut)
	{
		builder.AddBool(6, aoiFadeOut, false);
	}

	public static void AddPerformanceFaceSkeletalMeshPath(FlatBufferBuilder builder, StringOffset performanceFaceSkeletalMeshPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, performanceFaceSkeletalMeshPathOffset.Value, 0);
	}

	public static void AddIsUseSeqFace(FlatBufferBuilder builder, bool isUseSeqFace)
	{
		builder.AddBool(8, isUseSeqFace, false);
	}

	public static void AddAbpAnimScheme(FlatBufferBuilder builder, EAbpAnimScheme abpAnimScheme)
	{
		builder.AddByte(9, (byte)abpAnimScheme, (byte)0);
	}

	public static void AddCollisionChannelConfig(FlatBufferBuilder builder, Offset<ICollisionChannelConfig> collisionChannelConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, collisionChannelConfigOffset.Value, 0);
	}

	public static void AddDefaultDecorationIds(FlatBufferBuilder builder, VectorOffset defaultDecorationIdsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, defaultDecorationIdsOffset.Value, 0);
	}

	public static VectorOffset CreateDefaultDecorationIdsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultDecorationIdsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultDecorationIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultDecorationIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDefaultDecorationIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<IModelComponent> EndIModelComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModelComponent>(builder.EndTable());
	}

	public IModelComponentT UnPack()
	{
		IModelComponentT modelComponentT = new IModelComponentT();
		UnPackTo(modelComponentT);
		return modelComponentT;
	}

	public void UnPackTo(IModelComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ModelType = new TModelTypeUnion();
		_o.ModelType.Type = ModelTypeType;
		switch (ModelTypeType)
		{
		case TModelType.IAnimalModel:
			_o.ModelType.Value = (this.ModelType<IAnimalModel>().HasValue ? this.ModelType<IAnimalModel>().Value.UnPack() : null);
			break;
		case TModelType.ILevelPrefab:
			_o.ModelType.Value = (this.ModelType<ILevelPrefab>().HasValue ? this.ModelType<ILevelPrefab>().Value.UnPack() : null);
			break;
		case TModelType.IModelId:
			_o.ModelType.Value = (this.ModelType<IModelId>().HasValue ? this.ModelType<IModelId>().Value.UnPack() : null);
			break;
		case TModelType.INpcModel:
			_o.ModelType.Value = (this.ModelType<INpcModel>().HasValue ? this.ModelType<INpcModel>().Value.UnPack() : null);
			break;
		}
		_o.HalfHeight = HalfHeight;
		_o.TrackHeight = TrackHeight;
		_o.PerformanceTags = new List<int>();
		for (int i = 0; i < PerformanceTagsLength; i++)
		{
			_o.PerformanceTags.Add(PerformanceTags(i));
		}
		_o.AoiFadeOut = AoiFadeOut;
		_o.PerformanceFaceSkeletalMeshPath = PerformanceFaceSkeletalMeshPath;
		_o.IsUseSeqFace = IsUseSeqFace;
		_o.AbpAnimScheme = AbpAnimScheme;
		_o.CollisionChannelConfig = (CollisionChannelConfig.HasValue ? CollisionChannelConfig.Value.UnPack() : null);
		_o.DefaultDecorationIds = new List<string>();
		for (int j = 0; j < DefaultDecorationIdsLength; j++)
		{
			_o.DefaultDecorationIds.Add(DefaultDecorationIds(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IModelComponent> Pack(FlatBufferBuilder builder, IModelComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TModelType modelType_type = ((_o.ModelType != null) ? _o.ModelType.Type : TModelType.NONE);
		int modelTypeOffset = ((_o.ModelType != null) ? TModelTypeUnion.Pack(builder, _o.ModelType) : 0);
		VectorOffset performanceTagsOffset = default;
		if (_o.PerformanceTags != null)
		{
			int[] data = _o.PerformanceTags.ToArray();
			performanceTagsOffset = CreatePerformanceTagsVector(builder, data);
		}
		StringOffset performanceFaceSkeletalMeshPathOffset = ((_o.PerformanceFaceSkeletalMeshPath == null) ? default(StringOffset) : builder.CreateString(_o.PerformanceFaceSkeletalMeshPath));
		Offset<ICollisionChannelConfig> collisionChannelConfigOffset = ((_o.CollisionChannelConfig == null) ? default(Offset<ICollisionChannelConfig>) : ICollisionChannelConfig.Pack(builder, _o.CollisionChannelConfig));
		VectorOffset defaultDecorationIdsOffset = default;
		if (_o.DefaultDecorationIds != null)
		{
			StringOffset[] array = new StringOffset[_o.DefaultDecorationIds.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.DefaultDecorationIds[i]);
			}
			defaultDecorationIdsOffset = CreateDefaultDecorationIdsVector(builder, array);
		}
		return CreateIModelComponent(builder, _o.Disabled, modelType_type, modelTypeOffset, _o.HalfHeight, _o.TrackHeight, performanceTagsOffset, _o.AoiFadeOut, performanceFaceSkeletalMeshPathOffset, _o.IsUseSeqFace, _o.AbpAnimScheme, collisionChannelConfigOffset, defaultDecorationIdsOffset, _o.NullMask);
	}
}

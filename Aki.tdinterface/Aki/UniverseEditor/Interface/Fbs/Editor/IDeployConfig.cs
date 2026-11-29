using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IDeployConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsShowDeploySettings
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

	public bool IsEnableInputDeployFolder
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DefaultEntityDeployConfigByLevelIdLength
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

	public bool IsUseEntityDeployFolder
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DefaultActorDeployConfigByLevelIdLength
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

	public bool IsUseActorDeployFolder
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsUsePackId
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

	public int DefaultEntityPackIdByLevelIdLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PostProcessComponentsLength
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IDeployConfig GetRootAsIDeployConfig(ByteBuffer _bb)
	{
		return GetRootAsIDeployConfig(_bb, default);
	}

	public static IDeployConfig GetRootAsIDeployConfig(ByteBuffer _bb, IDeployConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDeployConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Record_Int_IEntityDeployConfig? DefaultEntityDeployConfigByLevelId(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_IEntityDeployConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_Int_IActorDeployConfig? DefaultActorDeployConfigByLevelId(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_IActorDeployConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_Int_Int? DefaultEntityPackIdByLevelId(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_Int).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IComponentFieldModification? PostProcessComponents(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(IComponentFieldModification).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDeployConfig> CreateIDeployConfig(FlatBufferBuilder builder, bool IsShowDeploySettings = false, bool IsEnableInputDeployFolder = false, VectorOffset DefaultEntityDeployConfigByLevelIdOffset = default(VectorOffset), bool IsUseEntityDeployFolder = false, VectorOffset DefaultActorDeployConfigByLevelIdOffset = default(VectorOffset), bool IsUseActorDeployFolder = false, bool IsUsePackId = false, VectorOffset DefaultEntityPackIdByLevelIdOffset = default(VectorOffset), VectorOffset PostProcessComponentsOffset = default(VectorOffset))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddPostProcessComponents(builder, PostProcessComponentsOffset);
		AddDefaultEntityPackIdByLevelId(builder, DefaultEntityPackIdByLevelIdOffset);
		AddDefaultActorDeployConfigByLevelId(builder, DefaultActorDeployConfigByLevelIdOffset);
		AddDefaultEntityDeployConfigByLevelId(builder, DefaultEntityDeployConfigByLevelIdOffset);
		AddIsUsePackId(builder, IsUsePackId);
		AddIsUseActorDeployFolder(builder, IsUseActorDeployFolder);
		AddIsUseEntityDeployFolder(builder, IsUseEntityDeployFolder);
		AddIsEnableInputDeployFolder(builder, IsEnableInputDeployFolder);
		AddIsShowDeploySettings(builder, IsShowDeploySettings);
		return EndIDeployConfig(builder);
	}

	public static void StartIDeployConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddIsShowDeploySettings(FlatBufferBuilder builder, bool isShowDeploySettings)
	{
		builder.AddBool(0, isShowDeploySettings, false);
	}

	public static void AddIsEnableInputDeployFolder(FlatBufferBuilder builder, bool isEnableInputDeployFolder)
	{
		builder.AddBool(1, isEnableInputDeployFolder, false);
	}

	public static void AddDefaultEntityDeployConfigByLevelId(FlatBufferBuilder builder, VectorOffset defaultEntityDeployConfigByLevelIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, defaultEntityDeployConfigByLevelIdOffset.Value, 0);
	}

	public static VectorOffset CreateDefaultEntityDeployConfigByLevelIdVector(FlatBufferBuilder builder, Offset<Record_Int_IEntityDeployConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultEntityDeployConfigByLevelIdVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_IEntityDeployConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_IEntityDeployConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultEntityDeployConfigByLevelIdVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_IEntityDeployConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_IEntityDeployConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultEntityDeployConfigByLevelIdVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_IEntityDeployConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDefaultEntityDeployConfigByLevelIdVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsUseEntityDeployFolder(FlatBufferBuilder builder, bool isUseEntityDeployFolder)
	{
		builder.AddBool(3, isUseEntityDeployFolder, false);
	}

	public static void AddDefaultActorDeployConfigByLevelId(FlatBufferBuilder builder, VectorOffset defaultActorDeployConfigByLevelIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, defaultActorDeployConfigByLevelIdOffset.Value, 0);
	}

	public static VectorOffset CreateDefaultActorDeployConfigByLevelIdVector(FlatBufferBuilder builder, Offset<Record_Int_IActorDeployConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultActorDeployConfigByLevelIdVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_IActorDeployConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_IActorDeployConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultActorDeployConfigByLevelIdVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_IActorDeployConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_IActorDeployConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultActorDeployConfigByLevelIdVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_IActorDeployConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDefaultActorDeployConfigByLevelIdVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsUseActorDeployFolder(FlatBufferBuilder builder, bool isUseActorDeployFolder)
	{
		builder.AddBool(5, isUseActorDeployFolder, false);
	}

	public static void AddIsUsePackId(FlatBufferBuilder builder, bool isUsePackId)
	{
		builder.AddBool(6, isUsePackId, false);
	}

	public static void AddDefaultEntityPackIdByLevelId(FlatBufferBuilder builder, VectorOffset defaultEntityPackIdByLevelIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, defaultEntityPackIdByLevelIdOffset.Value, 0);
	}

	public static VectorOffset CreateDefaultEntityPackIdByLevelIdVector(FlatBufferBuilder builder, Offset<Record_Int_Int>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultEntityPackIdByLevelIdVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_Int>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_Int>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultEntityPackIdByLevelIdVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_Int>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_Int>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultEntityPackIdByLevelIdVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_Int>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDefaultEntityPackIdByLevelIdVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPostProcessComponents(FlatBufferBuilder builder, VectorOffset postProcessComponentsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, postProcessComponentsOffset.Value, 0);
	}

	public static VectorOffset CreatePostProcessComponentsVector(FlatBufferBuilder builder, Offset<IComponentFieldModification>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePostProcessComponentsVectorBlock(FlatBufferBuilder builder, Offset<IComponentFieldModification>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IComponentFieldModification>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePostProcessComponentsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IComponentFieldModification>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IComponentFieldModification>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePostProcessComponentsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IComponentFieldModification>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPostProcessComponentsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IDeployConfig> EndIDeployConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDeployConfig>(builder.EndTable());
	}

	public IDeployConfigT UnPack()
	{
		IDeployConfigT deployConfigT = new IDeployConfigT();
		UnPackTo(deployConfigT);
		return deployConfigT;
	}

	public void UnPackTo(IDeployConfigT _o)
	{
		_o.IsShowDeploySettings = IsShowDeploySettings;
		_o.IsEnableInputDeployFolder = IsEnableInputDeployFolder;
		_o.DefaultEntityDeployConfigByLevelId = new List<Record_Int_IEntityDeployConfigT>();
		for (int i = 0; i < DefaultEntityDeployConfigByLevelIdLength; i++)
		{
			_o.DefaultEntityDeployConfigByLevelId.Add(DefaultEntityDeployConfigByLevelId(i).HasValue ? DefaultEntityDeployConfigByLevelId(i).Value.UnPack() : null);
		}
		_o.IsUseEntityDeployFolder = IsUseEntityDeployFolder;
		_o.DefaultActorDeployConfigByLevelId = new List<Record_Int_IActorDeployConfigT>();
		for (int j = 0; j < DefaultActorDeployConfigByLevelIdLength; j++)
		{
			_o.DefaultActorDeployConfigByLevelId.Add(DefaultActorDeployConfigByLevelId(j).HasValue ? DefaultActorDeployConfigByLevelId(j).Value.UnPack() : null);
		}
		_o.IsUseActorDeployFolder = IsUseActorDeployFolder;
		_o.IsUsePackId = IsUsePackId;
		_o.DefaultEntityPackIdByLevelId = new List<Record_Int_IntT>();
		for (int k = 0; k < DefaultEntityPackIdByLevelIdLength; k++)
		{
			_o.DefaultEntityPackIdByLevelId.Add(DefaultEntityPackIdByLevelId(k).HasValue ? DefaultEntityPackIdByLevelId(k).Value.UnPack() : null);
		}
		_o.PostProcessComponents = new List<IComponentFieldModificationT>();
		for (int l = 0; l < PostProcessComponentsLength; l++)
		{
			_o.PostProcessComponents.Add(PostProcessComponents(l).HasValue ? PostProcessComponents(l).Value.UnPack() : null);
		}
	}

	public static Offset<IDeployConfig> Pack(FlatBufferBuilder builder, IDeployConfigT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset defaultEntityDeployConfigByLevelIdOffset = default;
		if (_o.DefaultEntityDeployConfigByLevelId != null)
		{
			Offset<Record_Int_IEntityDeployConfig>[] array = new Offset<Record_Int_IEntityDeployConfig>[_o.DefaultEntityDeployConfigByLevelId.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Record_Int_IEntityDeployConfig.Pack(builder, _o.DefaultEntityDeployConfigByLevelId[i]);
			}
			defaultEntityDeployConfigByLevelIdOffset = CreateDefaultEntityDeployConfigByLevelIdVector(builder, array);
		}
		VectorOffset defaultActorDeployConfigByLevelIdOffset = default;
		if (_o.DefaultActorDeployConfigByLevelId != null)
		{
			Offset<Record_Int_IActorDeployConfig>[] array2 = new Offset<Record_Int_IActorDeployConfig>[_o.DefaultActorDeployConfigByLevelId.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = Record_Int_IActorDeployConfig.Pack(builder, _o.DefaultActorDeployConfigByLevelId[j]);
			}
			defaultActorDeployConfigByLevelIdOffset = CreateDefaultActorDeployConfigByLevelIdVector(builder, array2);
		}
		VectorOffset defaultEntityPackIdByLevelIdOffset = default;
		if (_o.DefaultEntityPackIdByLevelId != null)
		{
			Offset<Record_Int_Int>[] array3 = new Offset<Record_Int_Int>[_o.DefaultEntityPackIdByLevelId.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = Record_Int_Int.Pack(builder, _o.DefaultEntityPackIdByLevelId[k]);
			}
			defaultEntityPackIdByLevelIdOffset = CreateDefaultEntityPackIdByLevelIdVector(builder, array3);
		}
		VectorOffset postProcessComponentsOffset = default;
		if (_o.PostProcessComponents != null)
		{
			Offset<IComponentFieldModification>[] array4 = new Offset<IComponentFieldModification>[_o.PostProcessComponents.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IComponentFieldModification.Pack(builder, _o.PostProcessComponents[l]);
			}
			postProcessComponentsOffset = CreatePostProcessComponentsVector(builder, array4);
		}
		return CreateIDeployConfig(builder, _o.IsShowDeploySettings, _o.IsEnableInputDeployFolder, defaultEntityDeployConfigByLevelIdOffset, _o.IsUseEntityDeployFolder, defaultActorDeployConfigByLevelIdOffset, _o.IsUseActorDeployFolder, _o.IsUsePackId, defaultEntityPackIdByLevelIdOffset, postProcessComponentsOffset);
	}
}

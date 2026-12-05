using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITemplateMatrix : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnConfigType.TemplateMatrix;
			}
			return (ESpawnConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVector2? MatrixSize
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TemplateMatrixLength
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

	public IVectorInfo? EntityInterval
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsInitHide
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int GroupDestroyListenConfigsLength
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

	public int ChildEntityStateControlsLength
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

	public int OnNonGroupEntityDestroyLength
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

	public IChangeTemplateInstanceStateConfig? NonGroupDestroyChangeInstanceStateConfig
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IChangeTemplateInstanceStateConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static ITemplateMatrix GetRootAsITemplateMatrix(ByteBuffer _bb)
	{
		return GetRootAsITemplateMatrix(_bb, default);
	}

	public static ITemplateMatrix GetRootAsITemplateMatrix(ByteBuffer _bb, ITemplateMatrix obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITemplateMatrix __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITemplateMatrixRow? TemplateMatrix(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ITemplateMatrixRow).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IGroupDestroyListenConfig? GroupDestroyListenConfigs(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IGroupDestroyListenConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IChildEntityStateControl? ChildEntityStateControls(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IChildEntityStateControl).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? OnNonGroupEntityDestroy(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITemplateMatrix> CreateITemplateMatrix(FlatBufferBuilder builder, ESpawnConfigType Type = ESpawnConfigType.TemplateMatrix, Offset<IVector2> MatrixSizeOffset = default(Offset<IVector2>), VectorOffset TemplateMatrixOffset = default(VectorOffset), Offset<IVectorInfo> EntityIntervalOffset = default(Offset<IVectorInfo>), bool IsInitHide = false, VectorOffset GroupDestroyListenConfigsOffset = default(VectorOffset), VectorOffset ChildEntityStateControlsOffset = default(VectorOffset), VectorOffset OnNonGroupEntityDestroyOffset = default(VectorOffset), Offset<IChangeTemplateInstanceStateConfig> NonGroupDestroyChangeInstanceStateConfigOffset = default(Offset<IChangeTemplateInstanceStateConfig>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddNonGroupDestroyChangeInstanceStateConfig(builder, NonGroupDestroyChangeInstanceStateConfigOffset);
		AddOnNonGroupEntityDestroy(builder, OnNonGroupEntityDestroyOffset);
		AddChildEntityStateControls(builder, ChildEntityStateControlsOffset);
		AddGroupDestroyListenConfigs(builder, GroupDestroyListenConfigsOffset);
		AddEntityInterval(builder, EntityIntervalOffset);
		AddTemplateMatrix(builder, TemplateMatrixOffset);
		AddMatrixSize(builder, MatrixSizeOffset);
		AddNullMask(builder, NullMask);
		AddIsInitHide(builder, IsInitHide);
		AddType(builder, Type);
		return EndITemplateMatrix(builder);
	}

	public static void StartITemplateMatrix(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMatrixSize(FlatBufferBuilder builder, Offset<IVector2> matrixSizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, matrixSizeOffset.Value, 0);
	}

	public static void AddTemplateMatrix(FlatBufferBuilder builder, VectorOffset templateMatrixOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, templateMatrixOffset.Value, 0);
	}

	public static VectorOffset CreateTemplateMatrixVector(FlatBufferBuilder builder, Offset<ITemplateMatrixRow>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTemplateMatrixVectorBlock(FlatBufferBuilder builder, Offset<ITemplateMatrixRow>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITemplateMatrixRow>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTemplateMatrixVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITemplateMatrixRow>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITemplateMatrixRow>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTemplateMatrixVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITemplateMatrixRow>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTemplateMatrixVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEntityInterval(FlatBufferBuilder builder, Offset<IVectorInfo> entityIntervalOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, entityIntervalOffset.Value, 0);
	}

	public static void AddIsInitHide(FlatBufferBuilder builder, bool isInitHide)
	{
		builder.AddBool(4, isInitHide, false);
	}

	public static void AddGroupDestroyListenConfigs(FlatBufferBuilder builder, VectorOffset groupDestroyListenConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, groupDestroyListenConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateGroupDestroyListenConfigsVector(FlatBufferBuilder builder, Offset<IGroupDestroyListenConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupDestroyListenConfigsVectorBlock(FlatBufferBuilder builder, Offset<IGroupDestroyListenConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IGroupDestroyListenConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupDestroyListenConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IGroupDestroyListenConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IGroupDestroyListenConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupDestroyListenConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IGroupDestroyListenConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGroupDestroyListenConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddChildEntityStateControls(FlatBufferBuilder builder, VectorOffset childEntityStateControlsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, childEntityStateControlsOffset.Value, 0);
	}

	public static VectorOffset CreateChildEntityStateControlsVector(FlatBufferBuilder builder, Offset<IChildEntityStateControl>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateChildEntityStateControlsVectorBlock(FlatBufferBuilder builder, Offset<IChildEntityStateControl>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IChildEntityStateControl>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildEntityStateControlsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IChildEntityStateControl>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IChildEntityStateControl>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildEntityStateControlsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IChildEntityStateControl>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartChildEntityStateControlsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOnNonGroupEntityDestroy(FlatBufferBuilder builder, VectorOffset onNonGroupEntityDestroyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, onNonGroupEntityDestroyOffset.Value, 0);
	}

	public static VectorOffset CreateOnNonGroupEntityDestroyVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOnNonGroupEntityDestroyVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnNonGroupEntityDestroyVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnNonGroupEntityDestroyVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOnNonGroupEntityDestroyVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNonGroupDestroyChangeInstanceStateConfig(FlatBufferBuilder builder, Offset<IChangeTemplateInstanceStateConfig> nonGroupDestroyChangeInstanceStateConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, nonGroupDestroyChangeInstanceStateConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<ITemplateMatrix> EndITemplateMatrix(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITemplateMatrix>(builder.EndTable());
	}

	public ITemplateMatrixT UnPack()
	{
		ITemplateMatrixT templateMatrixT = new ITemplateMatrixT();
		UnPackTo(templateMatrixT);
		return templateMatrixT;
	}

	public void UnPackTo(ITemplateMatrixT _o)
	{
		_o.Type = Type;
		_o.MatrixSize = (MatrixSize.HasValue ? MatrixSize.Value.UnPack() : null);
		_o.TemplateMatrix = new List<ITemplateMatrixRowT>();
		for (int i = 0; i < TemplateMatrixLength; i++)
		{
			_o.TemplateMatrix.Add(TemplateMatrix(i).HasValue ? TemplateMatrix(i).Value.UnPack() : null);
		}
		_o.EntityInterval = (EntityInterval.HasValue ? EntityInterval.Value.UnPack() : null);
		_o.IsInitHide = IsInitHide;
		_o.GroupDestroyListenConfigs = new List<IGroupDestroyListenConfigT>();
		for (int j = 0; j < GroupDestroyListenConfigsLength; j++)
		{
			_o.GroupDestroyListenConfigs.Add(GroupDestroyListenConfigs(j).HasValue ? GroupDestroyListenConfigs(j).Value.UnPack() : null);
		}
		_o.ChildEntityStateControls = new List<IChildEntityStateControlT>();
		for (int k = 0; k < ChildEntityStateControlsLength; k++)
		{
			_o.ChildEntityStateControls.Add(ChildEntityStateControls(k).HasValue ? ChildEntityStateControls(k).Value.UnPack() : null);
		}
		_o.OnNonGroupEntityDestroy = new List<IActionInfoT>();
		for (int l = 0; l < OnNonGroupEntityDestroyLength; l++)
		{
			_o.OnNonGroupEntityDestroy.Add(OnNonGroupEntityDestroy(l).HasValue ? OnNonGroupEntityDestroy(l).Value.UnPack() : null);
		}
		_o.NonGroupDestroyChangeInstanceStateConfig = (NonGroupDestroyChangeInstanceStateConfig.HasValue ? NonGroupDestroyChangeInstanceStateConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITemplateMatrix> Pack(FlatBufferBuilder builder, ITemplateMatrixT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVector2> matrixSizeOffset = ((_o.MatrixSize == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.MatrixSize));
		VectorOffset templateMatrixOffset = default;
		if (_o.TemplateMatrix != null)
		{
			Offset<ITemplateMatrixRow>[] array = new Offset<ITemplateMatrixRow>[_o.TemplateMatrix.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITemplateMatrixRow.Pack(builder, _o.TemplateMatrix[i]);
			}
			templateMatrixOffset = CreateTemplateMatrixVector(builder, array);
		}
		Offset<IVectorInfo> entityIntervalOffset = ((_o.EntityInterval == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.EntityInterval));
		VectorOffset groupDestroyListenConfigsOffset = default;
		if (_o.GroupDestroyListenConfigs != null)
		{
			Offset<IGroupDestroyListenConfig>[] array2 = new Offset<IGroupDestroyListenConfig>[_o.GroupDestroyListenConfigs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IGroupDestroyListenConfig.Pack(builder, _o.GroupDestroyListenConfigs[j]);
			}
			groupDestroyListenConfigsOffset = CreateGroupDestroyListenConfigsVector(builder, array2);
		}
		VectorOffset childEntityStateControlsOffset = default;
		if (_o.ChildEntityStateControls != null)
		{
			Offset<IChildEntityStateControl>[] array3 = new Offset<IChildEntityStateControl>[_o.ChildEntityStateControls.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IChildEntityStateControl.Pack(builder, _o.ChildEntityStateControls[k]);
			}
			childEntityStateControlsOffset = CreateChildEntityStateControlsVector(builder, array3);
		}
		VectorOffset onNonGroupEntityDestroyOffset = default;
		if (_o.OnNonGroupEntityDestroy != null)
		{
			Offset<IActionInfo>[] array4 = new Offset<IActionInfo>[_o.OnNonGroupEntityDestroy.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IActionInfo.Pack(builder, _o.OnNonGroupEntityDestroy[l]);
			}
			onNonGroupEntityDestroyOffset = CreateOnNonGroupEntityDestroyVector(builder, array4);
		}
		Offset<IChangeTemplateInstanceStateConfig> nonGroupDestroyChangeInstanceStateConfigOffset = ((_o.NonGroupDestroyChangeInstanceStateConfig == null) ? default(Offset<IChangeTemplateInstanceStateConfig>) : IChangeTemplateInstanceStateConfig.Pack(builder, _o.NonGroupDestroyChangeInstanceStateConfig));
		return CreateITemplateMatrix(builder, _o.Type, matrixSizeOffset, templateMatrixOffset, entityIntervalOffset, _o.IsInitHide, groupDestroyListenConfigsOffset, childEntityStateControlsOffset, onNonGroupEntityDestroyOffset, nonGroupDestroyChangeInstanceStateConfigOffset, _o.NullMask);
	}
}

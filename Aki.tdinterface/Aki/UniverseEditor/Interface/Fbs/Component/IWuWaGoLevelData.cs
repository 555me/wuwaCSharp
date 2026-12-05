using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoLevelData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Key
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

	public int GridDatasLength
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

	public int RoleInfosLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWuWaGoLevelData GetRootAsIWuWaGoLevelData(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoLevelData(_bb, default);
	}

	public static IWuWaGoLevelData GetRootAsIWuWaGoLevelData(ByteBuffer _bb, IWuWaGoLevelData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoLevelData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public IWuWaGoGridData? GridDatas(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IWuWaGoGridData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IWuWaGoRoleInfo? RoleInfos(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IWuWaGoRoleInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IWuWaGoLevelData> CreateIWuWaGoLevelData(FlatBufferBuilder builder, StringOffset KeyOffset = default(StringOffset), VectorOffset GridDatasOffset = default(VectorOffset), VectorOffset RoleInfosOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRoleInfos(builder, RoleInfosOffset);
		AddGridDatas(builder, GridDatasOffset);
		AddKey(builder, KeyOffset);
		return EndIWuWaGoLevelData(builder);
	}

	public static void StartIWuWaGoLevelData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static void AddGridDatas(FlatBufferBuilder builder, VectorOffset gridDatasOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, gridDatasOffset.Value, 0);
	}

	public static VectorOffset CreateGridDatasVector(FlatBufferBuilder builder, Offset<IWuWaGoGridData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGridDatasVectorBlock(FlatBufferBuilder builder, Offset<IWuWaGoGridData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IWuWaGoGridData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridDatasVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IWuWaGoGridData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IWuWaGoGridData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridDatasVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IWuWaGoGridData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGridDatasVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRoleInfos(FlatBufferBuilder builder, VectorOffset roleInfosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, roleInfosOffset.Value, 0);
	}

	public static VectorOffset CreateRoleInfosVector(FlatBufferBuilder builder, Offset<IWuWaGoRoleInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleInfosVectorBlock(FlatBufferBuilder builder, Offset<IWuWaGoRoleInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IWuWaGoRoleInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleInfosVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IWuWaGoRoleInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IWuWaGoRoleInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleInfosVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IWuWaGoRoleInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRoleInfosVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IWuWaGoLevelData> EndIWuWaGoLevelData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoLevelData>(builder.EndTable());
	}

	public IWuWaGoLevelDataT UnPack()
	{
		IWuWaGoLevelDataT wuWaGoLevelDataT = new IWuWaGoLevelDataT();
		UnPackTo(wuWaGoLevelDataT);
		return wuWaGoLevelDataT;
	}

	public void UnPackTo(IWuWaGoLevelDataT _o)
	{
		_o.Key = Key;
		_o.GridDatas = new List<IWuWaGoGridDataT>();
		for (int i = 0; i < GridDatasLength; i++)
		{
			_o.GridDatas.Add(GridDatas(i).HasValue ? GridDatas(i).Value.UnPack() : null);
		}
		_o.RoleInfos = new List<IWuWaGoRoleInfoT>();
		for (int j = 0; j < RoleInfosLength; j++)
		{
			_o.RoleInfos.Add(RoleInfos(j).HasValue ? RoleInfos(j).Value.UnPack() : null);
		}
	}

	public static Offset<IWuWaGoLevelData> Pack(FlatBufferBuilder builder, IWuWaGoLevelDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		VectorOffset gridDatasOffset = default;
		if (_o.GridDatas != null)
		{
			Offset<IWuWaGoGridData>[] array = new Offset<IWuWaGoGridData>[_o.GridDatas.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IWuWaGoGridData.Pack(builder, _o.GridDatas[i]);
			}
			gridDatasOffset = CreateGridDatasVector(builder, array);
		}
		VectorOffset roleInfosOffset = default;
		if (_o.RoleInfos != null)
		{
			Offset<IWuWaGoRoleInfo>[] array2 = new Offset<IWuWaGoRoleInfo>[_o.RoleInfos.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IWuWaGoRoleInfo.Pack(builder, _o.RoleInfos[j]);
			}
			roleInfosOffset = CreateRoleInfosVector(builder, array2);
		}
		return CreateIWuWaGoLevelData(builder, keyOffset, gridDatasOffset, roleInfosOffset);
	}
}

using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ICustomScanDirectoryData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsEnable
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

	public bool IsEnableBaseDirs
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

	public int DisabledBaseDirsLength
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

	public int AppendDirsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsSwarmDirs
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomScanDirectoryData GetRootAsICustomScanDirectoryData(ByteBuffer _bb)
	{
		return GetRootAsICustomScanDirectoryData(_bb, default);
	}

	public static ICustomScanDirectoryData GetRootAsICustomScanDirectoryData(ByteBuffer _bb, ICustomScanDirectoryData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomScanDirectoryData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string DisabledBaseDirs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public IScanDirectory? AppendDirs(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IScanDirectory).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICustomScanDirectoryData> CreateICustomScanDirectoryData(FlatBufferBuilder builder, bool IsEnable = false, bool IsEnableBaseDirs = false, VectorOffset DisabledBaseDirsOffset = default(VectorOffset), VectorOffset AppendDirsOffset = default(VectorOffset), bool IsSwarmDirs = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddAppendDirs(builder, AppendDirsOffset);
		AddDisabledBaseDirs(builder, DisabledBaseDirsOffset);
		AddIsSwarmDirs(builder, IsSwarmDirs);
		AddIsEnableBaseDirs(builder, IsEnableBaseDirs);
		AddIsEnable(builder, IsEnable);
		return EndICustomScanDirectoryData(builder);
	}

	public static void StartICustomScanDirectoryData(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddIsEnable(FlatBufferBuilder builder, bool isEnable)
	{
		builder.AddBool(0, isEnable, false);
	}

	public static void AddIsEnableBaseDirs(FlatBufferBuilder builder, bool isEnableBaseDirs)
	{
		builder.AddBool(1, isEnableBaseDirs, false);
	}

	public static void AddDisabledBaseDirs(FlatBufferBuilder builder, VectorOffset disabledBaseDirsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, disabledBaseDirsOffset.Value, 0);
	}

	public static VectorOffset CreateDisabledBaseDirsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDisabledBaseDirsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisabledBaseDirsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisabledBaseDirsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDisabledBaseDirsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAppendDirs(FlatBufferBuilder builder, VectorOffset appendDirsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, appendDirsOffset.Value, 0);
	}

	public static VectorOffset CreateAppendDirsVector(FlatBufferBuilder builder, Offset<IScanDirectory>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendDirsVectorBlock(FlatBufferBuilder builder, Offset<IScanDirectory>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IScanDirectory>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendDirsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IScanDirectory>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IScanDirectory>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendDirsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IScanDirectory>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAppendDirsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsSwarmDirs(FlatBufferBuilder builder, bool isSwarmDirs)
	{
		builder.AddBool(4, isSwarmDirs, false);
	}

	public static Offset<ICustomScanDirectoryData> EndICustomScanDirectoryData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomScanDirectoryData>(builder.EndTable());
	}

	public ICustomScanDirectoryDataT UnPack()
	{
		ICustomScanDirectoryDataT customScanDirectoryDataT = new ICustomScanDirectoryDataT();
		UnPackTo(customScanDirectoryDataT);
		return customScanDirectoryDataT;
	}

	public void UnPackTo(ICustomScanDirectoryDataT _o)
	{
		_o.IsEnable = IsEnable;
		_o.IsEnableBaseDirs = IsEnableBaseDirs;
		_o.DisabledBaseDirs = new List<string>();
		for (int i = 0; i < DisabledBaseDirsLength; i++)
		{
			_o.DisabledBaseDirs.Add(DisabledBaseDirs(i));
		}
		_o.AppendDirs = new List<IScanDirectoryT>();
		for (int j = 0; j < AppendDirsLength; j++)
		{
			_o.AppendDirs.Add(AppendDirs(j).HasValue ? AppendDirs(j).Value.UnPack() : null);
		}
		_o.IsSwarmDirs = IsSwarmDirs;
	}

	public static Offset<ICustomScanDirectoryData> Pack(FlatBufferBuilder builder, ICustomScanDirectoryDataT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset disabledBaseDirsOffset = default;
		if (_o.DisabledBaseDirs != null)
		{
			StringOffset[] array = new StringOffset[_o.DisabledBaseDirs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.DisabledBaseDirs[i]);
			}
			disabledBaseDirsOffset = CreateDisabledBaseDirsVector(builder, array);
		}
		VectorOffset appendDirsOffset = default;
		if (_o.AppendDirs != null)
		{
			Offset<IScanDirectory>[] array2 = new Offset<IScanDirectory>[_o.AppendDirs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IScanDirectory.Pack(builder, _o.AppendDirs[j]);
			}
			appendDirsOffset = CreateAppendDirsVector(builder, array2);
		}
		return CreateICustomScanDirectoryData(builder, _o.IsEnable, _o.IsEnableBaseDirs, disabledBaseDirsOffset, appendDirsOffset, _o.IsSwarmDirs);
	}
}

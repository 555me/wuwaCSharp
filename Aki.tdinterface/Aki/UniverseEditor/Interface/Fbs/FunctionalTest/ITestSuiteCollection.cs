using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.FunctionalTest;

public struct ITestSuiteCollection : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Id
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

	public int LevelId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SuitesLength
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

	public static ITestSuiteCollection GetRootAsITestSuiteCollection(ByteBuffer _bb)
	{
		return GetRootAsITestSuiteCollection(_bb, default);
	}

	public static ITestSuiteCollection GetRootAsITestSuiteCollection(ByteBuffer _bb, ITestSuiteCollection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITestSuiteCollection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIdBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetIdArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public ITestSuite? Suites(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ITestSuite).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITestSuiteCollection> CreateITestSuiteCollection(FlatBufferBuilder builder, StringOffset IdOffset = default(StringOffset), int LevelId = 0, VectorOffset SuitesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSuites(builder, SuitesOffset);
		AddLevelId(builder, LevelId);
		AddId(builder, IdOffset);
		return EndITestSuiteCollection(builder);
	}

	public static void StartITestSuiteCollection(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, StringOffset idOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, idOffset.Value, 0);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(1, levelId, 0);
	}

	public static void AddSuites(FlatBufferBuilder builder, VectorOffset suitesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, suitesOffset.Value, 0);
	}

	public static VectorOffset CreateSuitesVector(FlatBufferBuilder builder, Offset<ITestSuite>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSuitesVectorBlock(FlatBufferBuilder builder, Offset<ITestSuite>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITestSuite>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSuitesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITestSuite>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITestSuite>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSuitesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITestSuite>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSuitesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ITestSuiteCollection> EndITestSuiteCollection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITestSuiteCollection>(builder.EndTable());
	}

	public ITestSuiteCollectionT UnPack()
	{
		ITestSuiteCollectionT testSuiteCollectionT = new ITestSuiteCollectionT();
		UnPackTo(testSuiteCollectionT);
		return testSuiteCollectionT;
	}

	public void UnPackTo(ITestSuiteCollectionT _o)
	{
		_o.Id = Id;
		_o.LevelId = LevelId;
		_o.Suites = new List<ITestSuiteT>();
		for (int i = 0; i < SuitesLength; i++)
		{
			_o.Suites.Add(Suites(i).HasValue ? Suites(i).Value.UnPack() : null);
		}
	}

	public static Offset<ITestSuiteCollection> Pack(FlatBufferBuilder builder, ITestSuiteCollectionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset idOffset = ((_o.Id == null) ? default(StringOffset) : builder.CreateString(_o.Id));
		VectorOffset suitesOffset = default;
		if (_o.Suites != null)
		{
			Offset<ITestSuite>[] array = new Offset<ITestSuite>[_o.Suites.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITestSuite.Pack(builder, _o.Suites[i]);
			}
			suitesOffset = CreateSuitesVector(builder, array);
		}
		return CreateITestSuiteCollection(builder, idOffset, _o.LevelId, suitesOffset);
	}
}

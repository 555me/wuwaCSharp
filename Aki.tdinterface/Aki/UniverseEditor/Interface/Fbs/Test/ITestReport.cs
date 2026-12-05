using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Test;

public struct ITestReport : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Name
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

	public int RunTime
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

	public string File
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

	public string Follower
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool PackageNeedPass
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

	public bool Resolving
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

	public string ErrorMsg
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SubReportsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static ITestReport GetRootAsITestReport(ByteBuffer _bb)
	{
		return GetRootAsITestReport(_bb, default);
	}

	public static ITestReport GetRootAsITestReport(ByteBuffer _bb, ITestReport obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITestReport __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetFileBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetFileArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetFollowerBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetFollowerArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetErrorMsgBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetErrorMsgArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public ITestReport? SubReports(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(ITestReport).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITestReport> CreateITestReport(FlatBufferBuilder builder, StringOffset NameOffset = default(StringOffset), int RunTime = 0, StringOffset FileOffset = default(StringOffset), StringOffset FollowerOffset = default(StringOffset), bool PackageNeedPass = false, bool Resolving = false, StringOffset ErrorMsgOffset = default(StringOffset), VectorOffset SubReportsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddSubReports(builder, SubReportsOffset);
		AddErrorMsg(builder, ErrorMsgOffset);
		AddFollower(builder, FollowerOffset);
		AddFile(builder, FileOffset);
		AddRunTime(builder, RunTime);
		AddName(builder, NameOffset);
		AddNullMask(builder, NullMask);
		AddResolving(builder, Resolving);
		AddPackageNeedPass(builder, PackageNeedPass);
		return EndITestReport(builder);
	}

	public static void StartITestReport(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, nameOffset.Value, 0);
	}

	public static void AddRunTime(FlatBufferBuilder builder, int runTime)
	{
		builder.AddInt(1, runTime, 0);
	}

	public static void AddFile(FlatBufferBuilder builder, StringOffset fileOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, fileOffset.Value, 0);
	}

	public static void AddFollower(FlatBufferBuilder builder, StringOffset followerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, followerOffset.Value, 0);
	}

	public static void AddPackageNeedPass(FlatBufferBuilder builder, bool packageNeedPass)
	{
		builder.AddBool(4, packageNeedPass, false);
	}

	public static void AddResolving(FlatBufferBuilder builder, bool resolving)
	{
		builder.AddBool(5, resolving, false);
	}

	public static void AddErrorMsg(FlatBufferBuilder builder, StringOffset errorMsgOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, errorMsgOffset.Value, 0);
	}

	public static void AddSubReports(FlatBufferBuilder builder, VectorOffset subReportsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, subReportsOffset.Value, 0);
	}

	public static VectorOffset CreateSubReportsVector(FlatBufferBuilder builder, Offset<ITestReport>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSubReportsVectorBlock(FlatBufferBuilder builder, Offset<ITestReport>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITestReport>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubReportsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITestReport>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITestReport>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubReportsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITestReport>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSubReportsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ITestReport> EndITestReport(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITestReport>(builder.EndTable());
	}

	public ITestReportT UnPack()
	{
		ITestReportT testReportT = new ITestReportT();
		UnPackTo(testReportT);
		return testReportT;
	}

	public void UnPackTo(ITestReportT _o)
	{
		_o.Name = Name;
		_o.RunTime = RunTime;
		_o.File = File;
		_o.Follower = Follower;
		_o.PackageNeedPass = PackageNeedPass;
		_o.Resolving = Resolving;
		_o.ErrorMsg = ErrorMsg;
		_o.SubReports = new List<ITestReportT>();
		for (int i = 0; i < SubReportsLength; i++)
		{
			_o.SubReports.Add(SubReports(i).HasValue ? SubReports(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ITestReport> Pack(FlatBufferBuilder builder, ITestReportT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		StringOffset fileOffset = ((_o.File == null) ? default(StringOffset) : builder.CreateString(_o.File));
		StringOffset followerOffset = ((_o.Follower == null) ? default(StringOffset) : builder.CreateString(_o.Follower));
		StringOffset errorMsgOffset = ((_o.ErrorMsg == null) ? default(StringOffset) : builder.CreateString(_o.ErrorMsg));
		VectorOffset subReportsOffset = default;
		if (_o.SubReports != null)
		{
			Offset<ITestReport>[] array = new Offset<ITestReport>[_o.SubReports.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Pack(builder, _o.SubReports[i]);
			}
			subReportsOffset = CreateSubReportsVector(builder, array);
		}
		return CreateITestReport(builder, nameOffset, _o.RunTime, fileOffset, followerOffset, _o.PackageNeedPass, _o.Resolving, errorMsgOffset, subReportsOffset, _o.NullMask);
	}
}

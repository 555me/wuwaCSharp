using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICircuitConnectLevelData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TCircuitConnectMode ModeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TCircuitConnectMode.NONE;
			}
			return (TCircuitConnectMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float RotationSpeed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ConnectTolerance
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int LinkageGroupsLength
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

	public int LayoutLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICircuitConnectLevelData GetRootAsICircuitConnectLevelData(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectLevelData(_bb, default);
	}

	public static ICircuitConnectLevelData GetRootAsICircuitConnectLevelData(ByteBuffer _bb, ICircuitConnectLevelData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectLevelData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Mode<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICircuitConnectThreeRings ModeAsICircuitConnectThreeRings()
	{
		return this.Mode<ICircuitConnectThreeRings>().Value;
	}

	public ICircuitConnectTwoRings ModeAsICircuitConnectTwoRings()
	{
		return this.Mode<ICircuitConnectTwoRings>().Value;
	}

	public ICircuitConnectLinkageGroup? LinkageGroups(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(ICircuitConnectLinkageGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ICircuitConnectLayout? Layout(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(ICircuitConnectLayout).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICircuitConnectLevelData> CreateICircuitConnectLevelData(FlatBufferBuilder builder, TCircuitConnectMode Mode_type = TCircuitConnectMode.NONE, int ModeOffset = 0, float RotationSpeed = 0f, float ConnectTolerance = 0f, VectorOffset LinkageGroupsOffset = default(VectorOffset), VectorOffset LayoutOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddLayout(builder, LayoutOffset);
		AddLinkageGroups(builder, LinkageGroupsOffset);
		AddConnectTolerance(builder, ConnectTolerance);
		AddRotationSpeed(builder, RotationSpeed);
		AddMode(builder, ModeOffset);
		AddModeType(builder, Mode_type);
		return EndICircuitConnectLevelData(builder);
	}

	public static void StartICircuitConnectLevelData(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddModeType(FlatBufferBuilder builder, TCircuitConnectMode modeType)
	{
		builder.AddByte(0, (byte)modeType, (byte)0);
	}

	public static void AddMode(FlatBufferBuilder builder, int modeOffset)
	{
		builder.AddOffset(1, modeOffset, 0);
	}

	public static void AddRotationSpeed(FlatBufferBuilder builder, float rotationSpeed)
	{
		builder.AddFloat(2, rotationSpeed, 0.0);
	}

	public static void AddConnectTolerance(FlatBufferBuilder builder, float connectTolerance)
	{
		builder.AddFloat(3, connectTolerance, 0.0);
	}

	public static void AddLinkageGroups(FlatBufferBuilder builder, VectorOffset linkageGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, linkageGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateLinkageGroupsVector(FlatBufferBuilder builder, Offset<ICircuitConnectLinkageGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLinkageGroupsVectorBlock(FlatBufferBuilder builder, Offset<ICircuitConnectLinkageGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICircuitConnectLinkageGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLinkageGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICircuitConnectLinkageGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICircuitConnectLinkageGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLinkageGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICircuitConnectLinkageGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLinkageGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLayout(FlatBufferBuilder builder, VectorOffset layoutOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, layoutOffset.Value, 0);
	}

	public static VectorOffset CreateLayoutVector(FlatBufferBuilder builder, Offset<ICircuitConnectLayout>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLayoutVectorBlock(FlatBufferBuilder builder, Offset<ICircuitConnectLayout>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICircuitConnectLayout>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLayoutVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICircuitConnectLayout>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICircuitConnectLayout>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLayoutVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICircuitConnectLayout>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLayoutVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICircuitConnectLevelData> EndICircuitConnectLevelData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnectLevelData>(builder.EndTable());
	}

	public ICircuitConnectLevelDataT UnPack()
	{
		ICircuitConnectLevelDataT circuitConnectLevelDataT = new ICircuitConnectLevelDataT();
		UnPackTo(circuitConnectLevelDataT);
		return circuitConnectLevelDataT;
	}

	public void UnPackTo(ICircuitConnectLevelDataT _o)
	{
		_o.Mode = new TCircuitConnectModeUnion();
		_o.Mode.Type = ModeType;
		switch (ModeType)
		{
		case TCircuitConnectMode.ICircuitConnectThreeRings:
			_o.Mode.Value = (this.Mode<ICircuitConnectThreeRings>().HasValue ? this.Mode<ICircuitConnectThreeRings>().Value.UnPack() : null);
			break;
		case TCircuitConnectMode.ICircuitConnectTwoRings:
			_o.Mode.Value = (this.Mode<ICircuitConnectTwoRings>().HasValue ? this.Mode<ICircuitConnectTwoRings>().Value.UnPack() : null);
			break;
		}
		_o.RotationSpeed = RotationSpeed;
		_o.ConnectTolerance = ConnectTolerance;
		_o.LinkageGroups = new List<ICircuitConnectLinkageGroupT>();
		for (int i = 0; i < LinkageGroupsLength; i++)
		{
			_o.LinkageGroups.Add(LinkageGroups(i).HasValue ? LinkageGroups(i).Value.UnPack() : null);
		}
		_o.Layout = new List<ICircuitConnectLayoutT>();
		for (int j = 0; j < LayoutLength; j++)
		{
			_o.Layout.Add(Layout(j).HasValue ? Layout(j).Value.UnPack() : null);
		}
	}

	public static Offset<ICircuitConnectLevelData> Pack(FlatBufferBuilder builder, ICircuitConnectLevelDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCircuitConnectMode mode_type = ((_o.Mode != null) ? _o.Mode.Type : TCircuitConnectMode.NONE);
		int modeOffset = ((_o.Mode != null) ? TCircuitConnectModeUnion.Pack(builder, _o.Mode) : 0);
		VectorOffset linkageGroupsOffset = default;
		if (_o.LinkageGroups != null)
		{
			Offset<ICircuitConnectLinkageGroup>[] array = new Offset<ICircuitConnectLinkageGroup>[_o.LinkageGroups.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICircuitConnectLinkageGroup.Pack(builder, _o.LinkageGroups[i]);
			}
			linkageGroupsOffset = CreateLinkageGroupsVector(builder, array);
		}
		VectorOffset layoutOffset = default;
		if (_o.Layout != null)
		{
			Offset<ICircuitConnectLayout>[] array2 = new Offset<ICircuitConnectLayout>[_o.Layout.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ICircuitConnectLayout.Pack(builder, _o.Layout[j]);
			}
			layoutOffset = CreateLayoutVector(builder, array2);
		}
		return CreateICircuitConnectLevelData(builder, mode_type, modeOffset, _o.RotationSpeed, _o.ConnectTolerance, linkageGroupsOffset, layoutOffset);
	}
}

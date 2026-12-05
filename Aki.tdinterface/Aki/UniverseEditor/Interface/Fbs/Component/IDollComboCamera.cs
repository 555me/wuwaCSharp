using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollComboCamera : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Fov
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int ComboCamerasLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDollComboCamera GetRootAsIDollComboCamera(ByteBuffer _bb)
	{
		return GetRootAsIDollComboCamera(_bb, default);
	}

	public static IDollComboCamera GetRootAsIDollComboCamera(ByteBuffer _bb, IDollComboCamera obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollComboCamera __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDollComboCameraConfig? ComboCameras(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IDollComboCameraConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDollComboCamera> CreateIDollComboCamera(FlatBufferBuilder builder, float Fov = 0f, VectorOffset ComboCamerasOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddComboCameras(builder, ComboCamerasOffset);
		AddFov(builder, Fov);
		return EndIDollComboCamera(builder);
	}

	public static void StartIDollComboCamera(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFov(FlatBufferBuilder builder, float fov)
	{
		builder.AddFloat(0, fov, 0.0);
	}

	public static void AddComboCameras(FlatBufferBuilder builder, VectorOffset comboCamerasOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, comboCamerasOffset.Value, 0);
	}

	public static VectorOffset CreateComboCamerasVector(FlatBufferBuilder builder, Offset<IDollComboCameraConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateComboCamerasVectorBlock(FlatBufferBuilder builder, Offset<IDollComboCameraConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDollComboCameraConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateComboCamerasVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDollComboCameraConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDollComboCameraConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateComboCamerasVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDollComboCameraConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartComboCamerasVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IDollComboCamera> EndIDollComboCamera(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollComboCamera>(builder.EndTable());
	}

	public IDollComboCameraT UnPack()
	{
		IDollComboCameraT dollComboCameraT = new IDollComboCameraT();
		UnPackTo(dollComboCameraT);
		return dollComboCameraT;
	}

	public void UnPackTo(IDollComboCameraT _o)
	{
		_o.Fov = Fov;
		_o.ComboCameras = new List<IDollComboCameraConfigT>();
		for (int i = 0; i < ComboCamerasLength; i++)
		{
			_o.ComboCameras.Add(ComboCameras(i).HasValue ? ComboCameras(i).Value.UnPack() : null);
		}
	}

	public static Offset<IDollComboCamera> Pack(FlatBufferBuilder builder, IDollComboCameraT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset comboCamerasOffset = default;
		if (_o.ComboCameras != null)
		{
			Offset<IDollComboCameraConfig>[] array = new Offset<IDollComboCameraConfig>[_o.ComboCameras.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDollComboCameraConfig.Pack(builder, _o.ComboCameras[i]);
			}
			comboCamerasOffset = CreateComboCamerasVector(builder, array);
		}
		return CreateIDollComboCamera(builder, _o.Fov, comboCamerasOffset);
	}
}

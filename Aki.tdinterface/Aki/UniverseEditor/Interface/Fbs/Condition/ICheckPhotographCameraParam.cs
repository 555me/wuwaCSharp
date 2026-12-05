using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPhotographCameraParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECommonMatchType CheckType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECommonMatchType.MatchAll;
			}
			return (ECommonMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CameraParamTypeLength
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

	public int CameraParamLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckPhotographCameraParam GetRootAsICheckPhotographCameraParam(ByteBuffer _bb)
	{
		return GetRootAsICheckPhotographCameraParam(_bb, default);
	}

	public static ICheckPhotographCameraParam GetRootAsICheckPhotographCameraParam(ByteBuffer _bb, ICheckPhotographCameraParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPhotographCameraParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TPhotographCameraCheckType CameraParamType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TPhotographCameraCheckType.NONE;
		}
		return (TPhotographCameraCheckType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TPhotographCameraCheckType> GetCameraParamTypeBytes()
	{
		return __p.__vector_as_span<TPhotographCameraCheckType>(8, 1);
	}

	public TPhotographCameraCheckType[] GetCameraParamTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TPhotographCameraCheckType[] array = new TPhotographCameraCheckType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TPhotographCameraCheckType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? CameraParam<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ICheckPhotographCameraParam> CreateICheckPhotographCameraParam(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECommonMatchType CheckType = ECommonMatchType.MatchAll, VectorOffset CameraParam_typeOffset = default(VectorOffset), VectorOffset CameraParamOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCameraParam(builder, CameraParamOffset);
		AddCameraParamType(builder, CameraParam_typeOffset);
		AddCheckType(builder, CheckType);
		AddType(builder, Type);
		return EndICheckPhotographCameraParam(builder);
	}

	public static void StartICheckPhotographCameraParam(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCheckType(FlatBufferBuilder builder, ECommonMatchType checkType)
	{
		builder.AddByte(1, (byte)checkType, (byte)0);
	}

	public static void AddCameraParamType(FlatBufferBuilder builder, VectorOffset cameraParamTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, cameraParamTypeOffset.Value, 0);
	}

	public static VectorOffset CreateCameraParamTypeVector(FlatBufferBuilder builder, TPhotographCameraCheckType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCameraParamTypeVectorBlock(FlatBufferBuilder builder, TPhotographCameraCheckType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TPhotographCameraCheckType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCameraParamTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TPhotographCameraCheckType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TPhotographCameraCheckType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCameraParamTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TPhotographCameraCheckType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCameraParamTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddCameraParam(FlatBufferBuilder builder, VectorOffset cameraParamOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, cameraParamOffset.Value, 0);
	}

	public static VectorOffset CreateCameraParamVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCameraParamVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCameraParamVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCameraParamVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCameraParamVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICheckPhotographCameraParam> EndICheckPhotographCameraParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPhotographCameraParam>(builder.EndTable());
	}

	public ICheckPhotographCameraParamT UnPack()
	{
		ICheckPhotographCameraParamT checkPhotographCameraParamT = new ICheckPhotographCameraParamT();
		UnPackTo(checkPhotographCameraParamT);
		return checkPhotographCameraParamT;
	}

	public void UnPackTo(ICheckPhotographCameraParamT _o)
	{
		_o.Type = Type;
		_o.CheckType = CheckType;
		_o.CameraParam = new List<TPhotographCameraCheckTypeUnion>();
		for (int i = 0; i < CameraParamLength; i++)
		{
			TPhotographCameraCheckTypeUnion tPhotographCameraCheckTypeUnion = new TPhotographCameraCheckTypeUnion();
			tPhotographCameraCheckTypeUnion.Type = CameraParamType(i);
			switch (CameraParamType(i))
			{
			case TPhotographCameraCheckType.IPhotographCameraCheckAspectRatioType:
				tPhotographCameraCheckTypeUnion.Value = (this.CameraParam<IPhotographCameraCheckAspectRatioType>(i).HasValue ? this.CameraParam<IPhotographCameraCheckAspectRatioType>(i).Value.UnPack() : null);
				break;
			case TPhotographCameraCheckType.IPhotographCameraCheckBlurIntensity:
				tPhotographCameraCheckTypeUnion.Value = (this.CameraParam<IPhotographCameraCheckBlurIntensity>(i).HasValue ? this.CameraParam<IPhotographCameraCheckBlurIntensity>(i).Value.UnPack() : null);
				break;
			case TPhotographCameraCheckType.IPhotographCameraCheckTemplate:
				tPhotographCameraCheckTypeUnion.Value = (this.CameraParam<IPhotographCameraCheckTemplate>(i).HasValue ? this.CameraParam<IPhotographCameraCheckTemplate>(i).Value.UnPack() : null);
				break;
			}
			_o.CameraParam.Add(tPhotographCameraCheckTypeUnion);
		}
	}

	public static Offset<ICheckPhotographCameraParam> Pack(FlatBufferBuilder builder, ICheckPhotographCameraParamT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset cameraParam_typeOffset = default;
		if (_o.CameraParam != null)
		{
			TPhotographCameraCheckType[] array = new TPhotographCameraCheckType[_o.CameraParam.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.CameraParam[i].Type;
			}
			cameraParam_typeOffset = CreateCameraParamTypeVector(builder, array);
		}
		VectorOffset cameraParamOffset = default;
		if (_o.CameraParam != null)
		{
			int[] array2 = new int[_o.CameraParam.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TPhotographCameraCheckTypeUnion.Pack(builder, _o.CameraParam[j]);
			}
			cameraParamOffset = CreateCameraParamVector(builder, array2);
		}
		return CreateICheckPhotographCameraParam(builder, _o.Type, _o.CheckType, cameraParam_typeOffset, cameraParamOffset);
	}
}

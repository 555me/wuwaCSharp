using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct IFlowTemplateData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TemplateId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Name
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ActorDataArrayLength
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

	public int CameraParamMapLength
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

	public static IFlowTemplateData GetRootAsIFlowTemplateData(ByteBuffer _bb)
	{
		return GetRootAsIFlowTemplateData(_bb, default);
	}

	public static IFlowTemplateData GetRootAsIFlowTemplateData(ByteBuffer _bb, IFlowTemplateData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowTemplateData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public IPosA? ActorDataArray(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IPosA).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ICameraParam? CameraParamMap(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(ICameraParam).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFlowTemplateData> CreateIFlowTemplateData(FlatBufferBuilder builder, int TemplateId = 0, StringOffset NameOffset = default(StringOffset), VectorOffset ActorDataArrayOffset = default(VectorOffset), VectorOffset CameraParamMapOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCameraParamMap(builder, CameraParamMapOffset);
		AddActorDataArray(builder, ActorDataArrayOffset);
		AddName(builder, NameOffset);
		AddTemplateId(builder, TemplateId);
		return EndIFlowTemplateData(builder);
	}

	public static void StartIFlowTemplateData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTemplateId(FlatBufferBuilder builder, int templateId)
	{
		builder.AddInt(0, templateId, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddActorDataArray(FlatBufferBuilder builder, VectorOffset actorDataArrayOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, actorDataArrayOffset.Value, 0);
	}

	public static VectorOffset CreateActorDataArrayVector(FlatBufferBuilder builder, Offset<IPosA>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorDataArrayVectorBlock(FlatBufferBuilder builder, Offset<IPosA>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPosA>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorDataArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPosA>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPosA>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorDataArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPosA>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorDataArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCameraParamMap(FlatBufferBuilder builder, VectorOffset cameraParamMapOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, cameraParamMapOffset.Value, 0);
	}

	public static VectorOffset CreateCameraParamMapVector(FlatBufferBuilder builder, Offset<ICameraParam>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCameraParamMapVectorBlock(FlatBufferBuilder builder, Offset<ICameraParam>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICameraParam>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCameraParamMapVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICameraParam>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICameraParam>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCameraParamMapVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICameraParam>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCameraParamMapVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IFlowTemplateData> EndIFlowTemplateData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowTemplateData>(builder.EndTable());
	}

	public IFlowTemplateDataT UnPack()
	{
		IFlowTemplateDataT flowTemplateDataT = new IFlowTemplateDataT();
		UnPackTo(flowTemplateDataT);
		return flowTemplateDataT;
	}

	public void UnPackTo(IFlowTemplateDataT _o)
	{
		_o.TemplateId = TemplateId;
		_o.Name = Name;
		_o.ActorDataArray = new List<IPosAT>();
		for (int i = 0; i < ActorDataArrayLength; i++)
		{
			_o.ActorDataArray.Add(ActorDataArray(i).HasValue ? ActorDataArray(i).Value.UnPack() : null);
		}
		_o.CameraParamMap = new List<ICameraParamT>();
		for (int j = 0; j < CameraParamMapLength; j++)
		{
			_o.CameraParamMap.Add(CameraParamMap(j).HasValue ? CameraParamMap(j).Value.UnPack() : null);
		}
	}

	public static Offset<IFlowTemplateData> Pack(FlatBufferBuilder builder, IFlowTemplateDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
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
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		VectorOffset actorDataArrayOffset = default;
		if (_o.ActorDataArray != null)
		{
			Offset<IPosA>[] array = new Offset<IPosA>[_o.ActorDataArray.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPosA.Pack(builder, _o.ActorDataArray[i]);
			}
			actorDataArrayOffset = CreateActorDataArrayVector(builder, array);
		}
		VectorOffset cameraParamMapOffset = default;
		if (_o.CameraParamMap != null)
		{
			Offset<ICameraParam>[] array2 = new Offset<ICameraParam>[_o.CameraParamMap.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ICameraParam.Pack(builder, _o.CameraParamMap[j]);
			}
			cameraParamMapOffset = CreateCameraParamMapVector(builder, array2);
		}
		return CreateIFlowTemplateData(builder, _o.TemplateId, nameOffset, actorDataArrayOffset, cameraParamMapOffset);
	}
}

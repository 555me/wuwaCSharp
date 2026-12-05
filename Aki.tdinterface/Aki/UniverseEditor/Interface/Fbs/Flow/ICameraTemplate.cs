using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct ICameraTemplate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int Amount
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool Enable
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

	public string Template
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string CameraType
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ICameraData? CameraData
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICameraTemplate GetRootAsICameraTemplate(ByteBuffer _bb)
	{
		return GetRootAsICameraTemplate(_bb, default);
	}

	public static ICameraTemplate GetRootAsICameraTemplate(ByteBuffer _bb, ICameraTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraTemplate __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetTemplateBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTemplateArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetCameraTypeBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetCameraTypeArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public IPosA? ActorDataArray(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IPosA).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICameraTemplate> CreateICameraTemplate(FlatBufferBuilder builder, int Id = 0, StringOffset NameOffset = default(StringOffset), int Amount = 0, bool Enable = false, StringOffset TemplateOffset = default(StringOffset), StringOffset CameraTypeOffset = default(StringOffset), VectorOffset ActorDataArrayOffset = default(VectorOffset), Offset<ICameraData> CameraDataOffset = default(Offset<ICameraData>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddCameraData(builder, CameraDataOffset);
		AddActorDataArray(builder, ActorDataArrayOffset);
		AddCameraType(builder, CameraTypeOffset);
		AddTemplate(builder, TemplateOffset);
		AddAmount(builder, Amount);
		AddName(builder, NameOffset);
		AddId(builder, Id);
		AddEnable(builder, Enable);
		return EndICameraTemplate(builder);
	}

	public static void StartICameraTemplate(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddAmount(FlatBufferBuilder builder, int amount)
	{
		builder.AddInt(2, amount, 0);
	}

	public static void AddEnable(FlatBufferBuilder builder, bool enable)
	{
		builder.AddBool(3, enable, false);
	}

	public static void AddTemplate(FlatBufferBuilder builder, StringOffset templateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, templateOffset.Value, 0);
	}

	public static void AddCameraType(FlatBufferBuilder builder, StringOffset cameraTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, cameraTypeOffset.Value, 0);
	}

	public static void AddActorDataArray(FlatBufferBuilder builder, VectorOffset actorDataArrayOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, actorDataArrayOffset.Value, 0);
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

	public static void AddCameraData(FlatBufferBuilder builder, Offset<ICameraData> cameraDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, cameraDataOffset.Value, 0);
	}

	public static Offset<ICameraTemplate> EndICameraTemplate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraTemplate>(builder.EndTable());
	}

	public ICameraTemplateT UnPack()
	{
		ICameraTemplateT cameraTemplateT = new ICameraTemplateT();
		UnPackTo(cameraTemplateT);
		return cameraTemplateT;
	}

	public void UnPackTo(ICameraTemplateT _o)
	{
		_o.Id = Id;
		_o.Name = Name;
		_o.Amount = Amount;
		_o.Enable = Enable;
		_o.Template = Template;
		_o.CameraType = CameraType;
		_o.ActorDataArray = new List<IPosAT>();
		for (int i = 0; i < ActorDataArrayLength; i++)
		{
			_o.ActorDataArray.Add(ActorDataArray(i).HasValue ? ActorDataArray(i).Value.UnPack() : null);
		}
		_o.CameraData = (CameraData.HasValue ? CameraData.Value.UnPack() : null);
	}

	public static Offset<ICameraTemplate> Pack(FlatBufferBuilder builder, ICameraTemplateT _o)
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
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		StringOffset templateOffset = ((_o.Template == null) ? default(StringOffset) : builder.CreateString(_o.Template));
		StringOffset cameraTypeOffset = ((_o.CameraType == null) ? default(StringOffset) : builder.CreateString(_o.CameraType));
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
		Offset<ICameraData> cameraDataOffset = ((_o.CameraData == null) ? default(Offset<ICameraData>) : ICameraData.Pack(builder, _o.CameraData));
		return CreateICameraTemplate(builder, _o.Id, nameOffset, _o.Amount, _o.Enable, templateOffset, cameraTypeOffset, actorDataArrayOffset, cameraDataOffset);
	}
}

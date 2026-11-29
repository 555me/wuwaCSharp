using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPhotoTargetComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public int RequiredPointsLength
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

	public TPhotoTargetCaptureUi TargetCapturePromptUiType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TPhotoTargetCaptureUi.NONE;
			}
			return (TPhotoTargetCaptureUi)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RayCastIgnoreEntitiesLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IPhotoTargetComponent GetRootAsIPhotoTargetComponent(ByteBuffer _bb)
	{
		return GetRootAsIPhotoTargetComponent(_bb, default);
	}

	public static IPhotoTargetComponent GetRootAsIPhotoTargetComponent(ByteBuffer _bb, IPhotoTargetComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotoTargetComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVectorInfo? RequiredPoints(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IVectorInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? TargetCapturePromptUi<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPhotoTargetCaptureUiCustomPoints TargetCapturePromptUiAsIPhotoTargetCaptureUiCustomPoints()
	{
		return this.TargetCapturePromptUi<IPhotoTargetCaptureUiCustomPoints>().Value;
	}

	public IPhotoTargetCaptureUiEachRequiredPoints TargetCapturePromptUiAsIPhotoTargetCaptureUiEachRequiredPoints()
	{
		return this.TargetCapturePromptUi<IPhotoTargetCaptureUiEachRequiredPoints>().Value;
	}

	public IPhotoTargetCaptureUiEntityZero TargetCapturePromptUiAsIPhotoTargetCaptureUiEntityZero()
	{
		return this.TargetCapturePromptUi<IPhotoTargetCaptureUiEntityZero>().Value;
	}

	public IPhotoTargetCaptureUiRequiredPointsCenter TargetCapturePromptUiAsIPhotoTargetCaptureUiRequiredPointsCenter()
	{
		return this.TargetCapturePromptUi<IPhotoTargetCaptureUiRequiredPointsCenter>().Value;
	}

	public int RayCastIgnoreEntities(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRayCastIgnoreEntitiesBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetRayCastIgnoreEntitiesArray()
	{
		return __p.__vector_as_array<int>(12);
	}

	public static Offset<IPhotoTargetComponent> CreateIPhotoTargetComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset RequiredPointsOffset = default(VectorOffset), TPhotoTargetCaptureUi TargetCapturePromptUi_type = TPhotoTargetCaptureUi.NONE, int TargetCapturePromptUiOffset = 0, VectorOffset RayCastIgnoreEntitiesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddRayCastIgnoreEntities(builder, RayCastIgnoreEntitiesOffset);
		AddTargetCapturePromptUi(builder, TargetCapturePromptUiOffset);
		AddRequiredPoints(builder, RequiredPointsOffset);
		AddNullMask(builder, NullMask);
		AddTargetCapturePromptUiType(builder, TargetCapturePromptUi_type);
		AddDisabled(builder, Disabled);
		return EndIPhotoTargetComponent(builder);
	}

	public static void StartIPhotoTargetComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRequiredPoints(FlatBufferBuilder builder, VectorOffset requiredPointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, requiredPointsOffset.Value, 0);
	}

	public static VectorOffset CreateRequiredPointsVector(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRequiredPointsVectorBlock(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRequiredPointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVectorInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRequiredPointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVectorInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRequiredPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTargetCapturePromptUiType(FlatBufferBuilder builder, TPhotoTargetCaptureUi targetCapturePromptUiType)
	{
		builder.AddByte(2, (byte)targetCapturePromptUiType, (byte)0);
	}

	public static void AddTargetCapturePromptUi(FlatBufferBuilder builder, int targetCapturePromptUiOffset)
	{
		builder.AddOffset(3, targetCapturePromptUiOffset, 0);
	}

	public static void AddRayCastIgnoreEntities(FlatBufferBuilder builder, VectorOffset rayCastIgnoreEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, rayCastIgnoreEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateRayCastIgnoreEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRayCastIgnoreEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRayCastIgnoreEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRayCastIgnoreEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRayCastIgnoreEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IPhotoTargetComponent> EndIPhotoTargetComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotoTargetComponent>(builder.EndTable());
	}

	public IPhotoTargetComponentT UnPack()
	{
		IPhotoTargetComponentT photoTargetComponentT = new IPhotoTargetComponentT();
		UnPackTo(photoTargetComponentT);
		return photoTargetComponentT;
	}

	public void UnPackTo(IPhotoTargetComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.RequiredPoints = new List<IVectorInfoT>();
		for (int i = 0; i < RequiredPointsLength; i++)
		{
			_o.RequiredPoints.Add(RequiredPoints(i).HasValue ? RequiredPoints(i).Value.UnPack() : null);
		}
		_o.TargetCapturePromptUi = new TPhotoTargetCaptureUiUnion();
		_o.TargetCapturePromptUi.Type = TargetCapturePromptUiType;
		switch (TargetCapturePromptUiType)
		{
		case TPhotoTargetCaptureUi.IPhotoTargetCaptureUiCustomPoints:
			_o.TargetCapturePromptUi.Value = (this.TargetCapturePromptUi<IPhotoTargetCaptureUiCustomPoints>().HasValue ? this.TargetCapturePromptUi<IPhotoTargetCaptureUiCustomPoints>().Value.UnPack() : null);
			break;
		case TPhotoTargetCaptureUi.IPhotoTargetCaptureUiEachRequiredPoints:
			_o.TargetCapturePromptUi.Value = (this.TargetCapturePromptUi<IPhotoTargetCaptureUiEachRequiredPoints>().HasValue ? this.TargetCapturePromptUi<IPhotoTargetCaptureUiEachRequiredPoints>().Value.UnPack() : null);
			break;
		case TPhotoTargetCaptureUi.IPhotoTargetCaptureUiEntityZero:
			_o.TargetCapturePromptUi.Value = (this.TargetCapturePromptUi<IPhotoTargetCaptureUiEntityZero>().HasValue ? this.TargetCapturePromptUi<IPhotoTargetCaptureUiEntityZero>().Value.UnPack() : null);
			break;
		case TPhotoTargetCaptureUi.IPhotoTargetCaptureUiRequiredPointsCenter:
			_o.TargetCapturePromptUi.Value = (this.TargetCapturePromptUi<IPhotoTargetCaptureUiRequiredPointsCenter>().HasValue ? this.TargetCapturePromptUi<IPhotoTargetCaptureUiRequiredPointsCenter>().Value.UnPack() : null);
			break;
		}
		_o.RayCastIgnoreEntities = new List<int>();
		for (int j = 0; j < RayCastIgnoreEntitiesLength; j++)
		{
			_o.RayCastIgnoreEntities.Add(RayCastIgnoreEntities(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPhotoTargetComponent> Pack(FlatBufferBuilder builder, IPhotoTargetComponentT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset requiredPointsOffset = default;
		if (_o.RequiredPoints != null)
		{
			Offset<IVectorInfo>[] array = new Offset<IVectorInfo>[_o.RequiredPoints.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVectorInfo.Pack(builder, _o.RequiredPoints[i]);
			}
			requiredPointsOffset = CreateRequiredPointsVector(builder, array);
		}
		TPhotoTargetCaptureUi targetCapturePromptUi_type = ((_o.TargetCapturePromptUi != null) ? _o.TargetCapturePromptUi.Type : TPhotoTargetCaptureUi.NONE);
		int targetCapturePromptUiOffset = ((_o.TargetCapturePromptUi != null) ? TPhotoTargetCaptureUiUnion.Pack(builder, _o.TargetCapturePromptUi) : 0);
		VectorOffset rayCastIgnoreEntitiesOffset = default;
		if (_o.RayCastIgnoreEntities != null)
		{
			int[] data = _o.RayCastIgnoreEntities.ToArray();
			rayCastIgnoreEntitiesOffset = CreateRayCastIgnoreEntitiesVector(builder, data);
		}
		return CreateIPhotoTargetComponent(builder, _o.Disabled, requiredPointsOffset, targetCapturePromptUi_type, targetCapturePromptUiOffset, rayCastIgnoreEntitiesOffset, _o.NullMask);
	}
}

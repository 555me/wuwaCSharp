using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct ILightPlateParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EParamsPreset Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EParamsPreset.Decal;
			}
			return (EParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float RayCastingDetectDis
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxDegreeAngle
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

	public float ReturnSpeedDegreePerSecond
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

	public float FollowSpeedDegreePerSecond
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MinActiveRadius
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxActiveRadius
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool EnableLightPlate
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int IgnoreEntitiesLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool DoNotNeedRayCasting
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool MultiPlateMode
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool LockCollisionMode
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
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

	public static ILightPlateParams GetRootAsILightPlateParams(ByteBuffer _bb)
	{
		return GetRootAsILightPlateParams(_bb, default);
	}

	public static ILightPlateParams GetRootAsILightPlateParams(ByteBuffer _bb, ILightPlateParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILightPlateParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int IgnoreEntities(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIgnoreEntitiesBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetIgnoreEntitiesArray()
	{
		return __p.__vector_as_array<int>(20);
	}

	public static Offset<ILightPlateParams> CreateILightPlateParams(FlatBufferBuilder builder, EParamsPreset Type = EParamsPreset.Decal, float RayCastingDetectDis = 0f, float MaxDegreeAngle = 0f, float ReturnSpeedDegreePerSecond = 0f, float FollowSpeedDegreePerSecond = 0f, float MinActiveRadius = 0f, float MaxActiveRadius = 0f, bool EnableLightPlate = false, VectorOffset IgnoreEntitiesOffset = default(VectorOffset), bool DoNotNeedRayCasting = false, bool MultiPlateMode = false, bool LockCollisionMode = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddIgnoreEntities(builder, IgnoreEntitiesOffset);
		AddMaxActiveRadius(builder, MaxActiveRadius);
		AddMinActiveRadius(builder, MinActiveRadius);
		AddFollowSpeedDegreePerSecond(builder, FollowSpeedDegreePerSecond);
		AddReturnSpeedDegreePerSecond(builder, ReturnSpeedDegreePerSecond);
		AddMaxDegreeAngle(builder, MaxDegreeAngle);
		AddRayCastingDetectDis(builder, RayCastingDetectDis);
		AddNullMask(builder, NullMask);
		AddLockCollisionMode(builder, LockCollisionMode);
		AddMultiPlateMode(builder, MultiPlateMode);
		AddDoNotNeedRayCasting(builder, DoNotNeedRayCasting);
		AddEnableLightPlate(builder, EnableLightPlate);
		AddType(builder, Type);
		return EndILightPlateParams(builder);
	}

	public static void StartILightPlateParams(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddType(FlatBufferBuilder builder, EParamsPreset type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRayCastingDetectDis(FlatBufferBuilder builder, float rayCastingDetectDis)
	{
		builder.AddFloat(1, rayCastingDetectDis, 0.0);
	}

	public static void AddMaxDegreeAngle(FlatBufferBuilder builder, float maxDegreeAngle)
	{
		builder.AddFloat(2, maxDegreeAngle, 0.0);
	}

	public static void AddReturnSpeedDegreePerSecond(FlatBufferBuilder builder, float returnSpeedDegreePerSecond)
	{
		builder.AddFloat(3, returnSpeedDegreePerSecond, 0.0);
	}

	public static void AddFollowSpeedDegreePerSecond(FlatBufferBuilder builder, float followSpeedDegreePerSecond)
	{
		builder.AddFloat(4, followSpeedDegreePerSecond, 0.0);
	}

	public static void AddMinActiveRadius(FlatBufferBuilder builder, float minActiveRadius)
	{
		builder.AddFloat(5, minActiveRadius, 0.0);
	}

	public static void AddMaxActiveRadius(FlatBufferBuilder builder, float maxActiveRadius)
	{
		builder.AddFloat(6, maxActiveRadius, 0.0);
	}

	public static void AddEnableLightPlate(FlatBufferBuilder builder, bool enableLightPlate)
	{
		builder.AddBool(7, enableLightPlate, false);
	}

	public static void AddIgnoreEntities(FlatBufferBuilder builder, VectorOffset ignoreEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, ignoreEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateIgnoreEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartIgnoreEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDoNotNeedRayCasting(FlatBufferBuilder builder, bool doNotNeedRayCasting)
	{
		builder.AddBool(9, doNotNeedRayCasting, false);
	}

	public static void AddMultiPlateMode(FlatBufferBuilder builder, bool multiPlateMode)
	{
		builder.AddBool(10, multiPlateMode, false);
	}

	public static void AddLockCollisionMode(FlatBufferBuilder builder, bool lockCollisionMode)
	{
		builder.AddBool(11, lockCollisionMode, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<ILightPlateParams> EndILightPlateParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILightPlateParams>(builder.EndTable());
	}

	public ILightPlateParamsT UnPack()
	{
		ILightPlateParamsT lightPlateParamsT = new ILightPlateParamsT();
		UnPackTo(lightPlateParamsT);
		return lightPlateParamsT;
	}

	public void UnPackTo(ILightPlateParamsT _o)
	{
		_o.Type = Type;
		_o.RayCastingDetectDis = RayCastingDetectDis;
		_o.MaxDegreeAngle = MaxDegreeAngle;
		_o.ReturnSpeedDegreePerSecond = ReturnSpeedDegreePerSecond;
		_o.FollowSpeedDegreePerSecond = FollowSpeedDegreePerSecond;
		_o.MinActiveRadius = MinActiveRadius;
		_o.MaxActiveRadius = MaxActiveRadius;
		_o.EnableLightPlate = EnableLightPlate;
		_o.IgnoreEntities = new List<int>();
		for (int i = 0; i < IgnoreEntitiesLength; i++)
		{
			_o.IgnoreEntities.Add(IgnoreEntities(i));
		}
		_o.DoNotNeedRayCasting = DoNotNeedRayCasting;
		_o.MultiPlateMode = MultiPlateMode;
		_o.LockCollisionMode = LockCollisionMode;
		_o.NullMask = NullMask;
	}

	public static Offset<ILightPlateParams> Pack(FlatBufferBuilder builder, ILightPlateParamsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset ignoreEntitiesOffset = default;
		if (_o.IgnoreEntities != null)
		{
			int[] data = _o.IgnoreEntities.ToArray();
			ignoreEntitiesOffset = CreateIgnoreEntitiesVector(builder, data);
		}
		return CreateILightPlateParams(builder, _o.Type, _o.RayCastingDetectDis, _o.MaxDegreeAngle, _o.ReturnSpeedDegreePerSecond, _o.FollowSpeedDegreePerSecond, _o.MinActiveRadius, _o.MaxActiveRadius, _o.EnableLightPlate, ignoreEntitiesOffset, _o.DoNotNeedRayCasting, _o.MultiPlateMode, _o.LockCollisionMode, _o.NullMask);
	}
}

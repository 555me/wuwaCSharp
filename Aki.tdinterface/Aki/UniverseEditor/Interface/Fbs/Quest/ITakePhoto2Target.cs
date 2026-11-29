using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2Target : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETakePhoto2TargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETakePhoto2TargetType.Entity;
			}
			return (ETakePhoto2TargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsOptionalTarget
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

	public ITakePhoto2TargetCameraDistanceCondition? TargetCameraDistanceCondition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TargetCameraDistanceCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ITakePhoto2Target GetRootAsITakePhoto2Target(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2Target(_bb, default);
	}

	public static ITakePhoto2Target GetRootAsITakePhoto2Target(ByteBuffer _bb, ITakePhoto2Target obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2Target __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITakePhoto2Target> CreateITakePhoto2Target(FlatBufferBuilder builder, ETakePhoto2TargetType Type = ETakePhoto2TargetType.Entity, bool IsOptionalTarget = false, Offset<ITakePhoto2TargetCameraDistanceCondition> TargetCameraDistanceConditionOffset = default(Offset<ITakePhoto2TargetCameraDistanceCondition>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTargetCameraDistanceCondition(builder, TargetCameraDistanceConditionOffset);
		AddNullMask(builder, NullMask);
		AddIsOptionalTarget(builder, IsOptionalTarget);
		AddType(builder, Type);
		return EndITakePhoto2Target(builder);
	}

	public static void StartITakePhoto2Target(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ETakePhoto2TargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsOptionalTarget(FlatBufferBuilder builder, bool isOptionalTarget)
	{
		builder.AddBool(1, isOptionalTarget, false);
	}

	public static void AddTargetCameraDistanceCondition(FlatBufferBuilder builder, Offset<ITakePhoto2TargetCameraDistanceCondition> targetCameraDistanceConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, targetCameraDistanceConditionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITakePhoto2Target> EndITakePhoto2Target(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2Target>(builder.EndTable());
	}

	public ITakePhoto2TargetT UnPack()
	{
		ITakePhoto2TargetT takePhoto2TargetT = new ITakePhoto2TargetT();
		UnPackTo(takePhoto2TargetT);
		return takePhoto2TargetT;
	}

	public void UnPackTo(ITakePhoto2TargetT _o)
	{
		_o.Type = Type;
		_o.IsOptionalTarget = IsOptionalTarget;
		_o.TargetCameraDistanceCondition = (TargetCameraDistanceCondition.HasValue ? TargetCameraDistanceCondition.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITakePhoto2Target> Pack(FlatBufferBuilder builder, ITakePhoto2TargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITakePhoto2TargetCameraDistanceCondition> targetCameraDistanceConditionOffset = ((_o.TargetCameraDistanceCondition == null) ? default(Offset<ITakePhoto2TargetCameraDistanceCondition>) : ITakePhoto2TargetCameraDistanceCondition.Pack(builder, _o.TargetCameraDistanceCondition));
		return CreateITakePhoto2Target(builder, _o.Type, _o.IsOptionalTarget, targetCameraDistanceConditionOffset, _o.NullMask);
	}
}

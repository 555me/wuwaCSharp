using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDangoCultivationProgress : IFlatbufferObject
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

	public ICountDangoOverTargetLevel? CheckType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICountDangoOverTargetLevel).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckDangoCultivationProgress GetRootAsICheckDangoCultivationProgress(ByteBuffer _bb)
	{
		return GetRootAsICheckDangoCultivationProgress(_bb, default);
	}

	public static ICheckDangoCultivationProgress GetRootAsICheckDangoCultivationProgress(ByteBuffer _bb, ICheckDangoCultivationProgress obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDangoCultivationProgress __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDangoCultivationProgress> CreateICheckDangoCultivationProgress(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<ICountDangoOverTargetLevel> CheckTypeOffset = default(Offset<ICountDangoOverTargetLevel>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCheckType(builder, CheckTypeOffset);
		AddType(builder, Type);
		return EndICheckDangoCultivationProgress(builder);
	}

	public static void StartICheckDangoCultivationProgress(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCheckType(FlatBufferBuilder builder, Offset<ICountDangoOverTargetLevel> checkTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, checkTypeOffset.Value, 0);
	}

	public static Offset<ICheckDangoCultivationProgress> EndICheckDangoCultivationProgress(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDangoCultivationProgress>(builder.EndTable());
	}

	public ICheckDangoCultivationProgressT UnPack()
	{
		ICheckDangoCultivationProgressT checkDangoCultivationProgressT = new ICheckDangoCultivationProgressT();
		UnPackTo(checkDangoCultivationProgressT);
		return checkDangoCultivationProgressT;
	}

	public void UnPackTo(ICheckDangoCultivationProgressT _o)
	{
		_o.Type = Type;
		_o.CheckType = (CheckType.HasValue ? CheckType.Value.UnPack() : null);
	}

	public static Offset<ICheckDangoCultivationProgress> Pack(FlatBufferBuilder builder, ICheckDangoCultivationProgressT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICountDangoOverTargetLevel> checkTypeOffset = ((_o.CheckType == null) ? default(Offset<ICountDangoOverTargetLevel>) : ICountDangoOverTargetLevel.Pack(builder, _o.CheckType));
		return CreateICheckDangoCultivationProgress(builder, _o.Type, checkTypeOffset);
	}
}

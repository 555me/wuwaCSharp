using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDangoCultivationProgressType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckDangoCultivationProgressType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckDangoCultivationProgressType.CountDangoOverTargetLevel;
			}
			return (ECheckDangoCultivationProgressType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckDangoCultivationProgressType GetRootAsICheckDangoCultivationProgressType(ByteBuffer _bb)
	{
		return GetRootAsICheckDangoCultivationProgressType(_bb, default);
	}

	public static ICheckDangoCultivationProgressType GetRootAsICheckDangoCultivationProgressType(ByteBuffer _bb, ICheckDangoCultivationProgressType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDangoCultivationProgressType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDangoCultivationProgressType> CreateICheckDangoCultivationProgressType(FlatBufferBuilder builder, ECheckDangoCultivationProgressType Type = ECheckDangoCultivationProgressType.CountDangoOverTargetLevel)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckDangoCultivationProgressType(builder);
	}

	public static void StartICheckDangoCultivationProgressType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckDangoCultivationProgressType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckDangoCultivationProgressType> EndICheckDangoCultivationProgressType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDangoCultivationProgressType>(builder.EndTable());
	}

	public ICheckDangoCultivationProgressTypeT UnPack()
	{
		ICheckDangoCultivationProgressTypeT checkDangoCultivationProgressTypeT = new ICheckDangoCultivationProgressTypeT();
		UnPackTo(checkDangoCultivationProgressTypeT);
		return checkDangoCultivationProgressTypeT;
	}

	public void UnPackTo(ICheckDangoCultivationProgressTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckDangoCultivationProgressType> Pack(FlatBufferBuilder builder, ICheckDangoCultivationProgressTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDangoCultivationProgressType(builder, _o.Type);
	}
}

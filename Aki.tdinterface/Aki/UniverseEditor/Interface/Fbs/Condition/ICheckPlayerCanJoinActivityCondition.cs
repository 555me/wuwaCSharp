using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerCanJoinActivityCondition : IFlatbufferObject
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

	public ICheckPlayerCanJoinRogue? Config
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckPlayerCanJoinRogue).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckPlayerCanJoinActivityCondition GetRootAsICheckPlayerCanJoinActivityCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerCanJoinActivityCondition(_bb, default);
	}

	public static ICheckPlayerCanJoinActivityCondition GetRootAsICheckPlayerCanJoinActivityCondition(ByteBuffer _bb, ICheckPlayerCanJoinActivityCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerCanJoinActivityCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPlayerCanJoinActivityCondition> CreateICheckPlayerCanJoinActivityCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<ICheckPlayerCanJoinRogue> ConfigOffset = default(Offset<ICheckPlayerCanJoinRogue>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddType(builder, Type);
		return EndICheckPlayerCanJoinActivityCondition(builder);
	}

	public static void StartICheckPlayerCanJoinActivityCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, Offset<ICheckPlayerCanJoinRogue> configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configOffset.Value, 0);
	}

	public static Offset<ICheckPlayerCanJoinActivityCondition> EndICheckPlayerCanJoinActivityCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerCanJoinActivityCondition>(builder.EndTable());
	}

	public ICheckPlayerCanJoinActivityConditionT UnPack()
	{
		ICheckPlayerCanJoinActivityConditionT checkPlayerCanJoinActivityConditionT = new ICheckPlayerCanJoinActivityConditionT();
		UnPackTo(checkPlayerCanJoinActivityConditionT);
		return checkPlayerCanJoinActivityConditionT;
	}

	public void UnPackTo(ICheckPlayerCanJoinActivityConditionT _o)
	{
		_o.Type = Type;
		_o.Config = (Config.HasValue ? Config.Value.UnPack() : null);
	}

	public static Offset<ICheckPlayerCanJoinActivityCondition> Pack(FlatBufferBuilder builder, ICheckPlayerCanJoinActivityConditionT _o)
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
		Offset<ICheckPlayerCanJoinRogue> configOffset = ((_o.Config == null) ? default(Offset<ICheckPlayerCanJoinRogue>) : ICheckPlayerCanJoinRogue.Pack(builder, _o.Config));
		return CreateICheckPlayerCanJoinActivityCondition(builder, _o.Type, configOffset);
	}
}

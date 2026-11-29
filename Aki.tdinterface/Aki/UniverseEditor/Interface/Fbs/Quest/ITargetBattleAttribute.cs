using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITargetBattleAttribute : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetBattleAttribute Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetBattleAttribute.Player;
			}
			return (ETargetBattleAttribute)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITargetBattleAttribute GetRootAsITargetBattleAttribute(ByteBuffer _bb)
	{
		return GetRootAsITargetBattleAttribute(_bb, default);
	}

	public static ITargetBattleAttribute GetRootAsITargetBattleAttribute(ByteBuffer _bb, ITargetBattleAttribute obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetBattleAttribute __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITargetBattleAttribute> CreateITargetBattleAttribute(FlatBufferBuilder builder, ETargetBattleAttribute Type = ETargetBattleAttribute.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITargetBattleAttribute(builder);
	}

	public static void StartITargetBattleAttribute(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetBattleAttribute type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITargetBattleAttribute> EndITargetBattleAttribute(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITargetBattleAttribute>(builder.EndTable());
	}

	public ITargetBattleAttributeT UnPack()
	{
		ITargetBattleAttributeT targetBattleAttributeT = new ITargetBattleAttributeT();
		UnPackTo(targetBattleAttributeT);
		return targetBattleAttributeT;
	}

	public void UnPackTo(ITargetBattleAttributeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITargetBattleAttribute> Pack(FlatBufferBuilder builder, ITargetBattleAttributeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITargetBattleAttribute(builder, _o.Type);
	}
}

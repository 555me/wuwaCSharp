using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWorldLevelBonusType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWorldLevelBonus Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWorldLevelBonus.WorldLevelTable;
			}
			return (EWorldLevelBonus)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWorldLevelBonusType GetRootAsIWorldLevelBonusType(ByteBuffer _bb)
	{
		return GetRootAsIWorldLevelBonusType(_bb, default);
	}

	public static IWorldLevelBonusType GetRootAsIWorldLevelBonusType(ByteBuffer _bb, IWorldLevelBonusType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWorldLevelBonusType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWorldLevelBonusType> CreateIWorldLevelBonusType(FlatBufferBuilder builder, EWorldLevelBonus Type = EWorldLevelBonus.WorldLevelTable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWorldLevelBonusType(builder);
	}

	public static void StartIWorldLevelBonusType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWorldLevelBonus type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWorldLevelBonusType> EndIWorldLevelBonusType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWorldLevelBonusType>(builder.EndTable());
	}

	public IWorldLevelBonusTypeT UnPack()
	{
		IWorldLevelBonusTypeT worldLevelBonusTypeT = new IWorldLevelBonusTypeT();
		UnPackTo(worldLevelBonusTypeT);
		return worldLevelBonusTypeT;
	}

	public void UnPackTo(IWorldLevelBonusTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWorldLevelBonusType> Pack(FlatBufferBuilder builder, IWorldLevelBonusTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWorldLevelBonusType(builder, _o.Type);
	}
}

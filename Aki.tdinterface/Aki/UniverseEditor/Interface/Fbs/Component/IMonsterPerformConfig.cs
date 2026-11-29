using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterPerformConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IMonsterShowOnDeathEffect? ShowOnDeath
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IMonsterShowOnDeathEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterPerformConfig GetRootAsIMonsterPerformConfig(ByteBuffer _bb)
	{
		return GetRootAsIMonsterPerformConfig(_bb, default);
	}

	public static IMonsterPerformConfig GetRootAsIMonsterPerformConfig(ByteBuffer _bb, IMonsterPerformConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterPerformConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterPerformConfig> CreateIMonsterPerformConfig(FlatBufferBuilder builder, Offset<IMonsterShowOnDeathEffect> ShowOnDeathOffset = default(Offset<IMonsterShowOnDeathEffect>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddShowOnDeath(builder, ShowOnDeathOffset);
		return EndIMonsterPerformConfig(builder);
	}

	public static void StartIMonsterPerformConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddShowOnDeath(FlatBufferBuilder builder, Offset<IMonsterShowOnDeathEffect> showOnDeathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, showOnDeathOffset.Value, 0);
	}

	public static Offset<IMonsterPerformConfig> EndIMonsterPerformConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterPerformConfig>(builder.EndTable());
	}

	public IMonsterPerformConfigT UnPack()
	{
		IMonsterPerformConfigT monsterPerformConfigT = new IMonsterPerformConfigT();
		UnPackTo(monsterPerformConfigT);
		return monsterPerformConfigT;
	}

	public void UnPackTo(IMonsterPerformConfigT _o)
	{
		_o.ShowOnDeath = (ShowOnDeath.HasValue ? ShowOnDeath.Value.UnPack() : null);
	}

	public static Offset<IMonsterPerformConfig> Pack(FlatBufferBuilder builder, IMonsterPerformConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMonsterShowOnDeathEffect> showOnDeathOffset = ((_o.ShowOnDeath == null) ? default(Offset<IMonsterShowOnDeathEffect>) : IMonsterShowOnDeathEffect.Pack(builder, _o.ShowOnDeath));
		return CreateIMonsterPerformConfig(builder, showOnDeathOffset);
	}
}

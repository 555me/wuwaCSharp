using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISunSpiritPlayerBattleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISunSpiritPlayerBattleConfig GetRootAsISunSpiritPlayerBattleConfig(ByteBuffer _bb)
	{
		return GetRootAsISunSpiritPlayerBattleConfig(_bb, default);
	}

	public static ISunSpiritPlayerBattleConfig GetRootAsISunSpiritPlayerBattleConfig(ByteBuffer _bb, ISunSpiritPlayerBattleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISunSpiritPlayerBattleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartISunSpiritPlayerBattleConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ISunSpiritPlayerBattleConfig> EndISunSpiritPlayerBattleConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISunSpiritPlayerBattleConfig>(builder.EndTable());
	}

	public ISunSpiritPlayerBattleConfigT UnPack()
	{
		ISunSpiritPlayerBattleConfigT sunSpiritPlayerBattleConfigT = new ISunSpiritPlayerBattleConfigT();
		UnPackTo(sunSpiritPlayerBattleConfigT);
		return sunSpiritPlayerBattleConfigT;
	}

	public void UnPackTo(ISunSpiritPlayerBattleConfigT _o)
	{
	}

	public static Offset<ISunSpiritPlayerBattleConfig> Pack(FlatBufferBuilder builder, ISunSpiritPlayerBattleConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartISunSpiritPlayerBattleConfig(builder);
		return EndISunSpiritPlayerBattleConfig(builder);
	}
}

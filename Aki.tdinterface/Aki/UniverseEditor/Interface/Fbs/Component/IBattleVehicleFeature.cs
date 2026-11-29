using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBattleVehicleFeature : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleFeatureFlag Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleFeatureFlag.None;
			}
			return (EVehicleFeatureFlag)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBattleVehicleFeature GetRootAsIBattleVehicleFeature(ByteBuffer _bb)
	{
		return GetRootAsIBattleVehicleFeature(_bb, default);
	}

	public static IBattleVehicleFeature GetRootAsIBattleVehicleFeature(ByteBuffer _bb, IBattleVehicleFeature obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBattleVehicleFeature __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBattleVehicleFeature> CreateIBattleVehicleFeature(FlatBufferBuilder builder, EVehicleFeatureFlag Type = EVehicleFeatureFlag.None)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBattleVehicleFeature(builder);
	}

	public static void StartIBattleVehicleFeature(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleFeatureFlag type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBattleVehicleFeature> EndIBattleVehicleFeature(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBattleVehicleFeature>(builder.EndTable());
	}

	public IBattleVehicleFeatureT UnPack()
	{
		IBattleVehicleFeatureT battleVehicleFeatureT = new IBattleVehicleFeatureT();
		UnPackTo(battleVehicleFeatureT);
		return battleVehicleFeatureT;
	}

	public void UnPackTo(IBattleVehicleFeatureT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBattleVehicleFeature> Pack(FlatBufferBuilder builder, IBattleVehicleFeatureT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBattleVehicleFeature(builder, _o.Type);
	}
}

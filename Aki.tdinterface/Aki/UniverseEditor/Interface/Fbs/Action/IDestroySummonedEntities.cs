using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDestroySummonedEntities : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDestroySummonedVehicle? DestroyEntitiesConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDestroySummonedVehicle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDestroySummonedEntities GetRootAsIDestroySummonedEntities(ByteBuffer _bb)
	{
		return GetRootAsIDestroySummonedEntities(_bb, default);
	}

	public static IDestroySummonedEntities GetRootAsIDestroySummonedEntities(ByteBuffer _bb, IDestroySummonedEntities obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestroySummonedEntities __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDestroySummonedEntities> CreateIDestroySummonedEntities(FlatBufferBuilder builder, Offset<IDestroySummonedVehicle> DestroyEntitiesConfigOffset = default(Offset<IDestroySummonedVehicle>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddDestroyEntitiesConfig(builder, DestroyEntitiesConfigOffset);
		return EndIDestroySummonedEntities(builder);
	}

	public static void StartIDestroySummonedEntities(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddDestroyEntitiesConfig(FlatBufferBuilder builder, Offset<IDestroySummonedVehicle> destroyEntitiesConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, destroyEntitiesConfigOffset.Value, 0);
	}

	public static Offset<IDestroySummonedEntities> EndIDestroySummonedEntities(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDestroySummonedEntities>(builder.EndTable());
	}

	public IDestroySummonedEntitiesT UnPack()
	{
		IDestroySummonedEntitiesT destroySummonedEntitiesT = new IDestroySummonedEntitiesT();
		UnPackTo(destroySummonedEntitiesT);
		return destroySummonedEntitiesT;
	}

	public void UnPackTo(IDestroySummonedEntitiesT _o)
	{
		_o.DestroyEntitiesConfig = (DestroyEntitiesConfig.HasValue ? DestroyEntitiesConfig.Value.UnPack() : null);
	}

	public static Offset<IDestroySummonedEntities> Pack(FlatBufferBuilder builder, IDestroySummonedEntitiesT _o)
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
		Offset<IDestroySummonedVehicle> destroyEntitiesConfigOffset = ((_o.DestroyEntitiesConfig == null) ? default(Offset<IDestroySummonedVehicle>) : IDestroySummonedVehicle.Pack(builder, _o.DestroyEntitiesConfig));
		return CreateIDestroySummonedEntities(builder, destroyEntitiesConfigOffset);
	}
}

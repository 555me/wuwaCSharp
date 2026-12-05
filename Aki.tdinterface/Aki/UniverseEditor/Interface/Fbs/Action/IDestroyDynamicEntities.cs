using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDestroyDynamicEntities : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDestroyVisionDisplay? DestroyEntitiesConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDestroyVisionDisplay).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDestroyDynamicEntities GetRootAsIDestroyDynamicEntities(ByteBuffer _bb)
	{
		return GetRootAsIDestroyDynamicEntities(_bb, default);
	}

	public static IDestroyDynamicEntities GetRootAsIDestroyDynamicEntities(ByteBuffer _bb, IDestroyDynamicEntities obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestroyDynamicEntities __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDestroyDynamicEntities> CreateIDestroyDynamicEntities(FlatBufferBuilder builder, Offset<IDestroyVisionDisplay> DestroyEntitiesConfigOffset = default(Offset<IDestroyVisionDisplay>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddDestroyEntitiesConfig(builder, DestroyEntitiesConfigOffset);
		return EndIDestroyDynamicEntities(builder);
	}

	public static void StartIDestroyDynamicEntities(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddDestroyEntitiesConfig(FlatBufferBuilder builder, Offset<IDestroyVisionDisplay> destroyEntitiesConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, destroyEntitiesConfigOffset.Value, 0);
	}

	public static Offset<IDestroyDynamicEntities> EndIDestroyDynamicEntities(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDestroyDynamicEntities>(builder.EndTable());
	}

	public IDestroyDynamicEntitiesT UnPack()
	{
		IDestroyDynamicEntitiesT destroyDynamicEntitiesT = new IDestroyDynamicEntitiesT();
		UnPackTo(destroyDynamicEntitiesT);
		return destroyDynamicEntitiesT;
	}

	public void UnPackTo(IDestroyDynamicEntitiesT _o)
	{
		_o.DestroyEntitiesConfig = (DestroyEntitiesConfig.HasValue ? DestroyEntitiesConfig.Value.UnPack() : null);
	}

	public static Offset<IDestroyDynamicEntities> Pack(FlatBufferBuilder builder, IDestroyDynamicEntitiesT _o)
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
		Offset<IDestroyVisionDisplay> destroyEntitiesConfigOffset = ((_o.DestroyEntitiesConfig == null) ? default(Offset<IDestroyVisionDisplay>) : IDestroyVisionDisplay.Pack(builder, _o.DestroyEntitiesConfig));
		return CreateIDestroyDynamicEntities(builder, destroyEntitiesConfigOffset);
	}
}

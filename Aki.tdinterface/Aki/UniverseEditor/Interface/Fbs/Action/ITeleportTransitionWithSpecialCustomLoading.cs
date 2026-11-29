using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithSpecialCustomLoading : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IHonamiStoryCustomLoading? LoadingType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IHonamiStoryCustomLoading).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeleportTransitionWithSpecialCustomLoading GetRootAsITeleportTransitionWithSpecialCustomLoading(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithSpecialCustomLoading(_bb, default);
	}

	public static ITeleportTransitionWithSpecialCustomLoading GetRootAsITeleportTransitionWithSpecialCustomLoading(ByteBuffer _bb, ITeleportTransitionWithSpecialCustomLoading obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithSpecialCustomLoading __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportTransitionWithSpecialCustomLoading> CreateITeleportTransitionWithSpecialCustomLoading(FlatBufferBuilder builder, ETeleportTransitionType Type = ETeleportTransitionType.PlayMp4, Offset<IHonamiStoryCustomLoading> LoadingTypeOffset = default(Offset<IHonamiStoryCustomLoading>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLoadingType(builder, LoadingTypeOffset);
		AddType(builder, Type);
		return EndITeleportTransitionWithSpecialCustomLoading(builder);
	}

	public static void StartITeleportTransitionWithSpecialCustomLoading(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLoadingType(FlatBufferBuilder builder, Offset<IHonamiStoryCustomLoading> loadingTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, loadingTypeOffset.Value, 0);
	}

	public static Offset<ITeleportTransitionWithSpecialCustomLoading> EndITeleportTransitionWithSpecialCustomLoading(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportTransitionWithSpecialCustomLoading>(builder.EndTable());
	}

	public ITeleportTransitionWithSpecialCustomLoadingT UnPack()
	{
		ITeleportTransitionWithSpecialCustomLoadingT teleportTransitionWithSpecialCustomLoadingT = new ITeleportTransitionWithSpecialCustomLoadingT();
		UnPackTo(teleportTransitionWithSpecialCustomLoadingT);
		return teleportTransitionWithSpecialCustomLoadingT;
	}

	public void UnPackTo(ITeleportTransitionWithSpecialCustomLoadingT _o)
	{
		_o.Type = Type;
		_o.LoadingType = (LoadingType.HasValue ? LoadingType.Value.UnPack() : null);
	}

	public static Offset<ITeleportTransitionWithSpecialCustomLoading> Pack(FlatBufferBuilder builder, ITeleportTransitionWithSpecialCustomLoadingT _o)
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
		Offset<IHonamiStoryCustomLoading> loadingTypeOffset = ((_o.LoadingType == null) ? default(Offset<IHonamiStoryCustomLoading>) : IHonamiStoryCustomLoading.Pack(builder, _o.LoadingType));
		return CreateITeleportTransitionWithSpecialCustomLoading(builder, _o.Type, loadingTypeOffset);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomScreenLoading : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECustomScreenType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECustomScreenType.Spine;
			}
			return (ECustomScreenType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICustomScreenLoadingCyberpunk? LoadingType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICustomScreenLoadingCyberpunk).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomScreenLoading GetRootAsICustomScreenLoading(ByteBuffer _bb)
	{
		return GetRootAsICustomScreenLoading(_bb, default);
	}

	public static ICustomScreenLoading GetRootAsICustomScreenLoading(ByteBuffer _bb, ICustomScreenLoading obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomScreenLoading __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICustomScreenLoading> CreateICustomScreenLoading(FlatBufferBuilder builder, ECustomScreenType Type = ECustomScreenType.Spine, Offset<ICustomScreenLoadingCyberpunk> LoadingTypeOffset = default(Offset<ICustomScreenLoadingCyberpunk>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLoadingType(builder, LoadingTypeOffset);
		AddType(builder, Type);
		return EndICustomScreenLoading(builder);
	}

	public static void StartICustomScreenLoading(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECustomScreenType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLoadingType(FlatBufferBuilder builder, Offset<ICustomScreenLoadingCyberpunk> loadingTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, loadingTypeOffset.Value, 0);
	}

	public static Offset<ICustomScreenLoading> EndICustomScreenLoading(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomScreenLoading>(builder.EndTable());
	}

	public ICustomScreenLoadingT UnPack()
	{
		ICustomScreenLoadingT customScreenLoadingT = new ICustomScreenLoadingT();
		UnPackTo(customScreenLoadingT);
		return customScreenLoadingT;
	}

	public void UnPackTo(ICustomScreenLoadingT _o)
	{
		_o.Type = Type;
		_o.LoadingType = (LoadingType.HasValue ? LoadingType.Value.UnPack() : null);
	}

	public static Offset<ICustomScreenLoading> Pack(FlatBufferBuilder builder, ICustomScreenLoadingT _o)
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
		Offset<ICustomScreenLoadingCyberpunk> loadingTypeOffset = ((_o.LoadingType == null) ? default(Offset<ICustomScreenLoadingCyberpunk>) : ICustomScreenLoadingCyberpunk.Pack(builder, _o.LoadingType));
		return CreateICustomScreenLoading(builder, _o.Type, loadingTypeOffset);
	}
}

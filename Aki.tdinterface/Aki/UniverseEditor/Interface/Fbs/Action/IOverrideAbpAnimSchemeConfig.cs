using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOverrideAbpAnimSchemeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EAbpAnimScheme AnimScheme
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAbpAnimScheme.Default;
			}
			return (EAbpAnimScheme)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOverrideAbpAnimSchemeConfig GetRootAsIOverrideAbpAnimSchemeConfig(ByteBuffer _bb)
	{
		return GetRootAsIOverrideAbpAnimSchemeConfig(_bb, default);
	}

	public static IOverrideAbpAnimSchemeConfig GetRootAsIOverrideAbpAnimSchemeConfig(ByteBuffer _bb, IOverrideAbpAnimSchemeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOverrideAbpAnimSchemeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOverrideAbpAnimSchemeConfig> CreateIOverrideAbpAnimSchemeConfig(FlatBufferBuilder builder, int EntityId = 0, EAbpAnimScheme AnimScheme = EAbpAnimScheme.Default)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityId(builder, EntityId);
		AddAnimScheme(builder, AnimScheme);
		return EndIOverrideAbpAnimSchemeConfig(builder);
	}

	public static void StartIOverrideAbpAnimSchemeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddAnimScheme(FlatBufferBuilder builder, EAbpAnimScheme animScheme)
	{
		builder.AddByte(1, (byte)animScheme, (byte)0);
	}

	public static Offset<IOverrideAbpAnimSchemeConfig> EndIOverrideAbpAnimSchemeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOverrideAbpAnimSchemeConfig>(builder.EndTable());
	}

	public IOverrideAbpAnimSchemeConfigT UnPack()
	{
		IOverrideAbpAnimSchemeConfigT overrideAbpAnimSchemeConfigT = new IOverrideAbpAnimSchemeConfigT();
		UnPackTo(overrideAbpAnimSchemeConfigT);
		return overrideAbpAnimSchemeConfigT;
	}

	public void UnPackTo(IOverrideAbpAnimSchemeConfigT _o)
	{
		_o.EntityId = EntityId;
		_o.AnimScheme = AnimScheme;
	}

	public static Offset<IOverrideAbpAnimSchemeConfig> Pack(FlatBufferBuilder builder, IOverrideAbpAnimSchemeConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOverrideAbpAnimSchemeConfig(builder, _o.EntityId, _o.AnimScheme);
	}
}

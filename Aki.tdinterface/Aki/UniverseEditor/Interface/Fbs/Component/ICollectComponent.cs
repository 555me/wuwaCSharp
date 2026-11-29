using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICollectComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsDisableOneClickCollection
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICollectComponent GetRootAsICollectComponent(ByteBuffer _bb)
	{
		return GetRootAsICollectComponent(_bb, default);
	}

	public static ICollectComponent GetRootAsICollectComponent(ByteBuffer _bb, ICollectComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICollectComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICollectComponent> CreateICollectComponent(FlatBufferBuilder builder, bool Disabled = false, bool IsDisableOneClickCollection = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddIsDisableOneClickCollection(builder, IsDisableOneClickCollection);
		AddDisabled(builder, Disabled);
		return EndICollectComponent(builder);
	}

	public static void StartICollectComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddIsDisableOneClickCollection(FlatBufferBuilder builder, bool isDisableOneClickCollection)
	{
		builder.AddBool(1, isDisableOneClickCollection, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ICollectComponent> EndICollectComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICollectComponent>(builder.EndTable());
	}

	public ICollectComponentT UnPack()
	{
		ICollectComponentT collectComponentT = new ICollectComponentT();
		UnPackTo(collectComponentT);
		return collectComponentT;
	}

	public void UnPackTo(ICollectComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.IsDisableOneClickCollection = IsDisableOneClickCollection;
		_o.NullMask = NullMask;
	}

	public static Offset<ICollectComponent> Pack(FlatBufferBuilder builder, ICollectComponentT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICollectComponent(builder, _o.Disabled, _o.IsDisableOneClickCollection, _o.NullMask);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityBundleChildInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsDisable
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

	public int ChildId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityBundleChildInfo GetRootAsIEntityBundleChildInfo(ByteBuffer _bb)
	{
		return GetRootAsIEntityBundleChildInfo(_bb, default);
	}

	public static IEntityBundleChildInfo GetRootAsIEntityBundleChildInfo(ByteBuffer _bb, IEntityBundleChildInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityBundleChildInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityBundleChildInfo> CreateIEntityBundleChildInfo(FlatBufferBuilder builder, bool IsDisable = false, int ChildId = 0, int EntityId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityId(builder, EntityId);
		AddChildId(builder, ChildId);
		AddIsDisable(builder, IsDisable);
		return EndIEntityBundleChildInfo(builder);
	}

	public static void StartIEntityBundleChildInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddIsDisable(FlatBufferBuilder builder, bool isDisable)
	{
		builder.AddBool(0, isDisable, false);
	}

	public static void AddChildId(FlatBufferBuilder builder, int childId)
	{
		builder.AddInt(1, childId, 0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(2, entityId, 0);
	}

	public static Offset<IEntityBundleChildInfo> EndIEntityBundleChildInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityBundleChildInfo>(builder.EndTable());
	}

	public IEntityBundleChildInfoT UnPack()
	{
		IEntityBundleChildInfoT entityBundleChildInfoT = new IEntityBundleChildInfoT();
		UnPackTo(entityBundleChildInfoT);
		return entityBundleChildInfoT;
	}

	public void UnPackTo(IEntityBundleChildInfoT _o)
	{
		_o.IsDisable = IsDisable;
		_o.ChildId = ChildId;
		_o.EntityId = EntityId;
	}

	public static Offset<IEntityBundleChildInfo> Pack(FlatBufferBuilder builder, IEntityBundleChildInfoT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEntityBundleChildInfo(builder, _o.IsDisable, _o.ChildId, _o.EntityId);
	}
}

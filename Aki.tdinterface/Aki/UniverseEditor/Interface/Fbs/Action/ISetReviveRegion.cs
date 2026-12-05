using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetReviveRegion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetReviveType SetReviveType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetReviveType.Add;
			}
			return (ESetReviveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ReviveId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetReviveRegion GetRootAsISetReviveRegion(ByteBuffer _bb)
	{
		return GetRootAsISetReviveRegion(_bb, default);
	}

	public static ISetReviveRegion GetRootAsISetReviveRegion(ByteBuffer _bb, ISetReviveRegion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetReviveRegion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetReviveRegion> CreateISetReviveRegion(FlatBufferBuilder builder, ESetReviveType SetReviveType = ESetReviveType.Add, int ReviveId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddReviveId(builder, ReviveId);
		AddSetReviveType(builder, SetReviveType);
		return EndISetReviveRegion(builder);
	}

	public static void StartISetReviveRegion(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSetReviveType(FlatBufferBuilder builder, ESetReviveType setReviveType)
	{
		builder.AddByte(0, (byte)setReviveType, (byte)0);
	}

	public static void AddReviveId(FlatBufferBuilder builder, int reviveId)
	{
		builder.AddInt(1, reviveId, 0);
	}

	public static Offset<ISetReviveRegion> EndISetReviveRegion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetReviveRegion>(builder.EndTable());
	}

	public ISetReviveRegionT UnPack()
	{
		ISetReviveRegionT setReviveRegionT = new ISetReviveRegionT();
		UnPackTo(setReviveRegionT);
		return setReviveRegionT;
	}

	public void UnPackTo(ISetReviveRegionT _o)
	{
		_o.SetReviveType = SetReviveType;
		_o.ReviveId = ReviveId;
	}

	public static Offset<ISetReviveRegion> Pack(FlatBufferBuilder builder, ISetReviveRegionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetReviveRegion(builder, _o.SetReviveType, _o.ReviveId);
	}
}

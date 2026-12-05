using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHeadStyleNormal : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHeadStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHeadStyle.Normal;
			}
			return (EHeadStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int WhoId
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

	public static IHeadStyleNormal GetRootAsIHeadStyleNormal(ByteBuffer _bb)
	{
		return GetRootAsIHeadStyleNormal(_bb, default);
	}

	public static IHeadStyleNormal GetRootAsIHeadStyleNormal(ByteBuffer _bb, IHeadStyleNormal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHeadStyleNormal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHeadStyleNormal> CreateIHeadStyleNormal(FlatBufferBuilder builder, EHeadStyle Type = EHeadStyle.Normal, int WhoId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWhoId(builder, WhoId);
		AddType(builder, Type);
		return EndIHeadStyleNormal(builder);
	}

	public static void StartIHeadStyleNormal(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EHeadStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddWhoId(FlatBufferBuilder builder, int whoId)
	{
		builder.AddInt(1, whoId, 0);
	}

	public static Offset<IHeadStyleNormal> EndIHeadStyleNormal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHeadStyleNormal>(builder.EndTable());
	}

	public IHeadStyleNormalT UnPack()
	{
		IHeadStyleNormalT headStyleNormalT = new IHeadStyleNormalT();
		UnPackTo(headStyleNormalT);
		return headStyleNormalT;
	}

	public void UnPackTo(IHeadStyleNormalT _o)
	{
		_o.Type = Type;
		_o.WhoId = WhoId;
	}

	public static Offset<IHeadStyleNormal> Pack(FlatBufferBuilder builder, IHeadStyleNormalT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHeadStyleNormal(builder, _o.Type, _o.WhoId);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICenterTextShowType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECenterTextShowAnim Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECenterTextShowAnim.ShowAll;
			}
			return (ECenterTextShowAnim)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICenterTextShowType GetRootAsICenterTextShowType(ByteBuffer _bb)
	{
		return GetRootAsICenterTextShowType(_bb, default);
	}

	public static ICenterTextShowType GetRootAsICenterTextShowType(ByteBuffer _bb, ICenterTextShowType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICenterTextShowType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICenterTextShowType> CreateICenterTextShowType(FlatBufferBuilder builder, ECenterTextShowAnim Type = ECenterTextShowAnim.ShowAll)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICenterTextShowType(builder);
	}

	public static void StartICenterTextShowType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECenterTextShowAnim type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICenterTextShowType> EndICenterTextShowType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICenterTextShowType>(builder.EndTable());
	}

	public ICenterTextShowTypeT UnPack()
	{
		ICenterTextShowTypeT centerTextShowTypeT = new ICenterTextShowTypeT();
		UnPackTo(centerTextShowTypeT);
		return centerTextShowTypeT;
	}

	public void UnPackTo(ICenterTextShowTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICenterTextShowType> Pack(FlatBufferBuilder builder, ICenterTextShowTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICenterTextShowType(builder, _o.Type);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IICenterTextShowAll : IFlatbufferObject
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

	public static IICenterTextShowAll GetRootAsIICenterTextShowAll(ByteBuffer _bb)
	{
		return GetRootAsIICenterTextShowAll(_bb, default);
	}

	public static IICenterTextShowAll GetRootAsIICenterTextShowAll(ByteBuffer _bb, IICenterTextShowAll obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IICenterTextShowAll __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IICenterTextShowAll> CreateIICenterTextShowAll(FlatBufferBuilder builder, ECenterTextShowAnim Type = ECenterTextShowAnim.ShowAll)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIICenterTextShowAll(builder);
	}

	public static void StartIICenterTextShowAll(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECenterTextShowAnim type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IICenterTextShowAll> EndIICenterTextShowAll(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IICenterTextShowAll>(builder.EndTable());
	}

	public IICenterTextShowAllT UnPack()
	{
		IICenterTextShowAllT iICenterTextShowAllT = new IICenterTextShowAllT();
		UnPackTo(iICenterTextShowAllT);
		return iICenterTextShowAllT;
	}

	public void UnPackTo(IICenterTextShowAllT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IICenterTextShowAll> Pack(FlatBufferBuilder builder, IICenterTextShowAllT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIICenterTextShowAll(builder, _o.Type);
	}
}

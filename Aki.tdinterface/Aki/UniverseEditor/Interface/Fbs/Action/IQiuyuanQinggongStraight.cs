using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IQiuyuanQinggongStraight : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQiuyuanQinggongStraight GetRootAsIQiuyuanQinggongStraight(ByteBuffer _bb)
	{
		return GetRootAsIQiuyuanQinggongStraight(_bb, default);
	}

	public static IQiuyuanQinggongStraight GetRootAsIQiuyuanQinggongStraight(ByteBuffer _bb, IQiuyuanQinggongStraight obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQiuyuanQinggongStraight __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQiuyuanQinggongStraight> CreateIQiuyuanQinggongStraight(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIQiuyuanQinggongStraight(builder);
	}

	public static void StartIQiuyuanQinggongStraight(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IQiuyuanQinggongStraight> EndIQiuyuanQinggongStraight(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQiuyuanQinggongStraight>(builder.EndTable());
	}

	public IQiuyuanQinggongStraightT UnPack()
	{
		IQiuyuanQinggongStraightT qiuyuanQinggongStraightT = new IQiuyuanQinggongStraightT();
		UnPackTo(qiuyuanQinggongStraightT);
		return qiuyuanQinggongStraightT;
	}

	public void UnPackTo(IQiuyuanQinggongStraightT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IQiuyuanQinggongStraight> Pack(FlatBufferBuilder builder, IQiuyuanQinggongStraightT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQiuyuanQinggongStraight(builder, _o.Type);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IQiuyuanQinggongEnd : IFlatbufferObject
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

	public static IQiuyuanQinggongEnd GetRootAsIQiuyuanQinggongEnd(ByteBuffer _bb)
	{
		return GetRootAsIQiuyuanQinggongEnd(_bb, default);
	}

	public static IQiuyuanQinggongEnd GetRootAsIQiuyuanQinggongEnd(ByteBuffer _bb, IQiuyuanQinggongEnd obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQiuyuanQinggongEnd __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQiuyuanQinggongEnd> CreateIQiuyuanQinggongEnd(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIQiuyuanQinggongEnd(builder);
	}

	public static void StartIQiuyuanQinggongEnd(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IQiuyuanQinggongEnd> EndIQiuyuanQinggongEnd(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQiuyuanQinggongEnd>(builder.EndTable());
	}

	public IQiuyuanQinggongEndT UnPack()
	{
		IQiuyuanQinggongEndT qiuyuanQinggongEndT = new IQiuyuanQinggongEndT();
		UnPackTo(qiuyuanQinggongEndT);
		return qiuyuanQinggongEndT;
	}

	public void UnPackTo(IQiuyuanQinggongEndT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IQiuyuanQinggongEnd> Pack(FlatBufferBuilder builder, IQiuyuanQinggongEndT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQiuyuanQinggongEnd(builder, _o.Type);
	}
}

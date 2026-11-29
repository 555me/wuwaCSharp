using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IQiuyuanQinggongExploration4 : IFlatbufferObject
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

	public static IQiuyuanQinggongExploration4 GetRootAsIQiuyuanQinggongExploration4(ByteBuffer _bb)
	{
		return GetRootAsIQiuyuanQinggongExploration4(_bb, default);
	}

	public static IQiuyuanQinggongExploration4 GetRootAsIQiuyuanQinggongExploration4(ByteBuffer _bb, IQiuyuanQinggongExploration4 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQiuyuanQinggongExploration4 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQiuyuanQinggongExploration4> CreateIQiuyuanQinggongExploration4(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIQiuyuanQinggongExploration4(builder);
	}

	public static void StartIQiuyuanQinggongExploration4(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IQiuyuanQinggongExploration4> EndIQiuyuanQinggongExploration4(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQiuyuanQinggongExploration4>(builder.EndTable());
	}

	public IQiuyuanQinggongExploration4T UnPack()
	{
		IQiuyuanQinggongExploration4T qiuyuanQinggongExploration4T = new IQiuyuanQinggongExploration4T();
		UnPackTo(qiuyuanQinggongExploration4T);
		return qiuyuanQinggongExploration4T;
	}

	public void UnPackTo(IQiuyuanQinggongExploration4T _o)
	{
		_o.Type = Type;
	}

	public static Offset<IQiuyuanQinggongExploration4> Pack(FlatBufferBuilder builder, IQiuyuanQinggongExploration4T _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQiuyuanQinggongExploration4(builder, _o.Type);
	}
}

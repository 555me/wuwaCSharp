using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineActionOptionBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTimelineActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTimelineActionType.Skill;
			}
			return (EShowTimelineActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowTimelineActionOptionBase GetRootAsIShowTimelineActionOptionBase(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineActionOptionBase(_bb, default);
	}

	public static IShowTimelineActionOptionBase GetRootAsIShowTimelineActionOptionBase(ByteBuffer _bb, IShowTimelineActionOptionBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineActionOptionBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowTimelineActionOptionBase> CreateIShowTimelineActionOptionBase(FlatBufferBuilder builder, EShowTimelineActionType Type = EShowTimelineActionType.Skill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIShowTimelineActionOptionBase(builder);
	}

	public static void StartIShowTimelineActionOptionBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EShowTimelineActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IShowTimelineActionOptionBase> EndIShowTimelineActionOptionBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineActionOptionBase>(builder.EndTable());
	}

	public IShowTimelineActionOptionBaseT UnPack()
	{
		IShowTimelineActionOptionBaseT showTimelineActionOptionBaseT = new IShowTimelineActionOptionBaseT();
		UnPackTo(showTimelineActionOptionBaseT);
		return showTimelineActionOptionBaseT;
	}

	public void UnPackTo(IShowTimelineActionOptionBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IShowTimelineActionOptionBase> Pack(FlatBufferBuilder builder, IShowTimelineActionOptionBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIShowTimelineActionOptionBase(builder, _o.Type);
	}
}

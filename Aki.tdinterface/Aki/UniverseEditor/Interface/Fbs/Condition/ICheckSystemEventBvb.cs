using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckSystemEventBvb : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EBvbEventName EventName
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EBvbEventName.AIEvolution;
			}
			return (EBvbEventName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckSystemEventBvb GetRootAsICheckSystemEventBvb(ByteBuffer _bb)
	{
		return GetRootAsICheckSystemEventBvb(_bb, default);
	}

	public static ICheckSystemEventBvb GetRootAsICheckSystemEventBvb(ByteBuffer _bb, ICheckSystemEventBvb obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSystemEventBvb __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckSystemEventBvb> CreateICheckSystemEventBvb(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, EBvbEventName EventName = EBvbEventName.AIEvolution)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEventName(builder, EventName);
		AddType(builder, Type);
		return EndICheckSystemEventBvb(builder);
	}

	public static void StartICheckSystemEventBvb(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEventName(FlatBufferBuilder builder, EBvbEventName eventName)
	{
		builder.AddByte(1, (byte)eventName, (byte)0);
	}

	public static Offset<ICheckSystemEventBvb> EndICheckSystemEventBvb(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSystemEventBvb>(builder.EndTable());
	}

	public ICheckSystemEventBvbT UnPack()
	{
		ICheckSystemEventBvbT checkSystemEventBvbT = new ICheckSystemEventBvbT();
		UnPackTo(checkSystemEventBvbT);
		return checkSystemEventBvbT;
	}

	public void UnPackTo(ICheckSystemEventBvbT _o)
	{
		_o.Type = Type;
		_o.EventName = EventName;
	}

	public static Offset<ICheckSystemEventBvb> Pack(FlatBufferBuilder builder, ICheckSystemEventBvbT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckSystemEventBvb(builder, _o.Type, _o.EventName);
	}
}

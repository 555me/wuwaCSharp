using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneItemSeqEventCbType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneItemSeqEventCbType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneItemSeqEventCbType.ANS;
			}
			return (ESceneItemSeqEventCbType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string EventName
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IActionInfo? Action
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IActionInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneItemSeqEventCbType GetRootAsISceneItemSeqEventCbType(ByteBuffer _bb)
	{
		return GetRootAsISceneItemSeqEventCbType(_bb, default);
	}

	public static ISceneItemSeqEventCbType GetRootAsISceneItemSeqEventCbType(ByteBuffer _bb, ISceneItemSeqEventCbType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemSeqEventCbType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEventNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEventNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISceneItemSeqEventCbType> CreateISceneItemSeqEventCbType(FlatBufferBuilder builder, ESceneItemSeqEventCbType Type = ESceneItemSeqEventCbType.ANS, StringOffset EventNameOffset = default(StringOffset), Offset<IActionInfo> ActionOffset = default(Offset<IActionInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAction(builder, ActionOffset);
		AddEventName(builder, EventNameOffset);
		AddType(builder, Type);
		return EndISceneItemSeqEventCbType(builder);
	}

	public static void StartISceneItemSeqEventCbType(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneItemSeqEventCbType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEventName(FlatBufferBuilder builder, StringOffset eventNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, eventNameOffset.Value, 0);
	}

	public static void AddAction(FlatBufferBuilder builder, Offset<IActionInfo> actionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, actionOffset.Value, 0);
	}

	public static Offset<ISceneItemSeqEventCbType> EndISceneItemSeqEventCbType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneItemSeqEventCbType>(builder.EndTable());
	}

	public ISceneItemSeqEventCbTypeT UnPack()
	{
		ISceneItemSeqEventCbTypeT sceneItemSeqEventCbTypeT = new ISceneItemSeqEventCbTypeT();
		UnPackTo(sceneItemSeqEventCbTypeT);
		return sceneItemSeqEventCbTypeT;
	}

	public void UnPackTo(ISceneItemSeqEventCbTypeT _o)
	{
		_o.Type = Type;
		_o.EventName = EventName;
		_o.Action = (Action.HasValue ? Action.Value.UnPack() : null);
	}

	public static Offset<ISceneItemSeqEventCbType> Pack(FlatBufferBuilder builder, ISceneItemSeqEventCbTypeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset eventNameOffset = ((_o.EventName == null) ? default(StringOffset) : builder.CreateString(_o.EventName));
		Offset<IActionInfo> actionOffset = ((_o.Action == null) ? default(Offset<IActionInfo>) : IActionInfo.Pack(builder, _o.Action));
		return CreateISceneItemSeqEventCbType(builder, _o.Type, eventNameOffset, actionOffset);
	}
}

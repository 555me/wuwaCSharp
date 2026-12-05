using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemoveSceneUiSubtitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneUiSubtitleOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneUiSubtitleOperationType.Spawn;
			}
			return (ESceneUiSubtitleOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Mark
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemoveSceneUiSubtitle GetRootAsIRemoveSceneUiSubtitle(ByteBuffer _bb)
	{
		return GetRootAsIRemoveSceneUiSubtitle(_bb, default);
	}

	public static IRemoveSceneUiSubtitle GetRootAsIRemoveSceneUiSubtitle(ByteBuffer _bb, IRemoveSceneUiSubtitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemoveSceneUiSubtitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMarkBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMarkArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IRemoveSceneUiSubtitle> CreateIRemoveSceneUiSubtitle(FlatBufferBuilder builder, ESceneUiSubtitleOperationType Type = ESceneUiSubtitleOperationType.Spawn, StringOffset MarkOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMark(builder, MarkOffset);
		AddType(builder, Type);
		return EndIRemoveSceneUiSubtitle(builder);
	}

	public static void StartIRemoveSceneUiSubtitle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneUiSubtitleOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMark(FlatBufferBuilder builder, StringOffset markOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, markOffset.Value, 0);
	}

	public static Offset<IRemoveSceneUiSubtitle> EndIRemoveSceneUiSubtitle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemoveSceneUiSubtitle>(builder.EndTable());
	}

	public IRemoveSceneUiSubtitleT UnPack()
	{
		IRemoveSceneUiSubtitleT removeSceneUiSubtitleT = new IRemoveSceneUiSubtitleT();
		UnPackTo(removeSceneUiSubtitleT);
		return removeSceneUiSubtitleT;
	}

	public void UnPackTo(IRemoveSceneUiSubtitleT _o)
	{
		_o.Type = Type;
		_o.Mark = Mark;
	}

	public static Offset<IRemoveSceneUiSubtitle> Pack(FlatBufferBuilder builder, IRemoveSceneUiSubtitleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset markOffset = ((_o.Mark == null) ? default(StringOffset) : builder.CreateString(_o.Mark));
		return CreateIRemoveSceneUiSubtitle(builder, _o.Type, markOffset);
	}
}

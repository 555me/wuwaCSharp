using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneUiSubtitleTextKey : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneUiSubtitleTextType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneUiSubtitleTextType.Flow;
			}
			return (ESceneUiSubtitleTextType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TextKey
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

	public static ISceneUiSubtitleTextKey GetRootAsISceneUiSubtitleTextKey(ByteBuffer _bb)
	{
		return GetRootAsISceneUiSubtitleTextKey(_bb, default);
	}

	public static ISceneUiSubtitleTextKey GetRootAsISceneUiSubtitleTextKey(ByteBuffer _bb, ISceneUiSubtitleTextKey obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneUiSubtitleTextKey __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTextKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTextKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISceneUiSubtitleTextKey> CreateISceneUiSubtitleTextKey(FlatBufferBuilder builder, ESceneUiSubtitleTextType Type = ESceneUiSubtitleTextType.Flow, StringOffset TextKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTextKey(builder, TextKeyOffset);
		AddType(builder, Type);
		return EndISceneUiSubtitleTextKey(builder);
	}

	public static void StartISceneUiSubtitleTextKey(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneUiSubtitleTextType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTextKey(FlatBufferBuilder builder, StringOffset textKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, textKeyOffset.Value, 0);
	}

	public static Offset<ISceneUiSubtitleTextKey> EndISceneUiSubtitleTextKey(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneUiSubtitleTextKey>(builder.EndTable());
	}

	public ISceneUiSubtitleTextKeyT UnPack()
	{
		ISceneUiSubtitleTextKeyT sceneUiSubtitleTextKeyT = new ISceneUiSubtitleTextKeyT();
		UnPackTo(sceneUiSubtitleTextKeyT);
		return sceneUiSubtitleTextKeyT;
	}

	public void UnPackTo(ISceneUiSubtitleTextKeyT _o)
	{
		_o.Type = Type;
		_o.TextKey = TextKey;
	}

	public static Offset<ISceneUiSubtitleTextKey> Pack(FlatBufferBuilder builder, ISceneUiSubtitleTextKeyT _o)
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
		StringOffset textKeyOffset = ((_o.TextKey == null) ? default(StringOffset) : builder.CreateString(_o.TextKey));
		return CreateISceneUiSubtitleTextKey(builder, _o.Type, textKeyOffset);
	}
}

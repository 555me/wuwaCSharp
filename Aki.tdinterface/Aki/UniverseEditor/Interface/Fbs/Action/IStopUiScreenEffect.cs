using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStopUiScreenEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EffectDaPath
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IStopUiScreenEffect GetRootAsIStopUiScreenEffect(ByteBuffer _bb)
	{
		return GetRootAsIStopUiScreenEffect(_bb, default);
	}

	public static IStopUiScreenEffect GetRootAsIStopUiScreenEffect(ByteBuffer _bb, IStopUiScreenEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStopUiScreenEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectDaPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEffectDaPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IStopUiScreenEffect> CreateIStopUiScreenEffect(FlatBufferBuilder builder, StringOffset EffectDaPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEffectDaPath(builder, EffectDaPathOffset);
		return EndIStopUiScreenEffect(builder);
	}

	public static void StartIStopUiScreenEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEffectDaPath(FlatBufferBuilder builder, StringOffset effectDaPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectDaPathOffset.Value, 0);
	}

	public static Offset<IStopUiScreenEffect> EndIStopUiScreenEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStopUiScreenEffect>(builder.EndTable());
	}

	public IStopUiScreenEffectT UnPack()
	{
		IStopUiScreenEffectT stopUiScreenEffectT = new IStopUiScreenEffectT();
		UnPackTo(stopUiScreenEffectT);
		return stopUiScreenEffectT;
	}

	public void UnPackTo(IStopUiScreenEffectT _o)
	{
		_o.EffectDaPath = EffectDaPath;
	}

	public static Offset<IStopUiScreenEffect> Pack(FlatBufferBuilder builder, IStopUiScreenEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset effectDaPathOffset = ((_o.EffectDaPath == null) ? default(StringOffset) : builder.CreateString(_o.EffectDaPath));
		return CreateIStopUiScreenEffect(builder, effectDaPathOffset);
	}
}

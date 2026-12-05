using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientTpToStreamingTargetSuccessEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string SceneEffectDaPath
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

	public static IClientTpToStreamingTargetSuccessEffect GetRootAsIClientTpToStreamingTargetSuccessEffect(ByteBuffer _bb)
	{
		return GetRootAsIClientTpToStreamingTargetSuccessEffect(_bb, default);
	}

	public static IClientTpToStreamingTargetSuccessEffect GetRootAsIClientTpToStreamingTargetSuccessEffect(ByteBuffer _bb, IClientTpToStreamingTargetSuccessEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientTpToStreamingTargetSuccessEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSceneEffectDaPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetSceneEffectDaPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IClientTpToStreamingTargetSuccessEffect> CreateIClientTpToStreamingTargetSuccessEffect(FlatBufferBuilder builder, StringOffset SceneEffectDaPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddSceneEffectDaPath(builder, SceneEffectDaPathOffset);
		return EndIClientTpToStreamingTargetSuccessEffect(builder);
	}

	public static void StartIClientTpToStreamingTargetSuccessEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddSceneEffectDaPath(FlatBufferBuilder builder, StringOffset sceneEffectDaPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, sceneEffectDaPathOffset.Value, 0);
	}

	public static Offset<IClientTpToStreamingTargetSuccessEffect> EndIClientTpToStreamingTargetSuccessEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientTpToStreamingTargetSuccessEffect>(builder.EndTable());
	}

	public IClientTpToStreamingTargetSuccessEffectT UnPack()
	{
		IClientTpToStreamingTargetSuccessEffectT clientTpToStreamingTargetSuccessEffectT = new IClientTpToStreamingTargetSuccessEffectT();
		UnPackTo(clientTpToStreamingTargetSuccessEffectT);
		return clientTpToStreamingTargetSuccessEffectT;
	}

	public void UnPackTo(IClientTpToStreamingTargetSuccessEffectT _o)
	{
		_o.SceneEffectDaPath = SceneEffectDaPath;
	}

	public static Offset<IClientTpToStreamingTargetSuccessEffect> Pack(FlatBufferBuilder builder, IClientTpToStreamingTargetSuccessEffectT _o)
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
		StringOffset sceneEffectDaPathOffset = ((_o.SceneEffectDaPath == null) ? default(StringOffset) : builder.CreateString(_o.SceneEffectDaPath));
		return CreateIClientTpToStreamingTargetSuccessEffect(builder, sceneEffectDaPathOffset);
	}
}

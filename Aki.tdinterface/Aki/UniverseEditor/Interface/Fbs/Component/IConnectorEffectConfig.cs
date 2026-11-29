using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConnectorEffectConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EffectPath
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

	public string StartPoint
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

	public string EndPoint
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IConnectorEffectConfig GetRootAsIConnectorEffectConfig(ByteBuffer _bb)
	{
		return GetRootAsIConnectorEffectConfig(_bb, default);
	}

	public static IConnectorEffectConfig GetRootAsIConnectorEffectConfig(ByteBuffer _bb, IConnectorEffectConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectorEffectConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEffectPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetStartPointBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStartPointArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetEndPointBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetEndPointArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IConnectorEffectConfig> CreateIConnectorEffectConfig(FlatBufferBuilder builder, StringOffset EffectPathOffset = default(StringOffset), StringOffset StartPointOffset = default(StringOffset), StringOffset EndPointOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEndPoint(builder, EndPointOffset);
		AddStartPoint(builder, StartPointOffset);
		AddEffectPath(builder, EffectPathOffset);
		return EndIConnectorEffectConfig(builder);
	}

	public static void StartIConnectorEffectConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEffectPath(FlatBufferBuilder builder, StringOffset effectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectPathOffset.Value, 0);
	}

	public static void AddStartPoint(FlatBufferBuilder builder, StringOffset startPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, startPointOffset.Value, 0);
	}

	public static void AddEndPoint(FlatBufferBuilder builder, StringOffset endPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, endPointOffset.Value, 0);
	}

	public static Offset<IConnectorEffectConfig> EndIConnectorEffectConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConnectorEffectConfig>(builder.EndTable());
	}

	public IConnectorEffectConfigT UnPack()
	{
		IConnectorEffectConfigT connectorEffectConfigT = new IConnectorEffectConfigT();
		UnPackTo(connectorEffectConfigT);
		return connectorEffectConfigT;
	}

	public void UnPackTo(IConnectorEffectConfigT _o)
	{
		_o.EffectPath = EffectPath;
		_o.StartPoint = StartPoint;
		_o.EndPoint = EndPoint;
	}

	public static Offset<IConnectorEffectConfig> Pack(FlatBufferBuilder builder, IConnectorEffectConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset effectPathOffset = ((_o.EffectPath == null) ? default(StringOffset) : builder.CreateString(_o.EffectPath));
		StringOffset startPointOffset = ((_o.StartPoint == null) ? default(StringOffset) : builder.CreateString(_o.StartPoint));
		StringOffset endPointOffset = ((_o.EndPoint == null) ? default(StringOffset) : builder.CreateString(_o.EndPoint));
		return CreateIConnectorEffectConfig(builder, effectPathOffset, startPointOffset, endPointOffset);
	}
}

using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct IFavoriteFlowNodeInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string HighLightPath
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

	public IFlowStateIndex? FlowStateIndex
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowStateIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string Desc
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

	public static IFavoriteFlowNodeInfo GetRootAsIFavoriteFlowNodeInfo(ByteBuffer _bb)
	{
		return GetRootAsIFavoriteFlowNodeInfo(_bb, default);
	}

	public static IFavoriteFlowNodeInfo GetRootAsIFavoriteFlowNodeInfo(ByteBuffer _bb, IFavoriteFlowNodeInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFavoriteFlowNodeInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetHighLightPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetHighLightPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IFavoriteFlowNodeInfo> CreateIFavoriteFlowNodeInfo(FlatBufferBuilder builder, StringOffset HighLightPathOffset = default(StringOffset), Offset<IFlowStateIndex> FlowStateIndexOffset = default(Offset<IFlowStateIndex>), StringOffset DescOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDesc(builder, DescOffset);
		AddFlowStateIndex(builder, FlowStateIndexOffset);
		AddHighLightPath(builder, HighLightPathOffset);
		return EndIFavoriteFlowNodeInfo(builder);
	}

	public static void StartIFavoriteFlowNodeInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddHighLightPath(FlatBufferBuilder builder, StringOffset highLightPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, highLightPathOffset.Value, 0);
	}

	public static void AddFlowStateIndex(FlatBufferBuilder builder, Offset<IFlowStateIndex> flowStateIndexOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, flowStateIndexOffset.Value, 0);
	}

	public static void AddDesc(FlatBufferBuilder builder, StringOffset descOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, descOffset.Value, 0);
	}

	public static Offset<IFavoriteFlowNodeInfo> EndIFavoriteFlowNodeInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFavoriteFlowNodeInfo>(builder.EndTable());
	}

	public IFavoriteFlowNodeInfoT UnPack()
	{
		IFavoriteFlowNodeInfoT favoriteFlowNodeInfoT = new IFavoriteFlowNodeInfoT();
		UnPackTo(favoriteFlowNodeInfoT);
		return favoriteFlowNodeInfoT;
	}

	public void UnPackTo(IFavoriteFlowNodeInfoT _o)
	{
		_o.HighLightPath = HighLightPath;
		_o.FlowStateIndex = (FlowStateIndex.HasValue ? FlowStateIndex.Value.UnPack() : null);
		_o.Desc = Desc;
	}

	public static Offset<IFavoriteFlowNodeInfo> Pack(FlatBufferBuilder builder, IFavoriteFlowNodeInfoT _o)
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
		StringOffset highLightPathOffset = ((_o.HighLightPath == null) ? default(StringOffset) : builder.CreateString(_o.HighLightPath));
		Offset<IFlowStateIndex> flowStateIndexOffset = ((_o.FlowStateIndex == null) ? default(Offset<IFlowStateIndex>) : IFlowStateIndex.Pack(builder, _o.FlowStateIndex));
		StringOffset descOffset = ((_o.Desc == null) ? default(StringOffset) : builder.CreateString(_o.Desc));
		return CreateIFavoriteFlowNodeInfo(builder, highLightPathOffset, flowStateIndexOffset, descOffset);
	}
}

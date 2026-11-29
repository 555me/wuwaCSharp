using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INoiseRemovalNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENoiseRemovalColor Color
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENoiseRemovalColor.Red;
			}
			return (ENoiseRemovalColor)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Position
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INoiseRemovalNode GetRootAsINoiseRemovalNode(ByteBuffer _bb)
	{
		return GetRootAsINoiseRemovalNode(_bb, default);
	}

	public static INoiseRemovalNode GetRootAsINoiseRemovalNode(ByteBuffer _bb, INoiseRemovalNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INoiseRemovalNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INoiseRemovalNode> CreateINoiseRemovalNode(FlatBufferBuilder builder, ENoiseRemovalColor Color = ENoiseRemovalColor.Red, Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPosition(builder, PositionOffset);
		AddColor(builder, Color);
		return EndINoiseRemovalNode(builder);
	}

	public static void StartINoiseRemovalNode(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddColor(FlatBufferBuilder builder, ENoiseRemovalColor color)
	{
		builder.AddByte(0, (byte)color, (byte)0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, positionOffset.Value, 0);
	}

	public static Offset<INoiseRemovalNode> EndINoiseRemovalNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INoiseRemovalNode>(builder.EndTable());
	}

	public INoiseRemovalNodeT UnPack()
	{
		INoiseRemovalNodeT noiseRemovalNodeT = new INoiseRemovalNodeT();
		UnPackTo(noiseRemovalNodeT);
		return noiseRemovalNodeT;
	}

	public void UnPackTo(INoiseRemovalNodeT _o)
	{
		_o.Color = Color;
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
	}

	public static Offset<INoiseRemovalNode> Pack(FlatBufferBuilder builder, INoiseRemovalNodeT _o)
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
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		return CreateINoiseRemovalNode(builder, _o.Color, positionOffset);
	}
}

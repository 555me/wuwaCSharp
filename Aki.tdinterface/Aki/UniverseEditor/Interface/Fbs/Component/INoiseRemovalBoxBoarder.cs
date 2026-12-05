using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INoiseRemovalBoxBoarder : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENoiseRemovalBoarderShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENoiseRemovalBoarderShape.Box;
			}
			return (ENoiseRemovalBoarderShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? BoxExtendPositive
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

	public IVectorInfo? BoxExtendNegative
	{
		get
		{
			int num = __p.__offset(8);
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

	public static INoiseRemovalBoxBoarder GetRootAsINoiseRemovalBoxBoarder(ByteBuffer _bb)
	{
		return GetRootAsINoiseRemovalBoxBoarder(_bb, default);
	}

	public static INoiseRemovalBoxBoarder GetRootAsINoiseRemovalBoxBoarder(ByteBuffer _bb, INoiseRemovalBoxBoarder obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INoiseRemovalBoxBoarder __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INoiseRemovalBoxBoarder> CreateINoiseRemovalBoxBoarder(FlatBufferBuilder builder, ENoiseRemovalBoarderShape Type = ENoiseRemovalBoarderShape.Box, Offset<IVectorInfo> BoxExtendPositiveOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> BoxExtendNegativeOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBoxExtendNegative(builder, BoxExtendNegativeOffset);
		AddBoxExtendPositive(builder, BoxExtendPositiveOffset);
		AddType(builder, Type);
		return EndINoiseRemovalBoxBoarder(builder);
	}

	public static void StartINoiseRemovalBoxBoarder(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ENoiseRemovalBoarderShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBoxExtendPositive(FlatBufferBuilder builder, Offset<IVectorInfo> boxExtendPositiveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, boxExtendPositiveOffset.Value, 0);
	}

	public static void AddBoxExtendNegative(FlatBufferBuilder builder, Offset<IVectorInfo> boxExtendNegativeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, boxExtendNegativeOffset.Value, 0);
	}

	public static Offset<INoiseRemovalBoxBoarder> EndINoiseRemovalBoxBoarder(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INoiseRemovalBoxBoarder>(builder.EndTable());
	}

	public INoiseRemovalBoxBoarderT UnPack()
	{
		INoiseRemovalBoxBoarderT noiseRemovalBoxBoarderT = new INoiseRemovalBoxBoarderT();
		UnPackTo(noiseRemovalBoxBoarderT);
		return noiseRemovalBoxBoarderT;
	}

	public void UnPackTo(INoiseRemovalBoxBoarderT _o)
	{
		_o.Type = Type;
		_o.BoxExtendPositive = (BoxExtendPositive.HasValue ? BoxExtendPositive.Value.UnPack() : null);
		_o.BoxExtendNegative = (BoxExtendNegative.HasValue ? BoxExtendNegative.Value.UnPack() : null);
	}

	public static Offset<INoiseRemovalBoxBoarder> Pack(FlatBufferBuilder builder, INoiseRemovalBoxBoarderT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> boxExtendPositiveOffset = ((_o.BoxExtendPositive == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.BoxExtendPositive));
		Offset<IVectorInfo> boxExtendNegativeOffset = ((_o.BoxExtendNegative == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.BoxExtendNegative));
		return CreateINoiseRemovalBoxBoarder(builder, _o.Type, boxExtendPositiveOffset, boxExtendNegativeOffset);
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPassengerTeleportConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPosA? PosA
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPassengerTeleportConfig GetRootAsIPassengerTeleportConfig(ByteBuffer _bb)
	{
		return GetRootAsIPassengerTeleportConfig(_bb, default);
	}

	public static IPassengerTeleportConfig GetRootAsIPassengerTeleportConfig(ByteBuffer _bb, IPassengerTeleportConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPassengerTeleportConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPassengerTeleportConfig> CreateIPassengerTeleportConfig(FlatBufferBuilder builder, Offset<IPosA> PosAOffset = default(Offset<IPosA>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddPosA(builder, PosAOffset);
		return EndIPassengerTeleportConfig(builder);
	}

	public static void StartIPassengerTeleportConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddPosA(FlatBufferBuilder builder, Offset<IPosA> posAOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, posAOffset.Value, 0);
	}

	public static Offset<IPassengerTeleportConfig> EndIPassengerTeleportConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPassengerTeleportConfig>(builder.EndTable());
	}

	public IPassengerTeleportConfigT UnPack()
	{
		IPassengerTeleportConfigT passengerTeleportConfigT = new IPassengerTeleportConfigT();
		UnPackTo(passengerTeleportConfigT);
		return passengerTeleportConfigT;
	}

	public void UnPackTo(IPassengerTeleportConfigT _o)
	{
		_o.PosA = (PosA.HasValue ? PosA.Value.UnPack() : null);
	}

	public static Offset<IPassengerTeleportConfig> Pack(FlatBufferBuilder builder, IPassengerTeleportConfigT _o)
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
		Offset<IPosA> posAOffset = ((_o.PosA == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.PosA));
		return CreateIPassengerTeleportConfig(builder, posAOffset);
	}
}

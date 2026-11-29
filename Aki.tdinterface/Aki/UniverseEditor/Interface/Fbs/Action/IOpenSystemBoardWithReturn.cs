using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenSystemBoardWithReturn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TOpenSystemBoardWithReturn SystemTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TOpenSystemBoardWithReturn.NONE;
			}
			return (TOpenSystemBoardWithReturn)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOpenSystemBoardWithReturn GetRootAsIOpenSystemBoardWithReturn(ByteBuffer _bb)
	{
		return GetRootAsIOpenSystemBoardWithReturn(_bb, default);
	}

	public static IOpenSystemBoardWithReturn GetRootAsIOpenSystemBoardWithReturn(ByteBuffer _bb, IOpenSystemBoardWithReturn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenSystemBoardWithReturn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SystemType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IOpenConfirmBox2WithReturn SystemTypeAsIOpenConfirmBox2WithReturn()
	{
		return this.SystemType<IOpenConfirmBox2WithReturn>().Value;
	}

	public IOpenConfirmBoxWithReturn SystemTypeAsIOpenConfirmBoxWithReturn()
	{
		return this.SystemType<IOpenConfirmBoxWithReturn>().Value;
	}

	public IOpenFishingItemDeliveryWithReturn SystemTypeAsIOpenFishingItemDeliveryWithReturn()
	{
		return this.SystemType<IOpenFishingItemDeliveryWithReturn>().Value;
	}

	public IOpenGiantDeliveryWithReturn SystemTypeAsIOpenGiantDeliveryWithReturn()
	{
		return this.SystemType<IOpenGiantDeliveryWithReturn>().Value;
	}

	public IOpenGreatSwordChallengeResult SystemTypeAsIOpenGreatSwordChallengeResult()
	{
		return this.SystemType<IOpenGreatSwordChallengeResult>().Value;
	}

	public IOpenInfrastructureItemDeliveryWithReturn SystemTypeAsIOpenInfrastructureItemDeliveryWithReturn()
	{
		return this.SystemType<IOpenInfrastructureItemDeliveryWithReturn>().Value;
	}

	public IOpenMechaStuntTrackChallengeResultWithReturn SystemTypeAsIOpenMechaStuntTrackChallengeResultWithReturn()
	{
		return this.SystemType<IOpenMechaStuntTrackChallengeResultWithReturn>().Value;
	}

	public IOpenMotorRaceChallengeResultWithReturn SystemTypeAsIOpenMotorRaceChallengeResultWithReturn()
	{
		return this.SystemType<IOpenMotorRaceChallengeResultWithReturn>().Value;
	}

	public IOpenSoaringChallengeResultWithReturn SystemTypeAsIOpenSoaringChallengeResultWithReturn()
	{
		return this.SystemType<IOpenSoaringChallengeResultWithReturn>().Value;
	}

	public IOpenVillageInfrDeliveryWithReturn SystemTypeAsIOpenVillageInfrDeliveryWithReturn()
	{
		return this.SystemType<IOpenVillageInfrDeliveryWithReturn>().Value;
	}

	public static Offset<IOpenSystemBoardWithReturn> CreateIOpenSystemBoardWithReturn(FlatBufferBuilder builder, TOpenSystemBoardWithReturn SystemType_type = TOpenSystemBoardWithReturn.NONE, int SystemTypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSystemType(builder, SystemTypeOffset);
		AddSystemTypeType(builder, SystemType_type);
		return EndIOpenSystemBoardWithReturn(builder);
	}

	public static void StartIOpenSystemBoardWithReturn(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSystemTypeType(FlatBufferBuilder builder, TOpenSystemBoardWithReturn systemTypeType)
	{
		builder.AddByte(0, (byte)systemTypeType, (byte)0);
	}

	public static void AddSystemType(FlatBufferBuilder builder, int systemTypeOffset)
	{
		builder.AddOffset(1, systemTypeOffset, 0);
	}

	public static Offset<IOpenSystemBoardWithReturn> EndIOpenSystemBoardWithReturn(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenSystemBoardWithReturn>(builder.EndTable());
	}

	public IOpenSystemBoardWithReturnT UnPack()
	{
		IOpenSystemBoardWithReturnT openSystemBoardWithReturnT = new IOpenSystemBoardWithReturnT();
		UnPackTo(openSystemBoardWithReturnT);
		return openSystemBoardWithReturnT;
	}

	public void UnPackTo(IOpenSystemBoardWithReturnT _o)
	{
		_o.SystemType = new TOpenSystemBoardWithReturnUnion();
		_o.SystemType.Type = SystemTypeType;
		switch (SystemTypeType)
		{
		case TOpenSystemBoardWithReturn.IOpenConfirmBox2WithReturn:
			_o.SystemType.Value = (this.SystemType<IOpenConfirmBox2WithReturn>().HasValue ? this.SystemType<IOpenConfirmBox2WithReturn>().Value.UnPack() : null);
			break;
		case TOpenSystemBoardWithReturn.IOpenConfirmBoxWithReturn:
			_o.SystemType.Value = (this.SystemType<IOpenConfirmBoxWithReturn>().HasValue ? this.SystemType<IOpenConfirmBoxWithReturn>().Value.UnPack() : null);
			break;
		case TOpenSystemBoardWithReturn.IOpenFishingItemDeliveryWithReturn:
			_o.SystemType.Value = (this.SystemType<IOpenFishingItemDeliveryWithReturn>().HasValue ? this.SystemType<IOpenFishingItemDeliveryWithReturn>().Value.UnPack() : null);
			break;
		case TOpenSystemBoardWithReturn.IOpenGiantDeliveryWithReturn:
			_o.SystemType.Value = (this.SystemType<IOpenGiantDeliveryWithReturn>().HasValue ? this.SystemType<IOpenGiantDeliveryWithReturn>().Value.UnPack() : null);
			break;
		case TOpenSystemBoardWithReturn.IOpenGreatSwordChallengeResult:
			_o.SystemType.Value = (this.SystemType<IOpenGreatSwordChallengeResult>().HasValue ? this.SystemType<IOpenGreatSwordChallengeResult>().Value.UnPack() : null);
			break;
		case TOpenSystemBoardWithReturn.IOpenInfrastructureItemDeliveryWithReturn:
			_o.SystemType.Value = (this.SystemType<IOpenInfrastructureItemDeliveryWithReturn>().HasValue ? this.SystemType<IOpenInfrastructureItemDeliveryWithReturn>().Value.UnPack() : null);
			break;
		case TOpenSystemBoardWithReturn.IOpenMechaStuntTrackChallengeResultWithReturn:
			_o.SystemType.Value = (this.SystemType<IOpenMechaStuntTrackChallengeResultWithReturn>().HasValue ? this.SystemType<IOpenMechaStuntTrackChallengeResultWithReturn>().Value.UnPack() : null);
			break;
		case TOpenSystemBoardWithReturn.IOpenMotorRaceChallengeResultWithReturn:
			_o.SystemType.Value = (this.SystemType<IOpenMotorRaceChallengeResultWithReturn>().HasValue ? this.SystemType<IOpenMotorRaceChallengeResultWithReturn>().Value.UnPack() : null);
			break;
		case TOpenSystemBoardWithReturn.IOpenSoaringChallengeResultWithReturn:
			_o.SystemType.Value = (this.SystemType<IOpenSoaringChallengeResultWithReturn>().HasValue ? this.SystemType<IOpenSoaringChallengeResultWithReturn>().Value.UnPack() : null);
			break;
		case TOpenSystemBoardWithReturn.IOpenVillageInfrDeliveryWithReturn:
			_o.SystemType.Value = (this.SystemType<IOpenVillageInfrDeliveryWithReturn>().HasValue ? this.SystemType<IOpenVillageInfrDeliveryWithReturn>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IOpenSystemBoardWithReturn> Pack(FlatBufferBuilder builder, IOpenSystemBoardWithReturnT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TOpenSystemBoardWithReturn systemType_type = ((_o.SystemType != null) ? _o.SystemType.Type : TOpenSystemBoardWithReturn.NONE);
		int systemTypeOffset = ((_o.SystemType != null) ? TOpenSystemBoardWithReturnUnion.Pack(builder, _o.SystemType) : 0);
		return CreateIOpenSystemBoardWithReturn(builder, systemType_type, systemTypeOffset);
	}
}

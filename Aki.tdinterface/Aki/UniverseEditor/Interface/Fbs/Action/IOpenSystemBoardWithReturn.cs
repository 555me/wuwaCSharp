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
}
